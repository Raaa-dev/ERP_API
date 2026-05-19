using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Azure.Core;
using CMG_Retail_ERP_Service.Exceptions;
using CMG_Retail_ERP_Service.Handlers;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.CheckingDevice.Dto;
using CMG_Retail_ERP_Service.Repositories.DeviceToken.Dto;
using CMG_Retail_ERP_Service.Repositories.FileLocation.Dto;
using CMG_Retail_ERP_Service.Repositories.ItemMaster.Dto;
using CMG_Retail_ERP_Service.Repositories.Response;
using DocumentFormat.OpenXml.Math;
using DocumentFormat.OpenXml.Office2010.Excel;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using static System.Runtime.InteropServices.JavaScript.JSType;
using System.Security.Cryptography; // 👈 Needed for SHA256 and cryptographic hashing
using System.Text.Json;
using CMG_Retail_ERP_Service.Services.Redis; // 👈 Needed for JsonSerializer


namespace CMG_Retail_ERP_Service.Repositories.DeviceToken
{
    public class FileLocationRepository : BaseRepository , IFileLocationRepository
    {
        private readonly RetailErpContext _context;
        private readonly IMapper _mapper;
        private readonly IConfiguration _config;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUriRepository _uriRepository;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly string _baseUrl;
        private readonly IRedisCacheService _cacheService;

        protected override Microsoft.EntityFrameworkCore.DbContext Context => _context;

        public FileLocationRepository(RetailErpContext context, IMapper mapper, IConfiguration config, IHttpContextAccessor httpContextAccessor,
            IUriRepository uriRepository, IWebHostEnvironment webHostEnvironment, IOptions<AppSettings> options,
            IRedisCacheService cacheService)
        {
            _context = context;
            _mapper = mapper;
            _config = config;
            _httpContextAccessor = httpContextAccessor;
            _uriRepository = uriRepository;
            _webHostEnvironment = webHostEnvironment;
            _baseUrl = options.Value.BaseUrl;
            _cacheService = cacheService;
        }

        //public async Task<PagedResponse<IEnumerable<FileLocationReadDto>>> GetAllAsync(string? search, PaginationFilter pageFilter, FileLocationFilterDto filter)
        //{
        //    try
        //    {
        //        var route = _httpContextAccessor?.HttpContext?.Request?.Path.Value;
        //        var queryable = _context.FileLocations.AsQueryable();

        //        if(filter.RefId != null)
        //        {
        //            queryable = queryable.Where(x => x.RefId == filter.RefId);
        //        }

        //        var totalRecord = await queryable.CountAsync();
        //        var resultList = await queryable
        //            .Skip((pageFilter.PageNo - 1) * pageFilter.PageSize)
        //            .Take(pageFilter.PageSize).AsSplitQuery().ToListAsync();
        //        var result = _mapper.Map<IEnumerable<FileLocationReadDto>>(resultList);
        //        var pagedResponse = PaginationHelper.CreatePagedResponse<FileLocationReadDto>(result, pageFilter, totalRecord, _uriRepository, route ?? "");
        //        return pagedResponse;
        //    }
        //    catch (Exception ex)
        //    {
        //        throw new Exception(ex.Message);
        //    }
        //}

        private string CreateCacheKey(string search, PaginationFilter pageFilter, FileLocationFilterDto filter)
        {
            // Combine all parameters into a single string for hashing
            var input = $"file_locations:{pageFilter.PageNo}:{pageFilter.PageSize}|{search?.ToLower() ?? ""}|{JsonSerializer.Serialize(filter)}";

            // Hash the input string to create a short, consistent key
            using (var sha256 = SHA256.Create())
            {
                var hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(input));
                return "file_locations:list:" + Convert.ToHexString(hashBytes);
            }
        }

