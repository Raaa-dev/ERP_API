using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMG_Retail_ERP_Service.Handlers;
using Microsoft.AspNetCore.WebUtilities;

namespace CMG_Retail_ERP_Service.Repositories
{
    public class UriRepository : IUriRepository
    {
        private readonly string _baseUri;

        public UriRepository(string baseUri)
        {
            if (string.IsNullOrWhiteSpace(baseUri))
                _baseUri = "http://localhost";
            else
                _baseUri = baseUri.TrimEnd('/');
        }

        public Uri GetPageUri(PaginationFilter filter, string route)
        {
            // fallback route
            if (string.IsNullOrWhiteSpace(route))
                route = "/";

            if (!route.StartsWith("/"))
                route = "/" + route;

            var endpoint = new Uri(_baseUri + route);

            var modified = QueryHelpers.AddQueryString(endpoint.ToString(), "pageNumber", filter.PageNo.ToString());
            modified = QueryHelpers.AddQueryString(modified, "pageSize", filter.PageSize.ToString());

            return new Uri(modified);
        }
    }

}
