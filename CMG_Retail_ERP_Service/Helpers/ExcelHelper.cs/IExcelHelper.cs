using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMG_Retail_ERP_Service.Helpers.ExcelHelper.cs
{
    public interface IExcelHelper
    {
        Stream WriteToStream<T>(IList<T> data);
    }
}
