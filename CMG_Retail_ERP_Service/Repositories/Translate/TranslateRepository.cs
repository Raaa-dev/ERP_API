using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CMG_Retail_ERP_Service.Enums;
using CMG_Retail_ERP_Service.Exceptions;
using CMG_Retail_ERP_Service.Handlers;
using CMG_Retail_ERP_Service.Models;

using CMG_Retail_ERP_Service.Repositories.Response;
using CMG_Retail_ERP_Service.Repositories.Translate.Dto;

using CMG_Retail_ERP_Service.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace CMG_Retail_ERP_Service.Repositories.ApprovalLog
{

    public class TranslateRepository : ITranslateRepository
    {
        private readonly RetailErpContext _context;
        private readonly IMapper _mapper;
        private readonly IConfiguration _config;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUriRepository _uriRepository;
        private readonly FirebaseNotificationService _firebaseNotificationService;
        private readonly ICurrentUserService _currentUserService;

        public TranslateRepository(RetailErpContext context, IMapper mapper, IConfiguration config, IHttpContextAccessor httpContextAccessor,
            IUriRepository uriRepository, FirebaseNotificationService firebaseNotificationService, ICurrentUserService currentUserService)
        {
            _context = context;
            _mapper = mapper;
            _config = config;
            _httpContextAccessor = httpContextAccessor;
            _uriRepository = uriRepository;
            _firebaseNotificationService = firebaseNotificationService;
            _currentUserService = currentUserService;

        }

        public async Task<PagedResponse<IEnumerable<TranslateReadDto>>> GetAllAsync(string? search, PaginationFilter pageFilter)
        {
            try
            {
                var route = _httpContextAccessor?.HttpContext?.Request?.Path.Value;
                var queryable = _context.Translates.AsQueryable();

                if (!string.IsNullOrEmpty(search))
                {
                    var val = search.ToLower();
                    queryable = queryable.Where(x => (x.Description).ToLower().Contains(val));
                }



                var totalRecord = await queryable.CountAsync();
                var resultList = await queryable
                    .OrderBy(x => x.Id)
                    .Skip((pageFilter.PageNo - 1) * pageFilter.PageSize)
                    .Take(pageFilter.PageSize).AsSplitQuery().ToListAsync();

                var result = _mapper.Map<List<TranslateReadDto>>(resultList);




               

                var pagedResponse = PaginationHelper.CreatePagedResponse<TranslateReadDto>(result, pageFilter, totalRecord, _uriRepository, route ?? "");
                return pagedResponse;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

        }

        public async Task<BaseResponse<TranslateReadDto>> GetByIdAsync(int id)
        {
            try
            {

            

                var data = _context.Translates

                 .FirstOrDefault(c => c.Id == id);


                if (data == null)
                    return BaseResponse<TranslateReadDto>.Fail(404, $"Translate with id {id} not found.");

                var dto = _mapper.Map<TranslateReadDto>(data);

                return BaseResponse<TranslateReadDto>.Success("ApprovalLog found", dto);
            }
            catch (Exception ex)
            {
                return BaseResponse<TranslateReadDto>.Fail(500, ex.Message);
            }
        }

        public async Task<BaseResponse<TranslateReadDto>> CreateAsync(TranslateWriteDto dto)
        {
            

            if (dto.Description == null)
                return BaseResponse<TranslateReadDto>.Fail(404, $"Description is required.!");


            try
            {

                var translate = _mapper.Map<Models.Translate>(dto);

                await _context.Translates.AddAsync(translate);
                await _context.SaveChangesAsync();

                return await GetByIdAsync(translate.Id);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

       

    }
}
