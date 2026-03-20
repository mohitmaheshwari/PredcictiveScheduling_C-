using NPOI.HSSF.UserModel;  // For .xls files (HSSF stands for Horrible Spreadsheet Format)
using NPOI.SS.UserModel;
using OfficeOpenXml.Style;
using OfficeOpenXml;
using System;
using System.Data;
using System.IO;
using NPOI.SS.Formula.Functions;
using System.Text;
using NPOI.XSSF.UserModel;
using NPOI.HSSF.Util;
using System.Collections.Generic;
using Serilog;
using Log = Serilog.Log;

namespace PredictiveSchedulingPortal.Classes
{

    public class ExcelReaderClass
    {
        private static DataTable ReadXlsFileToDataTable(string filePath)
        {
            DataTable dt = new DataTable();

            // Open the .xls file
            using (var fileStream = new FileStream(filePath, FileMode.Open, FileAccess.Read))
            {
                // Create an HSSFWorkbook from the .xls file (.xls files use HSSF format)
                var workbook = new HSSFWorkbook(fileStream);

                // Get the first sheet (0-based index)
                var sheet = workbook.GetSheetAt(0);

                // Assuming the first row contains column headers (adjust row index as needed)
                var headerRow = sheet.GetRow(4);
                var headerRow2 = sheet.GetRow(5);
                if (headerRow != null)
                {
                    // Maintain a dictionary to track duplicate column names
                    Dictionary<string, int> columnNameCount = new Dictionary<string, int>();

                    // Add columns to DataTable based on the header row
                    for (int colIndex = 0; colIndex < headerRow.LastCellNum; colIndex++)
                    {
                        string columnName = headerRow.GetCell(colIndex)?.ToString()?.Trim() + " " + headerRow2.GetCell(colIndex) ?? $"Column{colIndex + 1}";

                        // Check for duplicate column names
                        if (columnNameCount.ContainsKey(columnName))
                        {
                            columnNameCount[columnName]++;
                            columnName = $"{columnName}_{columnNameCount[columnName]}";
                        }
                        else
                        {
                            columnNameCount[columnName] = 1;
                        }

                        // Add unique column name to DataTable
                        dt.Columns.Add(columnName);
                    }

                    // Loop through rows and columns to read data and populate the DataTable
                    for (int rowIndex = 6; rowIndex <= sheet.LastRowNum; rowIndex++) // Start from row 5 (data rows)
                    {
                        var row = sheet.GetRow(rowIndex);
                        if (row != null) // Ensure the row is not empty
                        {
                            var dataRow = dt.NewRow();
                            for (int colIndex = 0; colIndex < row.LastCellNum; colIndex++)
                            {
                                dataRow[colIndex] = row.GetCell(colIndex)?.ToString() ?? string.Empty; // Get cell value
                            }
                            dt.Rows.Add(dataRow);
                        }
                    }
                }
            }

            return dt;
        }
        public static string ConvertExcelToHtmlXLS(string inputFilePath)
        {
            // Ensure the ExcelDataReader library is used
            StringBuilder htmlBuilder = new StringBuilder();

            // Initialize HTML structure
            htmlBuilder.AppendLine("<html>");
            htmlBuilder.AppendLine("<head>");
            htmlBuilder.AppendLine("<style>");
            htmlBuilder.AppendLine("body { font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif; margin: 20px; background-color: #f4f4f4; color: #333; }");
            htmlBuilder.AppendLine("h3 { color: #007bff; text-align: center; }");
            htmlBuilder.AppendLine("table { border-collapse: collapse; width: 100%; margin-bottom: 20px; box-shadow: 0 2px 4px rgba(0, 0, 0, 0.1); }");
            htmlBuilder.AppendLine("th, td { border: 1px solid #ddd; padding: 12px 15px; text-align: left; font-size: 14px; }");
            htmlBuilder.AppendLine("th { background-color: #ADD8E6; color: #000000; font-weight: bold; }");
            htmlBuilder.AppendLine("tr:nth-child(even) { background-color: #f9f9f9; }");
            htmlBuilder.AppendLine("tr:nth-child(odd) { background-color: #ffffff; }");
            htmlBuilder.AppendLine(".highlight { background-color: #ffff99; font-weight: bold; }"); // Highlighted cell style
            htmlBuilder.AppendLine("td { vertical-align: middle; }");
            htmlBuilder.AppendLine("</style>");
            htmlBuilder.AppendLine("</head>");
            htmlBuilder.AppendLine("<body>");
            List<int> emptyIndexes = new List<int>();
            // Open .xls file
            using (FileStream fileStream = new FileStream(inputFilePath, FileMode.Open, FileAccess.Read))
            {
                HSSFWorkbook workbook = new HSSFWorkbook(fileStream);
                for (int sheetIndex = 0; sheetIndex < workbook.NumberOfSheets; sheetIndex++)
                {
                    ISheet sheet = workbook.GetSheetAt(sheetIndex);
                    htmlBuilder.AppendLine($"<h3>First/Last Transactions Table</h3>");
                    htmlBuilder.AppendLine("<table>");

                    // Determine the maximum number of columns in any row
                    int maxColumns = 0;
                    for (int rowIndex = 0; rowIndex <= sheet.LastRowNum; rowIndex++)
                    {
                        IRow row = sheet.GetRow(rowIndex);
                        if (row != null)
                        {
                            maxColumns = Math.Max(maxColumns, row.LastCellNum);
                        }
                    }

                    int headerRowIndex = -1;
                    for (int rowIndex = 0; rowIndex < sheet.PhysicalNumberOfRows; rowIndex++)
                    {
                        IRow row = sheet.GetRow(rowIndex);
                        if (row != null)
                        {
                            ICell firstCell = row.GetCell(0); // The first column (0 index)
                            if (firstCell != null && firstCell.ToString().Contains("Store"))
                            {
                                // If found, set this row and the previous one as headers
                                headerRowIndex = rowIndex;
                                break;
                            }
                        }
                    }

                    // If the row with "Store" was found and there's a previous row for the header
                    if (headerRowIndex > 0)
                    {
                        IRow headerRow1 = sheet.GetRow(headerRowIndex);
                        IRow headerRow2 = sheet.GetRow(headerRowIndex + 1); // The row before it

                        htmlBuilder.AppendLine("<thead>");
                        htmlBuilder.AppendLine("<tr>");

                        // Loop through columns and add cells from the first header row (headerRow1)
                        for (int cellIndex = 0; cellIndex < maxColumns; cellIndex++)
                        {
                            ICell cell1 = headerRow1.GetCell(cellIndex);
                            string headerValue1 = cell1 != null ? cell1.ToString() : "";

                            if ((headerRow1.GetCell(cellIndex) == null || string.IsNullOrEmpty(headerRow1.GetCell(cellIndex).ToString())) && (headerRow2.GetCell(cellIndex) == null || string.IsNullOrEmpty(headerRow2.GetCell(cellIndex).ToString())))
                            {
                                emptyIndexes.Add(cellIndex);
                                continue;
                            }
                            htmlBuilder.AppendLine($"<th>{headerValue1}</th>");
                        }

                        htmlBuilder.AppendLine("</tr>");

                        htmlBuilder.AppendLine("<tr>");

                        // Loop through columns and add cells from the second header row (headerRow2)
                        for (int cellIndex = 0; cellIndex < maxColumns; cellIndex++)
                        {
                            ICell cell2 = headerRow2.GetCell(cellIndex);
                            string headerValue2 = cell2 != null ? cell2.ToString() : "";
                            if (emptyIndexes.Contains(cellIndex))
                            {
                                continue;
                            }

                            htmlBuilder.AppendLine($"<th>{headerValue2}</th>");
                        }

                        htmlBuilder.AppendLine("</tr>");
                        htmlBuilder.AppendLine("</thead>");
                    }
                    else
                    {



                        // Add column headers (assuming headers are in the first row)
                        IRow headerRow = sheet.GetRow(5);
                        if (headerRow != null)
                        {
                            htmlBuilder.AppendLine("<thead>");
                            htmlBuilder.AppendLine("<tr>");
                            for (int cellIndex = 0; cellIndex < maxColumns; cellIndex++) // Use maxColumns here
                            {
                                ICell cell = headerRow.GetCell(cellIndex);
                                string headerValue = cell != null ? cell.ToString() : $"";
                                htmlBuilder.AppendLine($"<th>{headerValue}</th>");
                            }
                            htmlBuilder.AppendLine("</tr>");
                            htmlBuilder.AppendLine("</thead>");
                        }
                    }

                    htmlBuilder.AppendLine("<tbody>");
                    // Iterate through rows
                    for (int rowIndex = headerRowIndex + 2; rowIndex <= sheet.LastRowNum; rowIndex++) // Start from row headerRowIndex assuming row 0 is header
                    {
                        IRow row = sheet.GetRow(rowIndex);
                        if (row == null || IsRowEmpty(row)) continue; // Skip empty rows

                        htmlBuilder.AppendLine("<tr>");
                        for (int cellIndex = 0; cellIndex < maxColumns; cellIndex++) // Use maxColumns here
                        {
                            if (emptyIndexes.Contains(cellIndex))
                            {
                                continue;
                            }
                            ICell cell = row.GetCell(cellIndex);
                            string cellValue = cell != null ? cell.ToString() : ""; // Empty cell if no data

                            // Handle cell background color for highlights
                            string cellStyle = "";
                            if (cell != null)
                            {
                                ICellStyle style = cell.CellStyle;
                                if (style != null && style.FillForegroundColor != 0)
                                {
                                    var color = style.FillForegroundColorColor as HSSFColor;
                                    if (color != null)
                                    {
                                        string hexColor = GetHexColor(color);
                                        if (!string.IsNullOrEmpty(hexColor))
                                        {
                                            cellStyle = $" style='background-color: {hexColor};'";
                                        }
                                    }
                                }
                            }

                            // Add the cell to the row
                            htmlBuilder.AppendLine($"<td{cellStyle}>{cellValue}</td>");
                        }
                        htmlBuilder.AppendLine("</tr>");
                    }
                    htmlBuilder.AppendLine("</tbody>");
                    htmlBuilder.AppendLine("</table>");
                }
            }

            htmlBuilder.AppendLine("</body>");
            htmlBuilder.AppendLine("</html>");
            return htmlBuilder.ToString();

        }
        static string GetHexColor(HSSFColor color)
        {
            byte[] rgb = color?.GetTriplet();
            if (rgb != null && rgb.Length == 3)
            {
                return $"#{rgb[0]:X2}{rgb[1]:X2}{rgb[2]:X2}";
            }
            return null;
        }
        static bool IsRowEmpty(IRow row)
        {
            foreach (ICell cell in row)
            {
                if (cell != null && !string.IsNullOrWhiteSpace(cell.ToString()))
                {
                    return false;
                }
            }
            return true;
        }
        public static DataTable ReadRawExcel(string path)
        {
            DataTable dt = new DataTable();

            // Open the .xls file
            using (var fileStream = new FileStream(path, FileMode.Open, FileAccess.Read))
            {
                // Create an HSSFWorkbook from the .xls file (.xls files use HSSF format)
                var workbook = new HSSFWorkbook(fileStream);

                // Get the first sheet (0-based index)
                var sheet = workbook.GetSheetAt(0);

                // Assuming the first row contains column headers (adjust row index as needed)
                var headerRow = sheet.GetRow(4);
                var headerRow2 = sheet.GetRow(5);
                if (headerRow != null)
                {
                    // Maintain a dictionary to track duplicate column names
                    Dictionary<string, int> columnNameCount = new Dictionary<string, int>();

                    // Add columns to DataTable based on the header row
                    for (int colIndex = 0; colIndex < headerRow.LastCellNum; colIndex++)
                    {
                        string columnName = headerRow.GetCell(colIndex)?.ToString()?.Trim() + " " + headerRow2.GetCell(colIndex) ?? $"Column{colIndex + 1}";

                        // Check for duplicate column names
                        if (columnNameCount.ContainsKey(columnName))
                        {
                            columnNameCount[columnName]++;
                            columnName = $"{columnName}_{columnNameCount[columnName]}";
                        }
                        else
                        {
                            columnNameCount[columnName] = 1;
                        }

                        // Add unique column name to DataTable
                        dt.Columns.Add(columnName);
                    }

                    // Loop through rows and columns to read data and populate the DataTable
                    for (int rowIndex = 6; rowIndex <= sheet.LastRowNum; rowIndex++) // Start from row 5 (data rows)
                    {
                        var row = sheet.GetRow(rowIndex);
                        if (row != null) // Ensure the row is not empty
                        {
                            var dataRow = dt.NewRow();
                            for (int colIndex = 0; colIndex < row.LastCellNum; colIndex++)
                            {
                                dataRow[colIndex] = row.GetCell(colIndex)?.ToString() ?? string.Empty; // Get cell value
                            }
                            dt.Rows.Add(dataRow);
                        }
                    }
                }
            }

            return dt;
        }

