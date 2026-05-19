
using CMG_Retail_ERP_Service.Repositories;
namespace CMG_Retail_ERP_Service.Handlers
{
    public class PaginationHelper
    {
        public static PagedResponse<IEnumerable<T>> CreatePagedResponse<T>(IEnumerable<T> pagedData, PaginationFilter validFilter, int totalRecords,
            IUriRepository uriRepository, string route)
        {
            var response = new PagedResponse<IEnumerable<T>>(pagedData, validFilter.PageNo, validFilter.PageSize);
            var totalPages = ((double)totalRecords / (double)validFilter.PageSize);
            var roundedTotalPages = Convert.ToInt32(Math.Ceiling(totalPages));
            response.NextPage = validFilter.PageNo >= 1 && validFilter.PageNo < roundedTotalPages
                    ? uriRepository.GetPageUri(new PaginationFilter(validFilter.PageNo + 1, validFilter.PageSize), route)
                    : null;
            response.PreviousPage = validFilter.PageNo - 1 >= 1 && validFilter.PageNo <= roundedTotalPages
                    ? uriRepository.GetPageUri(new PaginationFilter(validFilter.PageNo - 1, validFilter.PageSize), route)
                    : null;
            response.FirstPage = uriRepository.GetPageUri(new PaginationFilter(1, validFilter.PageSize), route);
            response.LastPage = uriRepository.GetPageUri(new PaginationFilter(roundedTotalPages, validFilter.PageSize), route);
            response.TotalPages = roundedTotalPages;
            response.TotalRecords = totalRecords;
            return response;
        }
    }
}
