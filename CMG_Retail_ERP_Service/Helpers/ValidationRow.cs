using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMG_Retail_ERP_Service.Helpers
{
    public class ValidationRow<T>
    {
        /// <summary>
        /// The original data item from your input file.
        /// </summary>
        public T DataItem { get; set; }

        /// <summary>
        /// A list of all validation error messages for this specific row.
        /// </summary>
        public List<string> ErrorMessages { get; } = new List<string>();

        /// <summary>
        /// A helper property to quickly check if this row has any errors.
        /// </summary>
        public bool IsValid => ErrorMessages.Count == 0;
    }

}