        public static DataTable ReadAndCleanExcelFile(string excelFilePath)
        {
            var dt = ReadXlsFileToDataTable(excelFilePath);

            // Remove invalid rows
            for (int i = dt.Rows.Count - 1; i >= 2; i--)
            {
                string firstColumnValue = dt.Rows[i][0]?.ToString();
                if (!IsRowValid(firstColumnValue))
                {
                    dt.Rows.RemoveAt(i);
                }
            }
            return dt;
        }

        private static bool IsRowValid(string firstColumnValue)
        {
            if (string.IsNullOrEmpty(firstColumnValue))
                return false;
            firstColumnValue = firstColumnValue.Trim();
            string[] regionsToCheck = { "Region", "Total", "Average" };
            string[] regionsToRemove = { "Total:", "Average:" };
            bool removeColumn = regionsToRemove.Any(region =>
            firstColumnValue.Contains(region, StringComparison.OrdinalIgnoreCase));
            if (removeColumn && !firstColumnValue.Contains("Region"))
                return false;
            bool containsRegion = regionsToCheck.Any(region =>
            firstColumnValue.Contains(region, StringComparison.OrdinalIgnoreCase));
            if (containsRegion)
                return true;

            return char.IsDigit(firstColumnValue.FirstOrDefault());
        }

