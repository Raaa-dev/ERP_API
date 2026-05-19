using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMG_Retail_ERP_Service.Handlers
{
    public class PaginationFilter
    {
        public int PageNo { get; set; }
        public int PageSize { get; set; }
        public PaginationFilter()
        {
            this.PageNo = 1;
            this.PageSize = 10;
        }
        public PaginationFilter(int pageNo, int pageSize)
        {
            this.PageNo = pageNo < 1 ? 1 : pageNo;
            this.PageSize = pageSize <= 0 ? 10 : pageSize;
        }
    }
}
