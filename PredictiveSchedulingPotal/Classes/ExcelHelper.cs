using NPOI.HSSF.UserModel;
using NPOI.SS.Formula.Functions;
using NPOI.SS.UserModel;
using NPOI.XSSF.Streaming.Values;
using NPOI.XSSF.UserModel;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using Org.BouncyCastle.Asn1.Mozilla;
using PredictiveSchedulingPortal.Classes;
using System.Buffers;
using System.Data;
using System.Globalization;
using System.Reflection;

namespace EmployeeTimeManagementSystem
{
    internal class ExcelHelper
    {
        public static DataTable ReadSchedulingTime(string path)
        {
            DataTable table = new DataTable();
            try
            {
                ExcelPackage.License.SetNonCommercialOrganization("My organisation");


                using (var package = new ExcelPackage(new FileInfo(path)))
                {
                    // Get the first worksheet
                    var worksheet = package.Workbook.Worksheets[0];

                    // Get number of rows and columns
                    int rowCount = worksheet.Dimension.Rows;
                    int colCount = worksheet.Dimension.Columns;

                    Console.WriteLine($"Rows: {rowCount}, Columns: {colCount}");

                    // Loop through rows and columns
                    for (int row = 1; row <= rowCount; row++)
                    {
                        for (int col = 1; col <= colCount; col++)
                        {
                            Console.Write(worksheet.Cells[row, col].Text + "\t");
                        }
                        Console.WriteLine();
                    }
                }
            }
            catch (Exception ex)
            {

            }
            return null;
        }



        public static DataTable ReadXLS(string filePath)
        {
            DataTable table = new DataTable();

            try
            {
                using (var fs = new FileStream(filePath, FileMode.Open, FileAccess.Read))
                {
                    HSSFWorkbook workbook = new HSSFWorkbook(fs);
                    ISheet sheet = workbook.GetSheetAt(0);

                    bool isHeader = true;

                    for (int rowIndex = 0; rowIndex <= sheet.LastRowNum; rowIndex++)
                    {
                        IRow row = sheet.GetRow(rowIndex);
                        if (row == null) continue;

                        if (isHeader)
                        {
                            foreach (ICell cell in row.Cells)
                            {
                                table.Columns.Add(cell.ToString());
                            }
                            isHeader = false;
                        }
                        else
                        {
                            DataRow dataRow = table.NewRow();
                            for (int col = 0; col < row.LastCellNum; col++)
                            {
                                if (col >= table.Columns.Count)
                                    table.Columns.Add($"Column{col + 1}"); // Ensure column exists

                                var cell = row.GetCell(col);
                                dataRow[col] = cell?.ToString() ?? string.Empty;
                            }
                            table.Rows.Add(dataRow);
                        }
                    }
                }
                foreach (var row in table.AsEnumerable().ToList())
                {
                    bool isEmpty = row.ItemArray.All(field => string.IsNullOrWhiteSpace(field?.ToString()));
                    if (isEmpty)
                    {
                        table.Rows.Remove(row);
                    }
                }

                var columnsToRemove = new List<DataColumn>();

                foreach (DataColumn column in table.Columns)
                {
                    bool isEmpty = table.AsEnumerable().All(row =>
                        string.IsNullOrWhiteSpace(row[column]?.ToString())
                    );

                    if (isEmpty)
                    {
                        columnsToRemove.Add(column);
                    }
                }

                foreach (var column in columnsToRemove)
                {
                    table.Columns.Remove(column);
                }
            }
            catch (Exception ex)
            {

            }

            return table;
        }