        public static List<DataRow> SortData(DataTable dt)
        {
            int storeGroupIndex = GetStoreGroupRowIndex(dt);
            int regionIndex = GetRegionRowIndex(dt);

            if (storeGroupIndex != -1 && regionIndex != -1 && regionIndex > storeGroupIndex + 1)
            {
                var rowsToSort = dt.AsEnumerable()

                    .Take(regionIndex - storeGroupIndex)
                    .Where(row => row != null && !row.ItemArray.All(field => string.IsNullOrWhiteSpace(field?.ToString())))
                    .OrderBy(row =>
                    {
                        var dineInValue = row.Field<string>(dt.Columns.Count - 1)?.Replace("%", "");
                        return double.TryParse(dineInValue, out double dineInNumber) ? dineInNumber : double.MaxValue;
                    })
                    .ToList();

                return rowsToSort;
            }

            Console.WriteLine("Invalid boundaries for sorting. Ensure 'Store Group' and 'Region' rows exist.");
            return null;
        }

        public static string GenerateExcelFile(List<DataRow> rowsToSort, DataTable dt, string marketName)
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
            string projectRoot = Directory.GetCurrentDirectory();
            string filesFolder = Path.Combine(projectRoot, "Files");
            string processedFilesFolder = Path.Combine(projectRoot, "ProcessedFiles");
            Directory.CreateDirectory(filesFolder);
            Directory.CreateDirectory(processedFilesFolder);
            string fileName = $"{marketName}_sorted_data_with_color_coding.xlsx";
            string filePath = Path.Combine(processedFilesFolder, fileName);