        public async Task<PagedResponse<IEnumerable<FileLocationReadDto>>> GetAllAsync(string? search, PaginationFilter pageFilter, FileLocationFilterDto filter)
        {
            // 1. 🆕 Generate a unique cache key based on all request parameters
            string cacheKey = CreateCacheKey(search, pageFilter, filter);

            try
            {
                // 2. 🆕 ATTEMPT CACHE READ: Retrieve the final PagedResponse object from Redis
                var cachedResponse = await _cacheService.GetObjectAsync<PagedResponse<IEnumerable<FileLocationReadDto>>>(cacheKey);

                if (cachedResponse != null)
                {
                    // CACHE HIT: Return the result immediately
                    return cachedResponse;
                }


                // 3. CACHE MISS: Proceed with the original database logic
                var route = _httpContextAccessor?.HttpContext?.Request?.Path.Value;
                var queryable = _context.FileLocations
                    .AsQueryable();


                if(filter.RefId != null)
                {
                    queryable = queryable.Where(x => x.RefId == filter.RefId);
                }

               
                var totalRecord = await queryable.CountAsync();
                var resultList = await queryable
                    .OrderByDescending(x => x.Id)
                    .Skip((pageFilter.PageNo - 1) * pageFilter.PageSize)
                    .Take(pageFilter.PageSize).AsSplitQuery().ToListAsync();
                var result = _mapper.Map<IEnumerable<FileLocationReadDto>>(resultList);

                // 4. Build the final PagedResponse
                var pagedResponse = PaginationHelper.CreatePagedResponse<FileLocationReadDto>(result, pageFilter, totalRecord, _uriRepository, route ?? "");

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



        public async Task<BaseResponse<FileLocationReadDto>> GetByIdAsync(int id)
        {
            try
            {

        

                var fileLocations = _context.FileLocations
                 

                 .FirstOrDefault(c => c.Id == id);


                if (fileLocations == null)
                    return BaseResponse<FileLocationReadDto>.Fail(404, $"File Location with id {id} not found.");

                var dto = _mapper.Map<FileLocationReadDto>(fileLocations);

                return BaseResponse<FileLocationReadDto>.Success("File Location found", dto);
            }
            catch (Exception ex)
            {
                return BaseResponse<FileLocationReadDto>.Fail(500, ex.Message);
            }
        }


        public async Task<BaseResponse<List<FileLocationReadDto>>> CreateAsync(FileLocationWriteDto dto)
        {
           

            var createdFileLocations = new List<FileLocationReadDto>();

            try
            {

                foreach (var file in dto.File.Take(10))
                {
                    var fileLocation = _mapper.Map<Models.FileLocation>(dto);

                    var (savedFilePath, uniqueFileName, fileType) = await CMG_Retail_ERP_Service.Helpers.FileHelper
                        .SaveFileAsync(_webHostEnvironment, file, $"Uploads/Files/"+dto.FilePath, dto.FilePath ?? "File");

                    fileLocation.FilePath = savedFilePath;
                    fileLocation.FileName = uniqueFileName;
                    fileLocation.FileType = fileType;
                    fileLocation.FileLink = $"{_baseUrl}/uploads/images/{uniqueFileName}";

                    await _context.FileLocations.AddAsync(fileLocation);
                    await _context.SaveChangesAsync();

                    var readDto = _mapper.Map<FileLocationReadDto>(fileLocation);
                    createdFileLocations.Add(readDto);
                }

                return BaseResponse<List<FileLocationReadDto>>.Success("Files uploaded successfully.", createdFileLocations);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred while saving the files: {ex.Message}");
                return BaseResponse<List<FileLocationReadDto>>.Fail(500, "An error occurred while saving the files.");
            }
        }

        public async Task<BaseResponse<string>> DeleteAsync(int id)
        {
            string tempFilePath = null;
            try
            {
                // Find the file record in the database
                var fileLocation = await _context.FileLocations
                    .Include(f => f.ItemImages) // Include dependent images
                    .FirstOrDefaultAsync(f => f.Id == id);

                if (fileLocation == null)
                {
                    throw new NotFoundException("File not found.");
                }

                // Move the physical file to a temp location
                if (!string.IsNullOrEmpty(fileLocation.FilePath) && System.IO.File.Exists(fileLocation.FilePath))
                {
                    var directory = Path.GetDirectoryName(fileLocation.FilePath);
                    var fileName = Path.GetFileName(fileLocation.FilePath);
                    tempFilePath = Path.Combine(directory, "Temp_" + fileName);
                    System.IO.File.Move(fileLocation.FilePath, tempFilePath);
                }

                // Remove all dependent ItemImages first
                if (fileLocation.ItemImages != null && fileLocation.ItemImages.Any())
                {
                    _context.ItemImages.RemoveRange(fileLocation.ItemImages);
                }

                // Then remove the FileLocation
                _context.FileLocations.Remove(fileLocation);


                await _context.SaveChangesAsync();

                // Commit successful -> delete the temp file permanently
                if (!string.IsNullOrEmpty(tempFilePath) && System.IO.File.Exists(tempFilePath))
                {
                    System.IO.File.Delete(tempFilePath);
                }

                return BaseResponse<string>.Success("File deleted successfully.", null);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred while deleting the file: {ex.Message}");

                // Rollback physical file if it was moved
                if (!string.IsNullOrEmpty(tempFilePath) && System.IO.File.Exists(tempFilePath))
                {
                    var originalPath = tempFilePath.Replace("Temp_", "");
                    System.IO.File.Move(tempFilePath, originalPath);
                }

                throw new InternalServerException("An error occurred while deleting the file.");
            }
        }




    }
}