        public static DataTable ReadPunchRecords(string path, string date)
        {
            DataTable table = new DataTable();

            try
            {
                using (var fs = new FileStream(path, FileMode.Open, FileAccess.Read))
                {
                    HSSFWorkbook workbook = new HSSFWorkbook(fs);
                    var sheets = workbook.NumberOfSheets;
                    for (int i = 0; i < sheets; i++)
                    {
                        var tempTable = new DataTable();
                        bool isHeader = true;
                        ISheet sheet = workbook.GetSheetAt(i);

                        for (int rowIndex = 0; rowIndex <= sheet.LastRowNum; rowIndex++)
                        {
                            IRow row = sheet.GetRow(rowIndex);
                            if (row == null) continue;

                            if (isHeader)
                            {
                                foreach (ICell cell in row.Cells)
                                {
                                    tempTable.Columns.Add(cell.ToString());
                                }
                                isHeader = false;
                            }
                            else
                            {
                                DataRow dataRow = tempTable.NewRow();
                                for (int col = 0; col < row.LastCellNum; col++)
                                {
                                    if (col >= tempTable.Columns.Count)
                                        tempTable.Columns.Add($"Column{col + 1}"); // Ensure column exists

                                    var cell = row.GetCell(col);
                                    dataRow[col] = cell?.ToString() ?? string.Empty;
                                }
                                tempTable.Rows.Add(dataRow);
                            }
                        }
                        foreach (var row in tempTable.AsEnumerable().ToList())
                        {
                            bool isEmpty = row.ItemArray.All(field => string.IsNullOrWhiteSpace(field?.ToString()));
                            if (isEmpty)
                            {
                                tempTable.Rows.Remove(row);
                            }
                        }

                        var columnsToRemove = new List<DataColumn>();

                        foreach (DataColumn column in tempTable.Columns)
                        {
                            bool isEmpty = tempTable.AsEnumerable().All(row =>
                                string.IsNullOrWhiteSpace(row[column]?.ToString())
                            );

                            if (isEmpty)
                            {
                                columnsToRemove.Add(column);
                            }
                        }

                        foreach (var column in columnsToRemove)
                        {
                            tempTable.Columns.Remove(column);
                        }

                        var foundRow = tempTable.AsEnumerable()
                                 .FirstOrDefault(row => row.ItemArray
                                 .Any(field => field.ToString().Contains("Business Date")));

                        if (foundRow.ItemArray.Any(x => x.ToString().ConvertStringToDDMMYYYYFormat().Contains(date.ConvertStringToDDMMYYYYFormat())))
                        {
                            return tempTable;
                        }
                    }
                }
            }
            catch (Exception ex)
            {

            }
            return table;
        }
        //public static DataTable ReadAbsentEmployeeRecords(string path, string date)
        //{
        //    DataTable finalTable = new DataTable();

        //    try
        //    {
        //        using (var fs = new FileStream(path, FileMode.Open, FileAccess.Read))
        //        {
        //            IWorkbook workbook = WorkbookFactory.Create(fs);

        //            for (int i = 0; i < workbook.NumberOfSheets; i++)
        //            {
        //                var tempTable = new DataTable();
        //                bool isHeader = true;
        //                ISheet sheet = workbook.GetSheetAt(i);

        //                for (int rowIndex = 0; rowIndex <= sheet.LastRowNum; rowIndex++)
        //                {
        //                    IRow row = sheet.GetRow(rowIndex);
        //                    if (row == null) continue;

        //                    if (isHeader)
        //                    {
        //                        foreach (ICell cell in row.Cells)
        //                        {
        //                            tempTable.Columns.Add(cell.ToString());
        //                        }
        //                        isHeader = false;
        //                    }
        //                    else
        //                    {
        //                        DataRow dataRow = tempTable.NewRow();
        //                        for (int col = 0; col < row.LastCellNum; col++)
        //                        {
        //                            if (col >= tempTable.Columns.Count)
        //                                tempTable.Columns.Add($"Column{col + 1}");

        //                            var cell = row.GetCell(col);
        //                            if (cell != null)
        //                            {
        //                                if (cell.CellType == CellType.Numeric && DateUtil.IsCellDateFormatted(cell))
        //                                {
        //                                    dataRow[col] = cell.DateCellValue.ToString();
        //                                }
        //                                else
        //                                {
        //                                    dataRow[col] = cell.ToString();
        //                                }
        //                            }
        //                            else
        //                            {
        //                                dataRow[col] = string.Empty;
        //                            }
        //                        }
        //                        tempTable.Rows.Add(dataRow);
        //                    }
        //                }