            using (var package = new ExcelPackage())
            {
                var worksheet = package.Workbook.Worksheets.Add("Sorted Data");
                ApplyHeaderStyles(worksheet, dt);
                WriteSortedRows(worksheet, rowsToSort, dt);

                FileInfo fi = new FileInfo(filePath);
                if (fi.Exists)
                {
                    fi.Delete();
                }
                package.SaveAs(fi);
                Log.Information($"File saved at location {filePath}");
                Console.WriteLine("Excel file created successfully at " + filePath);
                return filePath;
            }
        }

        private static void WriteSortedRows(ExcelWorksheet worksheet, List<DataRow> rowsToSort, DataTable dt)
        {
            int currentRow = 2;
            foreach (var row in rowsToSort)
            {
                WriteRowData(worksheet, row, currentRow, dt);
                currentRow++;
            }

            // Insert an empty row after sorted rows
            currentRow++;

            // Insert the last two rows of data with the same color as the sorted rows
            int lastTwoRowsStart = dt.Rows.Count - 4;
            for (int rowIndex = lastTwoRowsStart; rowIndex < dt.Rows.Count; rowIndex++)
            {
                WriteRowData(worksheet, dt.Rows[rowIndex], currentRow, dt);
                currentRow++;
            }
        }

        private static void WriteRowData(ExcelWorksheet worksheet, DataRow row, int currentRow, DataTable dt)
        {
            for (int colIndex = 0; colIndex < dt.Columns.Count; colIndex++)
            {
                var value = row[colIndex]?.ToString();

                // Insert percentage in the 10th column
                if (colIndex == 9 && value != null && value.Contains("%"))
                {
                    worksheet.Cells[currentRow, colIndex + 1].Value = value;
                }
                else
                {
                    worksheet.Cells[currentRow, colIndex + 1].Value = value;
                }
            }

            ApplyRowColor(worksheet, row, currentRow, dt);
        }


