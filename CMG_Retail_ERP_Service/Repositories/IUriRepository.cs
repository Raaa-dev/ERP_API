using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMG_Retail_ERP_Service.Handlers;

namespace CMG_Retail_ERP_Service.Repositories
{
    public interface IUriRepository
    {
        public Uri? GetPageUri(PaginationFilter filter, string route);
    }
}
