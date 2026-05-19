
using System.Security.Cryptography; // 👈 Needed for SHA256 and cryptographic hashing
using System.Text;
using System.Text.Json; // 👈 Needed for JsonSerializer
using AutoMapper;
using CMG_Retail_ERP_Service.Exceptions;
using CMG_Retail_ERP_Service.Handlers;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.WorkflowStep.Dto;
using CMG_Retail_ERP_Service.Services.Redis;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;



namespace CMG_Retail_ERP_Service.Repositories.WorkflowStep
{
    public class WorkflowStepRepository : BaseRepository, IWorkflowStepRepository
    {
        private readonly RetailErpContext _context;
        private readonly IMapper _mapper;
        private readonly IConfiguration _config;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUriRepository _uriRepository;
        private readonly IRedisCacheService _cacheService;

        protected override Microsoft.EntityFrameworkCore.DbContext Context => _context;

        public WorkflowStepRepository(RetailErpContext context, IMapper mapper, IConfiguration config, IHttpContextAccessor httpContextAccessor, IUriRepository uriRepository, IRedisCacheService cacheService)
        {
            _context = context;
            _mapper = mapper;
            _config = config;
            _httpContextAccessor = httpContextAccessor;
            _uriRepository = uriRepository;
            _cacheService = cacheService;

        }

        private string CreateCacheKey(string search, PaginationFilter pageFilter, WorkflowStepFilterDto filter)
        {
            // Combine all parameters into a single string for hashing
            var input = $"workflow_step:{pageFilter.PageNo}:{pageFilter.PageSize}|{search?.ToLower() ?? ""}|{JsonSerializer.Serialize(filter)}";

            // Hash the input string to create a short, consistent key
            using (var sha256 = SHA256.Create())
            {
                var hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(input));
                return "workflow_step:list:" + Convert.ToHexString(hashBytes);
            }
        }