        private static void ApplyRowColor(ExcelWorksheet worksheet, DataRow row, int currentRow, DataTable dt)
        {
            var percentageValue = row.Field<string>(9)?.Replace("%", "");
            if (double.TryParse(percentageValue, out double percentage))
            {
                var color = System.Drawing.Color.White; // Default color

                if (percentage == 0)
                    color = System.Drawing.Color.Red;
                else if (percentage > 0 && percentage <= 10)
                    color = System.Drawing.Color.Yellow;
                else if (percentage > 10)
                    color = System.Drawing.Color.LightGreen; // Lighter green
                for (int colIndex = 0; colIndex < dt.Columns.Count; colIndex++)
                {
                    worksheet.Cells[currentRow, colIndex + 1].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                    worksheet.Cells[currentRow, colIndex + 1].Style.Fill.BackgroundColor.SetColor(color);
                }
                if (row[0].ToString().Contains("Average"))
                {
                    for (int colIndex = 0; colIndex < dt.Columns.Count; colIndex++)
                    {
                        worksheet.Cells[currentRow - 1, colIndex + 1].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                        worksheet.Cells[currentRow - 1, colIndex + 1].Style.Fill.BackgroundColor.SetColor(color);
                    }
                }
                // Apply color to all cells in the current row

            }
        }

        private static void ApplyHeaderStyles(ExcelWorksheet worksheet, DataTable dt)
        {
            // Apply light gray color to the first two rows
            for (int colIndex = 0; colIndex < dt.Columns.Count; colIndex++)
            {
                worksheet.Cells[1, colIndex + 1].Value = dt.Columns[colIndex].ColumnName;
                //worksheet.Cells[2, colIndex + 1].Value = dt.Rows[0][colIndex];
                worksheet.Cells[1, colIndex + 1].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                worksheet.Cells[1, colIndex + 1].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
                //worksheet.Cells[2, colIndex + 1].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                //worksheet.Cells[2, colIndex + 1].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
            }
        }