        //                // Remove empty rows
        //                foreach (var row in tempTable.AsEnumerable().ToList())
        //                {
        //                    if (row.ItemArray.All(field => string.IsNullOrWhiteSpace(field?.ToString())))
        //                    {
        //                        tempTable.Rows.Remove(row);
        //                    }
        //                }

        //                // Remove empty columns
        //                var columnsToRemove = new List<DataColumn>();
        //                foreach (DataColumn column in tempTable.Columns)
        //                {
        //                    if (tempTable.AsEnumerable().All(row => string.IsNullOrWhiteSpace(row[column]?.ToString())))
        //                    {
        //                        columnsToRemove.Add(column);
        //                    }
        //                }
        //                foreach (var column in columnsToRemove)
        //                {
        //                    tempTable.Columns.Remove(column);
        //                }

        //                // Filter by RequestDate
        //                DateTime inputDate = DateTime.ParseExact(date, "MM/dd/yyyy", CultureInfo.InvariantCulture);

        //                // Clone structure to hold only matched rows
        //                finalTable = tempTable.Clone();

        //                foreach (DataRow row in tempTable.Rows)
        //                {
        //                    string cellText = row["RequestDate"]?.ToString();

        //                    if (DateTime.TryParse(cellText, out DateTime requestDate))
        //                    {
        //                        var ss = inputDate.Date.ToShortDateString();
        //                        var aa = requestDate.Date.ToShortDateString();
        //                        if (requestDate.Date.ToShortDateString() == inputDate.Date.ToShortDateString())
        //                        {
        //                            finalTable.ImportRow(row);
        //                        }
        //                    }
        //                }

        //                //if (matchingRows.Any())
        //                //{
        //                //    finalTable = tempTable;
        //                //    break; // Exit after first matching sheet
        //                //}
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        // Handle or log exception as needed
        //        Console.WriteLine("Error: " + ex.Message);
        //    }