        public async Task<PagedResponse<IEnumerable<WorkflowStepReadDto>>> GetAllAsync(string? search, PaginationFilter pageFilter, WorkflowStepFilterDto filter)
        {
            // 1. 🆕 Generate a unique cache key based on all request parameters
            string cacheKey = CreateCacheKey(search, pageFilter, filter);

            try
            {
                // 2. 🆕 ATTEMPT CACHE READ: Retrieve the final PagedResponse object from Redis
                var cachedResponse = await _cacheService.GetObjectAsync<PagedResponse<IEnumerable<WorkflowStepReadDto>>>(cacheKey);

                if (cachedResponse != null)
                {
                    // CACHE HIT: Return the result immediately
                    return cachedResponse;
                }

                // 3. CACHE MISS: Proceed with the original database logic
                var route = _httpContextAccessor?.HttpContext?.Request?.Path.Value;
                var queryable = _context.WorkflowSteps
                    .Include(x => x.WorkflowStepRoles)
                        .ThenInclude(x => x.Role)
                    .AsQueryable();

                // --- Original Filtering Logic ---
                if (!string.IsNullOrEmpty(search))
                {
                    var val = search.ToLower();
                    queryable = queryable.Where(x => (x.ModuleCode).ToLower().Contains(val) );
                }

                if (filter.ModuleCode != null)
                {
                    queryable = queryable.Where(x => x.ModuleCode == filter.ModuleCode);
                }


                if (filter.RoleId != null)
                {
                    queryable = queryable
                        .Include(x => x.WorkflowStepRoles
                            .Where(m => m.RoleId == filter.RoleId))
                        .Where(x => x.WorkflowStepRoles.Any(m => m.RoleId == filter.RoleId));
                }

                var totalRecord = await queryable.CountAsync();
                var resultList = await queryable
                    .OrderByDescending(x => x.Id)
                    .Skip((pageFilter.PageNo - 1) * pageFilter.PageSize)
                    .Take(pageFilter.PageSize).AsSplitQuery().ToListAsync();
                var result = _mapper.Map<IEnumerable<WorkflowStepReadDto>>(resultList);

                // 4. Build the final PagedResponse
                var pagedResponse = PaginationHelper.CreatePagedResponse<WorkflowStepReadDto>(result, pageFilter, totalRecord, _uriRepository, route ?? "");

                // 5. 🆕 CACHE WRITE: Store the final, complete PagedResponse object in Redis
                // Roles change infrequently, so use a longer TTL (e.g., 30 minutes to 1 hour).
                await _cacheService.SetObjectAsync(cacheKey, pagedResponse, TimeSpan.FromSeconds(1));

                return pagedResponse;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }


        public async Task<WorkflowStepReadDto> GetByIdAsync(int id)
        {

            var entity = await _context.WorkflowSteps
                .Include(x => x.WorkflowStepRoles)
                .Include(x => x.CreatedByUser)
                .FirstOrDefaultAsync(c => c.Id == id);

            // Check for Not Found
            if (entity == null)
            {
                throw new NotFoundException($"Workflow Step with ID {id} not found.");
            }

            // 2. Map the Entity to the DTO
            var readDto = _mapper.Map<WorkflowStepReadDto>(entity);



            // 4. Return the DTO directly (success path, returns 200 OK from controller)
            return readDto;
        }

        // Private Validation Method Example (inside the service)
        private async Task ValidateCreateDto(WorkflowStepWriteDto dto)
        {

          
            if (dto.WorkflowStepRoles != null && dto.WorkflowStepRoles.Any())
            {
                foreach (var wsr in dto.WorkflowStepRoles)
                {
                    if (!await _context.Roles.AnyAsync(x => x.Id == wsr.RoleId))
                        throw new NotFoundException($"Role with ID {wsr.RoleId} not found.");
                }
            }


        }


        public async Task<WorkflowStepReadDto> CreateAsync(WorkflowStepWriteDto dto)
        {

            await ValidateCreateDto(dto);



            // Map DTO to entity
            var payload = _mapper.Map<Models.WorkflowStep>(dto);


            await ExecuteInTransactionAsync(async () =>
            {

                if(dto.IsFinal == false)
                {
                    var workflowStep = await _context.WorkflowSteps.Where(x => x.ModuleCode == dto.ModuleCode).ToListAsync();
                    if(workflowStep.Count() == 0)
                    {
                        payload.IsFinal = true;
                    }
                }
                else
                {
                    var workflowSteps = await _context.WorkflowSteps
                    .Where(x => x.ModuleCode == dto.ModuleCode)
                    .ToListAsync();
                    foreach (var step in workflowSteps)
                    {
                        step.IsFinal = false;
                    }

                }

                // 1. STAGE: Add the new entity
                var masterEntry = await _context.WorkflowSteps.AddAsync(payload);


                await _context.SaveChangesAsync();

                var newId = masterEntry.Entity.Id;

                //
                // ============================================
                // 2. CREATE MAPS ROLE START
                // ============================================
                //

                var roleToInsert = new List<WorkflowStepRole>();

                if (dto.WorkflowStepRoles != null && dto.WorkflowStepRoles.Any())
                {
                    foreach (var wsr in dto.WorkflowStepRoles)
                    {

                        var newRole = new WorkflowStepRole
                        {
                            WorkflowStepId = newId,
                            RoleId = wsr.RoleId,
                            IsActive = true
                        };

                        roleToInsert.Add(newRole);
                    }

                }


                // Save everything at once
                await _context.SaveChangesAsync();


                // Clear redis cache
                const string ListCachePrefix = "workflow_step:list:*";
                await _cacheService.DeleteByPrefixAsync(ListCachePrefix);





            });


            // 4. Return the created user
            if (payload == null)
            {
                throw new InternalServerException("Internal error: object was not created after commit.");

            }




            // Return the created
            return await GetByIdAsync(payload.Id);
        }


        private async Task ValidateUpdateDto(int id, WorkflowStepUpdateDto dto)
        {
            if (dto.WorkflowStepRoles != null && dto.WorkflowStepRoles.Any())
            {
                foreach (var wsr in dto.WorkflowStepRoles)
                {
                    if (!await _context.Roles.AnyAsync(x => x.Id == wsr.RoleId))
                        throw new NotFoundException($"Role with ID {wsr.RoleId} not found.");
                }
            }



        }

        public async Task<WorkflowStepReadDto> UpdateAsync(int id, WorkflowStepUpdateDto dto)
        {
            await ValidateUpdateDto(id, dto);

            await ExecuteInTransactionAsync(async () =>
            {
                var payload = await _context.WorkflowSteps
                    .Include(x => x.WorkflowStepRoles)
                    .FirstOrDefaultAsync(x => x.Id == id);

                if (payload == null)
                    throw new KeyNotFoundException($"Cannot find Workflow Step with Id {id}!");

                // ====== IsFinal logic (keep yours, but be careful with meaning) ======
                if (dto.IsFinal == true)
                {
                    var workflowSteps = await _context.WorkflowSteps
                        .Where(x => x.ModuleCode == payload.ModuleCode)
                        .ToListAsync();

                    foreach (var step in workflowSteps)
                        step.IsFinal = false;

                    payload.IsFinal = true;
                }

                // 1) Update scalar fields ONLY (roles ignored by mapper)
                _mapper.Map(dto, payload);

                // 2) Roles: DTO is source of truth
                var dtoRoleIds = (dto.WorkflowStepRoles ?? new List<WorkflowStepRoleWriteDto>())
                    .Select(x => x.RoleId)
                    .ToHashSet();

                // Remove roles not in DTO
                var toRemove = payload.WorkflowStepRoles
                    .Where(x => !dtoRoleIds.Contains(x.RoleId))
                    .ToList();

                _context.WorkflowStepRoles.RemoveRange(toRemove);

                // Add missing roles
                var existingRoleIds = payload.WorkflowStepRoles
                    .Select(x => x.RoleId)
                    .ToHashSet();

                var toInsert = dtoRoleIds
                    .Where(roleId => !existingRoleIds.Contains(roleId))
                    .Select(roleId => new WorkflowStepRole
                    {
                        WorkflowStepId = payload.Id,
                        RoleId = roleId,
                        IsActive = true
                    })
                    .ToList();

                _context.WorkflowStepRoles.AddRange(toInsert);

                await _context.SaveChangesAsync();

                const string ListCachePrefix = "workflow_step:list:*";
                await _cacheService.DeleteByPrefixAsync(ListCachePrefix);
            });

            return await GetByIdAsync(id);
        }


    }
}