        private static int GetRegionRowIndex(DataTable dt)
        {
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                if (dt.Rows[i][0]?.ToString().Contains("Region", StringComparison.OrdinalIgnoreCase) == true)
                {
                    return i;
                }
            }
            return -1;
        }

        private static int GetStoreGroupRowIndex(DataTable dt)
        {
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                if (dt.Columns[i]?.ToString().Contains("Store Group", StringComparison.OrdinalIgnoreCase) == true)
                {
                    return i;
                }
            }
            return -1;
        }

        public static string ConvertExcelToHtml(string filePath)
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial; // Enable EPPlus license

            StringBuilder html = new StringBuilder();
            html.Append("<table border='1' style='border-collapse:collapse; border: 1px solid #5b2323;'>");

            using (var package = new ExcelPackage(new FileInfo(filePath)))
            {
                var worksheet = package.Workbook.Worksheets[0]; // Assuming data is in the first sheet

                int rowCount = worksheet.Dimension.Rows;
                int colCount = worksheet.Dimension.Columns;

                for (int row = 1; row <= rowCount; row++)
                {
                    string rowStyle = "";

                    // Check the last column value for dine-in percentage (assuming it's numeric)
                    if (row > 1) // Skip header row
                    {
                        var dineInPercentCell = worksheet.Cells[row, colCount];
                        if (double.TryParse(dineInPercentCell.Text.TrimEnd('%'), out double dineInPercent))
                        {
                            if (dineInPercent == 0)
                                rowStyle = "background-color:red; color:white;";
                            else if (dineInPercent < 10)
                                rowStyle = "background-color:yellow; color:red;";
                            else
                                rowStyle = "background-color:green; color:white;";
                        }
                    }
                    else
                    {
                        rowStyle = "background-color:#ADD8E6;color:#000000;";
                    }

                    html.Append($"<tr style='{rowStyle}'>");
                    for (int col = 1; col <= colCount; col++)
                    {
                        var cell = worksheet.Cells[row, col];
                        var value = cell.Text;

                        // Extract cell background color for individual cells
                        //var bgColor = cell.Style.Fill.BackgroundColor;
                        //string cellColorHex = bgColor.Rgb != null ? $"#{bgColor.Rgb}" : "";

                        html.AppendFormat("<td style='padding:5px;'>{0}</td>", value);
                    }
                    html.Append("</tr>");
                }
            }

            html.Append("</table>");
            return html.ToString();
        }

        public static void ReadAndFormatDrXlsxFile(string inputFilePath)
        {
            string outputFilePath = @"E:\\Downloads\\ProcessedFile.xls";
            IWorkbook workbook;
            using (var fileStream = new FileStream(inputFilePath, FileMode.Open, FileAccess.Read))
            {
                workbook = new HSSFWorkbook(fileStream);
            }

            var sheet = workbook.GetSheetAt(0);
            int lastRow = sheet.LastRowNum;

            List<int> rowsToRemove = new List<int>();
            bool storeGroupFound = false;

            // Finding Rows to Remove
            for (int row = 0; row <= lastRow; row++)
            {
                var currentRow = sheet.GetRow(row);
                var currentCellValue = currentRow?.GetCell(0)?.ToString()?.Trim();
                var refCellForCheckRemptyRow = currentRow?.GetCell(5)?.ToString()?.Trim();
                if (!storeGroupFound)
                {
                    if (string.IsNullOrEmpty(currentCellValue) && string.IsNullOrEmpty(refCellForCheckRemptyRow))
                    {
                        rowsToRemove.Add(row);
                    }
                }
                else
                {
                    if (string.IsNullOrEmpty(currentCellValue))
                    {
                        rowsToRemove.Add(row);
                    }
                    else if (!char.IsDigit(currentCellValue.FirstOrDefault()) && !currentCellValue.Contains("Region"))
                    {
                        rowsToRemove.Add(row);
                    }

                }

                if (currentCellValue == "Store Group")
                {
                    storeGroupFound = true;
                    continue;
                }

                if (row + 1 <= lastRow)
                {
                    var nextRow = sheet.GetRow(row + 1);
                    var nextCellValue = nextRow?.GetCell(0)?.ToString()?.Trim();
                    if (!string.IsNullOrEmpty(nextCellValue) && nextCellValue.Contains("Region"))
                    {
                        continue;
                    }
                }
            }

            foreach (var rowIndex in rowsToRemove.OrderByDescending(r => r))
            {
                RemoveRow(sheet, rowIndex);
                lastRow--;
            }

            int storeGroupColumnRow = -1;
            int regionRow = -1;

            for (int row = 0; row <= lastRow; row++)
            {
                var currentRow = sheet.GetRow(row);
                var currentCellValue = currentRow?.GetCell(0)?.ToString()?.Trim();
                if (string.IsNullOrEmpty(currentCellValue)) continue;
                if (currentCellValue.Contains("Store Group"))
                {
                    storeGroupColumnRow = row;
                }
                else if (currentCellValue.Contains("Region"))
                {
                    regionRow = row;
                    break;
                }
                if (storeGroupColumnRow != -1 && regionRow != -1)
                    break;
            }
            if (storeGroupColumnRow == -1 || regionRow == -1)
            {
                throw new InvalidOperationException("Could not locate 'Store Group' or 'Region' rows in the sheet.");
            }

            var rowsToSort = new List<IRow>();
            for (int rowIndex = storeGroupColumnRow + 1; rowIndex < regionRow - 1; rowIndex++)
            {
                var row = sheet.GetRow(rowIndex);
                if (row != null)
                {
                    rowsToSort.Add(row);
                }
            }

            int percentColumnIndex = 9;
            rowsToSort = rowsToSort
                .OrderByDescending(row =>
                {
                    var cellValue = row.GetCell(percentColumnIndex)?.ToString()?.TrimEnd('%');
                    return double.TryParse(cellValue, out double parsedValue) ? parsedValue : 0;
                })
                .ToList();


            int startRow = storeGroupColumnRow + 1;
            for (int i = 0; i < rowsToSort.Count; i++)
            {
                CopyRow(rowsToSort[i], sheet, startRow + i);
            }


            // 4. Apply formatting based on % values
            foreach (var row in rowsToSort)
            {
                var percentCell = row.GetCell(9);
                if (percentCell == null) continue;

                var percentValue = percentCell.ToString()?.TrimEnd('%');
                if (double.TryParse(percentValue, out double value))
                {
                    var rowStyle = workbook.CreateCellStyle();
                    if (value >= 10)
                    {
                        rowStyle.FillForegroundColor = IndexedColors.LightGreen.Index;
                    }
                    else if (value > 0)
                    {
                        rowStyle.FillForegroundColor = IndexedColors.Yellow.Index;
                    }
                    else
                    {
                        rowStyle.FillForegroundColor = IndexedColors.Red.Index;
                    }
                    rowStyle.FillPattern = FillPattern.SolidForeground;

                    foreach (var cell in row.Cells)
                    {
                        cell.CellStyle = rowStyle;
                    }
                }
            }

            // Save the processed file
            using (var fileStream = new FileStream(outputFilePath, FileMode.Create, FileAccess.Write))
            {
                workbook.Write(fileStream);
            }

            Console.WriteLine($"File processed and saved to {outputFilePath}");
        }

        /// <summary>
        /// Removes a row from the sheet.
        /// </summary>
        static void RemoveRow(ISheet sheet, int rowIndex)
        {
            var row = sheet.GetRow(rowIndex);
            if (row != null)
            {
                sheet.RemoveRow(row);
            }
        }

        /// <summary>
        /// Copies a row to a specific position.
        /// </summary>
        static void CopyRow(IRow sourceRow, ISheet sheet, int targetRowIndex)
        {
            var targetRow = sheet.CreateRow(targetRowIndex);
            for (int i = 0; i < sourceRow.LastCellNum; i++)
            {
                var sourceCell = sourceRow.GetCell(i);
                if (sourceCell != null)
                {
                    var targetCell = targetRow.CreateCell(i);
                    targetCell.SetCellValue(sourceCell.ToString());
                    targetCell.CellStyle = sourceCell.CellStyle;
                }
            }
        }
    }

}
