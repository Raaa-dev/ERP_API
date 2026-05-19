using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ClosedXML.Excel;

namespace CMG_Retail_ERP_Service.Helpers.ExcelHelper.cs;

public class ExcelHelper : IExcelHelper
{
    public Stream WriteToStream<T>(IList<T> data)
    {
        PropertyDescriptorCollection properties = TypeDescriptor.GetProperties(typeof(T));
        DataTable table = new DataTable("table", "table");
        var columnMapper = new Dictionary<string, string>();

        foreach (PropertyDescriptor prop in properties)
        {
            var columnName = prop.Name;

            var displayAtt = typeof(T).GetProperty(prop.Name)?
                .GetCustomAttributes(typeof(DisplayNameAttribute), false)
                .FirstOrDefault() as DisplayNameAttribute;

            if (displayAtt != null)
                columnName = displayAtt.DisplayName;

            columnMapper[prop.Name] = columnName;
            table.Columns.Add(columnName, Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType);
        }

        foreach (T item in data)
        {
            DataRow row = table.NewRow();
            foreach (PropertyDescriptor prop in properties)
            {
                row[columnMapper[prop.Name]] = prop.GetValue(item) ?? DBNull.Value;
            }
            table.Rows.Add(row);
        }

        using XLWorkbook wb = new XLWorkbook();
        var worksheet = wb.Worksheets.Add(table);

        // Auto-fit columns
        worksheet.Columns().AdjustToContents();

        Stream stream = new MemoryStream();
        wb.SaveAs(stream);
        stream.Seek(0, SeekOrigin.Begin);
        return stream;
    }
}