        //    return finalTable;
        //}
        public static void CreateExcel(DataTable scheduleforDate, DataTable punchRecord, string date, string filePath, List<RequestData> scheduleRecords, List<RequestData> tardinessRecords, DataTable? previousPunch = null)
        {
            try
            {
                var dataHelper = new DataHelper();

                var empList = dataHelper.CreateListForExcel(scheduleforDate, punchRecord, scheduleRecords, tardinessRecords, date, previousPunch);

                ExcelPackage.License.SetNonCommercialOrganization("My organisation");


                FileInfo file = new FileInfo(filePath);

                using (ExcelPackage package = new ExcelPackage(file.Exists ? file : new FileInfo(filePath)))
                {
                    ExcelWorksheet worksheet = package.Workbook.Worksheets[date];

                    if (worksheet == null)
                    {
                        // 🆕 Sheet doesn't exist, create new
                        worksheet = package.Workbook.Worksheets.Add(date);
                    }
                    else
                    {

                        worksheet.Cells.Clear();
                    }
                    worksheet.Cells[1, 1].Value = "Time Card";
                    worksheet.Cells[1, 2].Value = "Name";
                    worksheet.Cells[1, 3].Value = "Department";
                    worksheet.Cells[1, 4].Value = "Schedule In";
                    worksheet.Cells[1, 5].Value = "Schedule Out";
                    worksheet.Cells[1, 6].Value = "In";
                    worksheet.Cells[1, 7].Value = "Out";
                    worksheet.Cells[1, 8].Value = "Allocated Hours";
                    worksheet.Cells[1, 9].Value = "Actual Work Hours";
                    worksheet.Cells[1, 10].Value = "Scheduled In vs Punch In";
                    worksheet.Cells[1, 11].Value = "Scheduled Out vs Punch Out";
                    worksheet.Cells[1, 12].Value = "Extra Worked Time";
                    worksheet.Cells[1, 13].Value = "Less Worked Time";
                    worksheet.Cells[1, 14].Value = "Absent";
                    worksheet.Cells[1, 15].Value = "Unscheduled";
                    worksheet.Cells[1, 16].Value = "IsShiftChange";
                    worksheet.Cells[1, 17].Value = "New Shift Start";
                    worksheet.Cells[1, 18].Value = "New Shift End";
                    worksheet.Cells[1, 19].Value = "Premium";
                    worksheet.Cells[1, 20].Value = "WaiveType";
                    worksheet.Cells[1, 21].Value = "WaivedTime";
                    worksheet.Cells[1, 22].Value = "WaiverVariance";

                    using (var range = worksheet.Cells[1, 1, 1, 15])
                    {
                        range.Style.Font.Bold = true;
                    }

                    int row = 2;
                    foreach (var emp in empList)
                    {
                        worksheet.Cells[row, 1].Value = emp.TimeCard;
                        worksheet.Cells[row, 2].Value = emp.EmployeeName;
                        worksheet.Cells[row, 3].Value = emp.DepartmentName;
                        worksheet.Cells[row, 4].Value = emp.scheduleInTime;
                        worksheet.Cells[row, 5].Value = emp.scheduleOutTime;
                        worksheet.Cells[row, 6].Value = emp.InTime;
                        worksheet.Cells[row, 7].Value = emp.OutTime;
                        worksheet.Cells[row, 8].Value = $"{emp.TimeLength} hr";
                        worksheet.Cells[row, 9].Value = $"{emp.ActualWorkHours} hr";
                        worksheet.Cells[row, 10].Value = emp.ScheduledVsPunchedIn;
                        worksheet.Cells[row, 11].Value = emp.ScheduledVsPunchedOut;
                        worksheet.Cells[row, 12].Value = emp.ExtraHoursWorked.HasValue
                                                         ? $"{Math.Round(emp.ExtraHoursWorked.Value, 2)} hr" :
                                                         string.Empty;
                        worksheet.Cells[row, 13].Value = emp.LessHoursWorked.HasValue
                                                         ? $"{Math.Round(emp.LessHoursWorked.Value, 2)} hr"
                                                         : string.Empty;
                        worksheet.Cells[row, 14].Value = emp.Absent.HasValue ? emp.Absent : null;
                        worksheet.Cells[row, 15].Value = emp.UnScheduled.HasValue ? emp.UnScheduled : null;
                        worksheet.Cells[row, 16].Value = emp.IsShiftChange ? "True" : "False";
                        worksheet.Cells[row, 17].Value = emp.NewShiftStart;
                        worksheet.Cells[row, 18].Value = emp.NewShiftEnd;
                        worksheet.Cells[row, 19].Value = emp.bonus;
                        worksheet.Cells[row, 20].Value = emp.WaiveType;
                        worksheet.Cells[row, 21].Value = emp.WaivedTime.HasValue ? $"{emp.WaivedTime.Value} hr" : "";
                        worksheet.Cells[row, 22].Value = emp.WaiverVarianceMinutes.HasValue ? $"{emp.WaiverVarianceMinutes.Value} min" : "";

                        row++;
                    }

                    worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();
                    package.SaveAs(file);
                }
            }
            catch (Exception ex)
            {

            }
        }
        public static void AddSummarySheetToExcel(
       string excelFilePath,
       List<RequestData> scheduleRecords,
       List<RequestData> tardinessRecords,
       Dictionary<string, List<RequestData>> missingApiRecordsPerDate)
        {
            ExcelPackage.License.SetNonCommercialOrganization("My organisation");

            var fileInfo = new FileInfo(excelFilePath);

            const string NAME = "Name";
            const string DEPT = "Department";
            const string BONUS = "Premium";

            // =========================
            // Waiver employees
            // =========================
            var waiverEmployees = scheduleRecords
                .Where(r => r.DayOffReason?.Equals("Premium Waiver", StringComparison.OrdinalIgnoreCase) == true)
                .Select(r => r.EmployeeName?.Trim().ToUpperInvariant())
                .Where(x => !string.IsNullOrEmpty(x))
                .Distinct()
                .ToHashSet();

            var groupedData = new Dictionary<string, (string Name, string Department, double TotalBonus)>();
            var premiumDates = new Dictionary<string, HashSet<string>>(StringComparer.OrdinalIgnoreCase);

            using (var package = new ExcelPackage(fileInfo))
            {
                // =========================
                // READ DAILY SHEETS (PREMIUM SUMMARY)
                // =========================
                foreach (var sheet in package.Workbook.Worksheets)
                {
                    if (sheet.Name == "Summary") continue;
                    if (sheet.Dimension == null) continue;

                    int headerRow = sheet.Dimension.Start.Row;
                    int startCol = sheet.Dimension.Start.Column;
                    int endCol = sheet.Dimension.End.Column;
                    int endRow = sheet.Dimension.End.Row;

                    var headers = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
                    for (int c = startCol; c <= endCol; c++)
                    {
                        var h = sheet.Cells[headerRow, c].Text.Trim();
                        if (!string.IsNullOrEmpty(h))
                            headers[h] = c;
                    }

                    if (!headers.ContainsKey(NAME) || !headers.ContainsKey(DEPT) || !headers.ContainsKey(BONUS))
                        continue;

                    for (int r = headerRow + 1; r <= endRow; r++)
                    {
                        string rawName = sheet.Cells[r, headers[NAME]].Text.Trim();
                        string dept = sheet.Cells[r, headers[DEPT]].Text.Trim();
                        string bonusText = sheet.Cells[r, headers[BONUS]].Text.Trim();

                        if (string.IsNullOrWhiteSpace(rawName) || string.IsNullOrWhiteSpace(bonusText))
                            continue;

                        if (!double.TryParse(
                                bonusText.Replace(",", ""),
                                NumberStyles.Any,
                                CultureInfo.InvariantCulture,
                                out double bonus) || bonus <= 0)
                            continue;

                        string keyName = rawName.Trim().ToUpperInvariant();

                        bool hasWaiver = waiverEmployees.Contains(keyName);
                        if (hasWaiver && bonus <= 75) continue;

                        if (!groupedData.ContainsKey(keyName))
                            groupedData[keyName] = (rawName, dept, bonus);
                        else
                        {
                            var cur = groupedData[keyName];
                            groupedData[keyName] = (cur.Name, cur.Department, cur.TotalBonus + bonus);
                        }

                        if (!premiumDates.ContainsKey(keyName))
                            premiumDates[keyName] = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

                        premiumDates[keyName].Add(sheet.Name);
                    }
                }

                // =========================
                // BUILD OPS ISSUES (FULL DB ROWS)
                // =========================
                var opsIssues = new List<(string Date, string WaiverType, string Status, RequestData Record)>();

                // ---- SUPPRESSED TARDINESS ----
                foreach (var d in WaiverDecisionRegistry.Decisions.Values
                             .Where(x => x.Suppressed.ContainsKey("Tardiness")))
                {
                    var rec = tardinessRecords.FirstOrDefault(r =>
                        r.EmployeeName?.Equals(d.EmployeeName, StringComparison.OrdinalIgnoreCase) == true &&
                        r.SelectedDate == d.Date);

                    if (rec == null) continue;

                    opsIssues.Add((
                        d.Date,
                        "Tardiness",
                        "Suppressed",
                        rec
                    ));
                }

                // ---- EXPAND DB WAIVERS ----
                var allDbWaivers = new List<(RequestData Record, DateTime Date, string Type)>();

                // Scheduled
                foreach (var r in scheduleRecords ?? Enumerable.Empty<RequestData>())
                {
                    if (string.IsNullOrWhiteSpace(r.EmployeeName)) continue;

                    if (DateTime.TryParse(r.DayOffFrom, out var from))
                    {
                        DateTime to = from;
                        if (DateTime.TryParse(r.DayOffTo, out var parsedTo))
                            to = parsedTo;

                        for (var d = from.Date; d <= to.Date; d = d.AddDays(1))
                            allDbWaivers.Add((r, d, "Scheduled"));
                    }

                    if (DateTime.TryParse(r.DropDate, out var drop))
                        allDbWaivers.Add((r, drop.Date, "Scheduled"));

                    if (DateTime.TryParse(r.PickDate, out var pick))
                        allDbWaivers.Add((r, pick.Date, "Scheduled"));

                    if (DateTime.TryParse(r.FollowingShiftDate, out var follow))
                        allDbWaivers.Add((r, follow.Date, "Scheduled"));
                }

                // Tardiness
                foreach (var r in tardinessRecords ?? Enumerable.Empty<RequestData>())
                {
                    if (string.IsNullOrWhiteSpace(r.EmployeeName)) continue;
                    if (!DateTime.TryParse(r.SelectedDate, out var d)) continue;

                    allDbWaivers.Add((r, d.Date, "Tardiness"));
                }

                // ---- NOT APPLIED ----
                bool supressedGlobalVariable = false;
                foreach (var (record, date, type) in allDbWaivers)
                {
                    string key = WaiverDecisionRegistry.Key(
                        record.EmployeeName,
                        date.Day.ToString()
                    );

                    if (WaiverDecisionRegistry.Decisions.TryGetValue(key, out var decision))
                    {
                        bool appliedForType =
                            decision.Applied.Any(a =>
                                a.StartsWith(type, StringComparison.OrdinalIgnoreCase));

                        bool suppressedForType =
                            decision.Suppressed.ContainsKey(type);

                        if (appliedForType)
                            continue;
                        supressedGlobalVariable = suppressedForType;
                    }

                    string status =
                                supressedGlobalVariable
                                    ? "Suppressed"
                                    : "Not Applied";

                 
                    opsIssues.Add((date.ToString("yyyy-MM-dd"),
                                                    type,
                                                    status,
                                                    record
                                                ));




                }

                // =========================
                // REBUILD SUMMARY SHEET
                // =========================
                var summary = package.Workbook.Worksheets.FirstOrDefault(w => w.Name == "Summary");
                if (summary != null)
                    package.Workbook.Worksheets.Delete(summary);

                summary = package.Workbook.Worksheets.Add("Summary");

                summary.Cells[1, 1].Value = NAME;
                summary.Cells[1, 2].Value = DEPT;
                summary.Cells[1, 3].Value = BONUS;
                summary.Cells[1, 4].Value = "Dates";
                summary.Cells[1, 1, 1, 4].Style.Font.Bold = true;

                int row = 2;
                foreach (var e in groupedData.Values.OrderByDescending(x => x.TotalBonus))
                {
                    string key = e.Name.Trim().ToUpperInvariant();
                    summary.Cells[row, 1].Value = e.Name;
                    summary.Cells[row, 2].Value = e.Department;
                    summary.Cells[row, 3].Value = e.TotalBonus;
                    summary.Cells[row, 4].Value =
                        premiumDates.TryGetValue(key, out var d)
                            ? string.Join(", ", d.OrderBy(x => x))
                            : "";
                    row++;
                }

                // =========================
                // OPS MERGED TABLE (FULL DB DUMP)
                // =========================
                int col = summary.Dimension.End.Column + 3;
                int r0 = 1;

                summary.Cells[r0, col, r0, col + 2].Merge = true;
                summary.Cells[r0, col].Value = "Waiver Issues (Ops Action Required)";
                summary.Cells[r0, col].Style.Font.Bold = true;
                summary.Cells[r0, col].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                r0 += 2;

                summary.Cells[r0, col].Value = "Date";
                summary.Cells[r0, col + 1].Value = "Waiver Type";
                summary.Cells[r0, col + 2].Value = "Status";

                var props = typeof(RequestData)
                    .GetProperties(BindingFlags.Public | BindingFlags.Instance)
                    .Where(p => p.CanRead)
                    .ToList();

                for (int i = 0; i < props.Count; i++)
                    summary.Cells[r0, col + 3 + i].Value = props[i].Name;

                summary.Cells[r0, col, r0, col + 3 + props.Count].Style.Font.Bold = true;
                r0++;

                foreach (var o in opsIssues.OrderBy(x => x.Date))
                {
                    summary.Cells[r0, col].Value = o.Date;
                    summary.Cells[r0, col + 1].Value = o.WaiverType;
                    summary.Cells[r0, col + 2].Value = o.Status;

                    for (int i = 0; i < props.Count; i++)
                        summary.Cells[r0, col + 3 + i].Value =
                            props[i].GetValue(o.Record)?.ToString();

                    r0++;
                }

                summary.Cells[summary.Dimension.Address].AutoFitColumns();
                package.Save();
            }
        }

    }
}
