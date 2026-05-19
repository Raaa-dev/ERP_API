using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ClosedXML.Excel;

namespace CMG_Retail_ERP_Service.Helpers
{
    public static class ExcelConversionUtils
    {
        public static object? GetCellValue(IXLCell cell, Type targetType)
        {
            if (cell.IsEmpty())
            {
                return null;
            }

            var underlyingType = Nullable.GetUnderlyingType(targetType) ?? targetType;

            // --- Handle String ---
            if (underlyingType == typeof(string))
            {
                return cell.GetString();
            }

            // --- Handle DateTime and DateOnly with Robust Parsing ---
            if (underlyingType == typeof(DateTime) || underlyingType == typeof(DateOnly))
            {
                // ... (existing robust date parsing logic) ...
                if (cell.TryGetValue(out DateTime dt))
                {
                    return underlyingType == typeof(DateOnly) ? DateOnly.FromDateTime(dt) : dt;
                }

                var dateText = cell.GetString()?.Trim();
                if (!string.IsNullOrWhiteSpace(dateText))
                {
                    string[] formats = { "dd.MM.yyyy", "dd/MM/yyyy", "d/M/yyyy", "MM/dd/yyyy", "M/d/yyyy", "yyyy-MM-dd" };

                    if (DateTime.TryParseExact(dateText, formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsedDt))
                    {
                        return underlyingType == typeof(DateOnly) ? DateOnly.FromDateTime(parsedDt) : parsedDt;
                    }
                    if (DateTime.TryParse(dateText, out parsedDt))
                    {
                        return underlyingType == typeof(DateOnly) ? DateOnly.FromDateTime(parsedDt) : parsedDt;
                    }
                }

                throw new FormatException($"The value '{cell.GetString()}' in the '{cell.Address}' cell is not a valid date.");
            }

            // --- Handle Numeric Types ---
            try
            {
                // ... (existing numeric parsing logic) ...
                if (underlyingType == typeof(int)) return cell.GetValue<int>();
                if (underlyingType == typeof(decimal)) return cell.GetValue<decimal>();
                if (underlyingType == typeof(double)) return cell.GetValue<double>();

                var cellValue = cell.GetString().Trim();
                return Convert.ChangeType(cellValue, underlyingType, CultureInfo.InvariantCulture);
            }
            catch (FormatException)
            {
                // ... (existing error handling for numbers with commas/formatting) ...
                var text = cell.GetString()?.Replace(",", "");
                if (string.IsNullOrWhiteSpace(text)) return null;

                if (underlyingType == typeof(decimal) && decimal.TryParse(text, NumberStyles.Any, CultureInfo.InvariantCulture, out var decVal)) return decVal;
                if (underlyingType == typeof(double) && double.TryParse(text, NumberStyles.Any, CultureInfo.InvariantCulture, out var dblVal)) return dblVal;
                if (underlyingType == typeof(int) && int.TryParse(text, NumberStyles.Any, CultureInfo.InvariantCulture, out var intVal)) return intVal;

                throw new FormatException($"The value '{cell.GetString()}' could not be converted to the required numeric type '{underlyingType.Name}'.");
            }
        }
    }


}
