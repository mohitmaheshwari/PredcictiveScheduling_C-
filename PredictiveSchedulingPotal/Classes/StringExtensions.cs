using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace EmployeeTimeManagementSystem
{
    public static class StringExtensions
    {
        public static string ConvertStringToDDMMYYYYFormat(this string str)
        {
            if (string.IsNullOrWhiteSpace(str))
                return string.Empty;

            // Keep only digits
            return Regex.Replace(str, "[^0-9]", "");
        }

        public static DateTime ConvertStringToDateTimeFormat(this string str)
        {
            // Try parsing with invariant culture & flexible styles
            if (DateTime.TryParse(str, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date))
            {
                return date;
            }

            // If not parsed, try some common formats manually
            string[] formats =
            {
            "dd-MM-yyyy", "dd/MM/yyyy", "dd.MM.yyyy",
            "MM-dd-yyyy", "MM/dd/yyyy", "MM.dd.yyyy",
            "yyyy-MM-dd", "yyyy/MM/dd", "yyyy.MM.dd",
            "dd MMM yyyy", "MMM dd, yyyy", "yyyyMMdd"
        };

            if (DateTime.TryParseExact(str, formats, CultureInfo.InvariantCulture,
                                       DateTimeStyles.None, out date))
            {
                return date;
            }

            throw new FormatException($"Input string '{str}' is not a valid date format.");
        }

    }
}
