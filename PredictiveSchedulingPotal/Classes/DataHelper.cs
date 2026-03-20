using System.Data;
using System.Globalization;
using System.Text.RegularExpressions;
using static EmployeeTimeManagementSystem.WaiverService;
//using System.Globalization;

namespace EmployeeTimeManagementSystem
{


    internal class DataHelper
    {
        public List<string> GetDateFromTable(DataTable table)
        {
            List<string> dateList = new List<string>();
            var firstColumnValues = table.AsEnumerable()
                          .Select(row => row[0].ToString())
                          .ToList();
            var startIndex = firstColumnValues.FindIndex(x => x == "Name") - 1;
            DataRow row = table.Rows[startIndex];

            if (row == null)
                return dateList; // Return empty list if table has less than 4 rows

            for (int i = startIndex; i < table.Rows.Count; i++) // start from 4th row
            {
                var dr = table.Rows[i];
                bool isExpectedRow = false;

                foreach (var col in dr.ItemArray)
                {
                    if (!string.IsNullOrEmpty(col.ToString()))
                    {
                        row = dr;
                        isExpectedRow = true;
                        break;
                    }
                }

                if (isExpectedRow)
                {
                    break;
                }
            }

            dateList = row.ItemArray
                          .Where(x => !string.IsNullOrEmpty(x.ToString()))
                          .Select(x => x.ToString().Split('\n').FirstOrDefault())
                          .ToList();

            return dateList;
        }
        public DataTable CreateDatatable(DataTable table, string date)
        {
            DataTable sortedTable = new DataTable();
            try
            {
                DataTable dataTable = new DataTable();

                // Define output columns
                dataTable.Columns.Add("Name", typeof(string));
                dataTable.Columns.Add("In", typeof(string));
                dataTable.Columns.Add("Out", typeof(string));
                dataTable.Columns.Add("Hrs", typeof(string));

                int sourceIndex = 0;

                // Check if table has at least some data
                bool hasData = table.AsEnumerable()
                    .Any(row => !string.IsNullOrWhiteSpace(row[sourceIndex]?.ToString()));

                if (hasData)
                {
                    // Collect employee names from source
                    for (int i = 5; i < table.Rows.Count - 2; i++)
                    {
                        var sourceVal = table.Rows[i][sourceIndex]?.ToString();
                        if (!string.IsNullOrWhiteSpace(sourceVal))
                        {
                            var newRow = dataTable.NewRow();
                            newRow[0] = sourceVal.Trim();
                            dataTable.Rows.Add(newRow);
                        }
                    }
                }

                // Helper for fallback values
                static string CoalesceConditionalThird(string first, string second, string third, int colIndex)
                {
                    if (!string.IsNullOrWhiteSpace(first)) return first;
                    if (!string.IsNullOrWhiteSpace(second)) return second;
                    if (colIndex >= 28 && !string.IsNullOrWhiteSpace(third)) return third;
                    return string.Empty;
                }

                // ✅ Process employees backwards (safe deletion)
                for (int i = dataTable.Rows.Count - 1; i >= 0; i--)
                {
                    var content = dataTable.Rows[i][0].ToString().Trim();
                    int rowIndex = GetRowIndexByValue(table, content);
                    int columnStartForDate = GetColumnIndexByValue(table, date);
                    int getOutCloumnIndex = intGetIndexByValue(table, "Out", columnStartForDate);

                    int prevRow = rowIndex - 1;
                    int nextRow = rowIndex + 1;

                    int cell2Offset = 2;
                    int cell3Offset = 3;

                    string firstColVal = GetCell(table, 0, columnStartForDate + 1);

                    // Handle "Delight Restaurant Group" formatting shift
                    if (string.IsNullOrWhiteSpace(GetCell(table, rowIndex, columnStartForDate + 2)) &&
                        string.IsNullOrWhiteSpace(GetCell(table, rowIndex, columnStartForDate + 3)) &&
                        firstColVal == "Delight Restaurant Group")
                    {
                        cell2Offset++;
                        cell3Offset++;
                    }

                    if (getOutCloumnIndex != (columnStartForDate + cell2Offset))
                    {
                        cell3Offset++;
                    }

                    // Fetch values with fallback
                    var cell1 = CoalesceConditionalThird(
                        GetCell(table, rowIndex, columnStartForDate),
                        GetCell(table, prevRow, columnStartForDate),
                        GetCell(table, nextRow, columnStartForDate),
                        columnStartForDate
                    );

                    var cell2 = CoalesceConditionalThird(
                        GetCell(table, rowIndex, columnStartForDate + cell2Offset),
                        GetCell(table, prevRow, columnStartForDate + cell2Offset),
                        GetCell(table, nextRow, columnStartForDate + cell2Offset),
                        columnStartForDate + cell2Offset
                    );

                    var cell3 = CoalesceConditionalThird(
                        GetCell(table, rowIndex, columnStartForDate + cell3Offset),
                        GetCell(table, prevRow, columnStartForDate + cell3Offset),
                        GetCell(table, nextRow, columnStartForDate + cell3Offset),
                        columnStartForDate + cell3Offset
                    );

                    // ❌ If no valid InTime → delete this row
                    if (string.IsNullOrWhiteSpace(cell1?.Trim()))
                    {
                        dataTable.Rows.RemoveAt(i);
                        continue;
                    }

                    // ✅ Assign cleaned values
                    dataTable.Rows[i]["In"] = cell1.Trim();
                    dataTable.Rows[i]["Out"] = cell2?.Trim() ?? string.Empty;
                    dataTable.Rows[i]["Hrs"] = cell3?.Trim() ?? string.Empty;
                }

                sortedTable = dataTable;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in CreateDatatable: {ex}");
            }
            return sortedTable;
        }



        static int GetRowIndexByValue(DataTable table, string value)
        {
            try
            {

                for (int i = 0; i < table.Rows.Count; i++)
                {
                    if (table.Rows[i]["Weekly Schedule"].ToString().Trim(' ').Equals(value, StringComparison.OrdinalIgnoreCase))
                    {
                        return i;
                    }
                }
                return -1;
            }
            catch
            {
                return -1;
            }
        }
        static string GetCell(DataTable t, int r, int c)
        {
            if (t == null || r < 0 || r >= t.Rows.Count || c < 0 || c >= t.Columns.Count)
                return string.Empty;

            var s = t.Rows[r][c]?.ToString();
            return string.IsNullOrWhiteSpace(s) ? string.Empty : s.Trim();
        }

        static int intGetIndexByValue(DataTable table, string value, int coulmIndex)
        {

            var firstColumnValues = table.AsEnumerable()
                         .Select(row => row[0].ToString())
                         .ToList();
            var rowIndex = firstColumnValues.FindIndex(x => x == "Name");

            DataRow row = table.Rows[rowIndex];

            for (int i = coulmIndex; i < table.Columns.Count; i++)
            {
                string cellVal = row[i].ToString();
                if (cellVal.StartsWith(value))
                {
                    return i;
                }
            }

            return -1;
        }

        static int GetColumnIndexByValue(DataTable table, string value)
        {
            var firstColumnValues = table.AsEnumerable()
                         .Select(row => row[0].ToString())
                         .ToList();
            var startIndex = firstColumnValues.FindIndex(x => x == "Name") - 1;

            DataRow row = table.Rows[startIndex];

            for (int i = 0; i < table.Columns.Count; i++)
            {
                string cellVal = row[i].ToString();
                if (cellVal.Contains(value)) // <-- use StartsWith
                {
                    return i;
                }
            }

            return -1; // Value not found in the row
        }

        public int GetColumnIndex(DataTable dataTable, string header)
        {
            int timeColumn = -1;
            for (int i = 0; i < dataTable.Rows.Count; i++)
            {
                bool isTtimecolumnfound = false;
                for (int j = 0; j < dataTable.Columns.Count; j++)
                {
                    string text = dataTable.Rows[i][j].ToString().Trim();
                    if (!string.IsNullOrEmpty(text))
                    {
                        if (text.Trim() == header)
                        {
                            timeColumn = j;
                            isTtimecolumnfound = true;
                            break;
                        }
                    }
                }
                if (isTtimecolumnfound) break;
            }
            return timeColumn;
        }

        public static double GetEmployeeBonusIfArrivedWithin11hrs(string employeeName, List<string> eligibleEmployees)
        {
            try
            {
                string normalizedInput = employeeName.ToUpper().Trim();

                foreach (var emp in eligibleEmployees)
                {
                    string[] parts = emp.Split(',');
                    if (parts.Length == 2)
                    {
                        string normalizedEmp = (parts[1].Trim() + " " + parts[0].Trim()).ToUpper();
                        if (normalizedEmp == normalizedInput)
                        {
                            return 100;
                        }
                    }
                }
            }
            catch
            {
                return 0;
            }
            return 0;
        }


        public static List<string> FindEmployeesWithShortDuration(DataTable dtIn, DataTable dtOut)
        {
            List<string> employeesWithin11Hours = new List<string>();

            // Get column names dynamically from row 4 (index 3)
            string empCol = dtIn.Rows[4][0].ToString();   // "Employee Name"
            string inCol = "In";                           // from first table
            string outCol = "Out";

            int empColIndex = -1, inColIndex = -1, outColIndex = -1;
            int outbBreakLength = -1;

            for (int c = 0; c < dtIn.Columns.Count; c++)
            {
                string header = dtIn.Rows[4][c].ToString().Trim();
                if (header.Equals("Employee Name", StringComparison.OrdinalIgnoreCase))
                    empColIndex = c;
                if (header.Equals("In", StringComparison.OrdinalIgnoreCase))
                {
                    inColIndex = c;
                    break;
                }
            }

            for (int c = 0; c < dtOut.Columns.Count; c++)
            {
                string header = dtOut.Rows[4][c].ToString().Trim();
                string breakLengthHeader = dtOut.Rows[3][c].ToString().Trim();
                if (header.Equals("Out", StringComparison.OrdinalIgnoreCase))
                {
                    outColIndex = c;
                }
                if (breakLengthHeader.Equals("Break Length", StringComparison.OrdinalIgnoreCase))
                {
                    outbBreakLength = c;
                    break;
                }
            }

            if (empColIndex == -1 || inColIndex == -1 || outColIndex == -1)
                throw new Exception("Could not find required columns (Employee Name / In / Out)");

            // Data starts from row 5 (index 4)
            for (int i = 5; i < dtIn.Rows.Count; i++)
            {
                string empName = dtIn.Rows[i][empColIndex].ToString();
                if (string.IsNullOrWhiteSpace(empName)) continue;

                var matchRow = dtOut.AsEnumerable()
                                     .Skip(5)
                                     .FirstOrDefault(r => r[empColIndex].ToString() == empName);

                if (matchRow != null)
                {
                    List<DataRow> matchedRows = new List<DataRow>();
                    matchedRows.Add(matchRow);

                    // 🔹 Check BreakLength column
                    string breakLengthVal = matchRow[outbBreakLength]?.ToString();
                    if (!string.IsNullOrWhiteSpace(breakLengthVal))
                    {
                        int rowIndex = dtOut.Rows.IndexOf(matchRow);
                        if (rowIndex + 1 < dtOut.Rows.Count)
                        {
                            matchedRows.Add(dtOut.Rows[rowIndex + 1]); // add next row
                        }
                    }

                    // 🔹 Pick OutTime depending on rows count
                    string inTimeStr = dtIn.Rows[i][inColIndex]?.ToString();
                    string outTimeStr = matchedRows.Count == 2
                        ? matchedRows[1][outColIndex]?.ToString() // take 2nd row OutTime
                        : matchedRows[0][outColIndex]?.ToString(); // take 1st row OutTime

                    if (DateTime.TryParse(inTimeStr, out DateTime inTime) &&
                        DateTime.TryParse(outTimeStr, out DateTime outTime))
                    {
                        // Adjust OutTime if it's a previous-day value
                        inTime = inTime.AddDays(1);

                        TimeSpan diff = inTime - outTime;

                        if (diff.TotalHours <= 11)
                        {
                            employeesWithin11Hours.Add(empName);
                        }
                    }
                }
            }
            return employeesWithin11Hours;
        }


        public List<ExcelModel> CreateListForExcel(
                DataTable scheduleforDate,
                DataTable punchRecord,
                List<RequestData> scheduleRecords,
                List<RequestData> tardinessRecords,
                string date,
                DataTable? previousPunch = null)
        {
            var list = new List<ExcelModel>();
            var waiverService = new WaiverService(scheduleRecords, tardinessRecords);

            // employees qualifying for short-turnaround premium (<= 11 hours between previous-day Out and current-day In)
            var shortDurationEmployees = (previousPunch != null && previousPunch.Rows.Count > 0)
                ? FindEmployeesWithShortDuration(punchRecord, previousPunch)
                : new List<string>();

            // Track processed employees (from schedule loop)
            var processed = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (DataRow srow in scheduleforDate.Rows)
            {
                string empName = (srow["Name"]?.ToString() ?? string.Empty).Trim();
                if (string.IsNullOrWhiteSpace(empName)) continue;
                processed.Add(empName);

                bool noScheduleForDay = string.IsNullOrWhiteSpace(srow["In"]?.ToString()) && string.IsNullOrWhiteSpace(srow["Out"]?.ToString());
                var punchRows = FindPunchRows(punchRecord, empName);

                if (noScheduleForDay && punchRows.Count == 0)
                {
                    // no schedule and no punch → ignore (employee simply listed on schedule report header)
                    continue;
                }

                // --- ABSENT (scheduled but no punch) ---
                if (punchRows.Count == 0)
                {
                    var waivers = waiverService.GetBehaviorBasedWaivers(
                        empName, date,
                        isAbsent: true,
                        hasExtra: false,
                        hasLess: false,
                        isLate: false,
                        isUnscheduled: false,
                        isShiftChange: false);

                    var applicable = waivers.Where(w => w.waiveType != WaiverService.WaiveType.None).ToList();
                    string combinedWaiveTypes = applicable.Any() ? string.Join(" + ", applicable.Select(w => w.waiveType.ToString())) : null;
                    double waivedTime = applicable.Sum(w => w.waivedTime ?? 0);

                    // Premium rule for ABSENT
                    double premium = applicable.Any() ? 0 : 75;

                    // Waiver variance: absent → actual diff 0
                    double waiverVariance = 0;
                    if (waivedTime > 0)
                    {
                        waiverVariance = Math.Round(0 - (waivedTime * 60), 1);
                    }

                    list.Add(new ExcelModel
                    {
                        EmployeeName = empName,
                        scheduleInTime = srow["In"]?.ToString(),
                        scheduleOutTime = srow["Out"]?.ToString(),
                        InTime = null,
                        OutTime = null,
                        TimeCard = string.Empty,
                        DepartmentName = string.Empty,
                        TimeLength = srow["Hrs"]?.ToString(),
                        ExtraHoursWorked = null,
                        LessHoursWorked = null,
                        Absent = true,
                        UnScheduled = null,
                        IsShiftChange = false,
                        NewShiftStart = null,
                        NewShiftEnd = null,
                        ActualWorkHours = null,
                        bonus = premium,
                        WaiveType = combinedWaiveTypes,
                        WaivedTime = waivedTime == 0 ? null : waivedTime,
                        WaiverVarianceMinutes = waiverVariance == 0 ? null : waiverVariance
                    });

                    continue;
                }

                // --- Scheduled & punched: process fully ---
                ProcessScheduledEmployee(srow, punchRows, waiverService, date, shortDurationEmployees, list, punchRecord);
            }

            // --- Helpers for time-only parsing & anchoring to the report date ---
            static string NormalizeApSuffixLocal(string s)
            {
                if (string.IsNullOrWhiteSpace(s)) return s;
                s = s.Trim().ToUpperInvariant();
                var m = System.Text.RegularExpressions.Regex.Match(s, @"^(\d{1,2}):(\d{2})\s*([AP])$",
                    System.Text.RegularExpressions.RegexOptions.CultureInvariant);
                if (m.Success) return $"{m.Groups[1].Value}:{m.Groups[2].Value} {(m.Groups[3].Value == "A" ? "AM" : "PM")}";
                return s;
            }
            static bool TryParseClock(string s, out TimeSpan ts)
            {
                ts = default;
                if (string.IsNullOrWhiteSpace(s)) return false;
                s = NormalizeApSuffixLocal(s);
                DateTime dt;
                string[] fmts = { "h:mm tt", "hh:mm tt", "h:mm", "hh:mm" };
                foreach (var f in fmts)
                {
                    if (DateTime.TryParseExact(s, f, System.Globalization.CultureInfo.InvariantCulture,
                                               System.Globalization.DateTimeStyles.None, out dt))
                    {
                        ts = dt.TimeOfDay;
                        return true;
                    }
                }
                // last resort
                if (DateTime.TryParse(s, out dt)) { ts = dt.TimeOfDay; return true; }
                return false;
            }
            static bool BuildAnchoredInterval(DateTime targetDate, string inStr, string outStr, out DateTime anchoredIn, out DateTime anchoredOut)
            {
                anchoredIn = default; anchoredOut = default;

                bool hasIn = TryParseClock(inStr, out var inTs);
                bool hasOut = TryParseClock(outStr, out var outTs);

                if (!hasIn && !hasOut) return false;

                if (hasIn && hasOut)
                {
                    anchoredIn = targetDate.Date + inTs;
                    anchoredOut = targetDate.Date + outTs;
                    // cross-midnight if clock-out earlier than clock-in
                    if (anchoredOut <= anchoredIn) anchoredOut = anchoredOut.AddDays(1);
                    return true;
                }

                // Only one side present — still anchor to date and give a narrow interval
                if (hasIn)
                {
                    anchoredIn = targetDate.Date + inTs;
                    anchoredOut = anchoredIn.AddHours(1); // minimal window; just to test intersection
                    return true;
                }
                else // hasOut
                {
                    anchoredOut = targetDate.Date + outTs;
                    anchoredIn = anchoredOut.AddHours(-1);
                    if (anchoredOut <= anchoredIn) anchoredOut = anchoredOut.AddDays(1);
                    return true;
                }
            }
            static bool IntersectsDay(DateTime intervalStart, DateTime intervalEnd, DateTime day)
            {
                var dayStart = day.Date;
                var dayEnd = dayStart.AddDays(1); // open end
                var a = intervalStart; var b = intervalEnd;
                var maxStart = (a > dayStart) ? a : dayStart;
                var minEnd = (b < dayEnd) ? b : dayEnd;
                return maxStart < minEnd;
            }


            // --- Unscheduled employees (punched but not on schedule) ---
            // --- Unscheduled employees (punched but not on schedule) ---
            foreach (var punchName in GetUniquePunchEmployees(punchRecord))
            {
                string punchNameModified = punchName.Split(',')
                                        .Select(s => s.Trim())
                                        .Reverse()
                                        .Aggregate((a, b) => $"{a} {b}");

                if (processed.Any(x => x.ToLower() == punchNameModified.ToLower())) continue;

                var punchRows = FindPunchRows(punchRecord, punchName);
                if (punchRows.Count == 0) continue;

                int inIdx = GetColumnIndex(punchRecord, "In");
                int outIdx = GetColumnIndex(punchRecord, "Out");
                int timeIdx = GetColumnIndex(punchRecord, "Time");
                int timeCardIdx = GetColumnIndex(punchRecord, "Time Card");
                int deptIdx = GetColumnIndex(punchRecord, "Department");

                string firstIn = (inIdx >= 0) ? punchRows.First()[inIdx]?.ToString() : null;
                string lastOut = (outIdx >= 0) ? punchRows.Last()[outIdx]?.ToString() : null;

                // Anchor punches to the report date and keep only those intersecting that day
                DateTime targetDate = date.ConvertStringToDateTimeFormat();
                if (!BuildAnchoredInterval(targetDate, firstIn, lastOut, out var anchoredIn, out var anchoredOut))
                    continue;

                if (!IntersectsDay(anchoredIn, anchoredOut, targetDate))
                    continue;

                // Treat as EXTRA work day (unscheduled)
                var waivers = waiverService.GetBehaviorBasedWaivers(
                    punchNameModified, date,
                    isAbsent: false,
                    hasExtra: true,
                    hasLess: false,
                    isLate: false,
                    isUnscheduled: true,
                    isShiftChange: false);

                var applicable = waivers.Where(w => w.waiveType != WaiverService.WaiveType.None).ToList();
                string combinedWaiveTypes = applicable.Any() ? string.Join(" + ", applicable.Select(w => w.waiveType.ToString())) : null;
                double waivedTime = applicable.Sum(w => w.waivedTime ?? 0);

                // Premium for EXTRA unless Scheduled_Pick exists
                bool suppressPremium = applicable.Any(w =>
                       w.waiveType == WaiverService.WaiveType.Scheduled_Pick ||
                       w.waiveType == WaiverService.WaiveType.Scheduled_Following ||
                       w.waiveType == WaiverService.WaiveType.Scheduled_Drop ||
                       w.waiveType == WaiverService.WaiveType.Tardiness_SickPay ||
                       w.waiveType == WaiverService.WaiveType.Tardiness_NoShow
                );

                double premium = suppressPremium ? 0 : 15;

                string actualHours = timeIdx >= 0 ? punchRows.Last()[timeIdx]?.ToString() : null;
                string timeCard = timeCardIdx >= 0 ? punchRows.First()[timeCardIdx]?.ToString() : null;
                string department = deptIdx >= 0 ? punchRows.First()[deptIdx]?.ToString() : null;

                list.Add(new ExcelModel
                {
                    EmployeeName = punchNameModified,
                    scheduleInTime = null,
                    scheduleOutTime = null,
                    InTime = firstIn,
                    OutTime = lastOut,
                    TimeCard = timeCard,
                    DepartmentName = department,
                    TimeLength = null,
                    ActualWorkHours = actualHours,
                    ExtraHoursWorked = null,
                    LessHoursWorked = null,
                    Absent = false,
                    UnScheduled = true,
                    IsShiftChange = false,
                    NewShiftStart = null,
                    NewShiftEnd = null,
                    bonus = premium,
                    WaiveType = combinedWaiveTypes,
                    WaivedTime = waivedTime == 0 ? null : waivedTime,
                    WaiverVarianceMinutes = null
                });
            }

            return list;
        }

        // ---------- Scheduled employee processor ----------
        private void ProcessScheduledEmployee(
      DataRow scheduleRow,
      List<DataRow> punchRows,
      WaiverService waiverService,
      string date,
      List<string> shortDurationEmployees,
      List<ExcelModel> list,
      DataTable punchRecord)
        {
            // ---------------------------------------------------------
            // Helpers
            // ---------------------------------------------------------
            string NormalizeAP(string s)
            {
                if (string.IsNullOrWhiteSpace(s)) return s;
                s = s.Trim().ToUpper();
                var m = Regex.Match(s, @"^(\d{1,2}):(\d{2})\s*([AP])$");
                if (m.Success)
                    return $"{m.Groups[1].Value}:{m.Groups[2].Value} {(m.Groups[3].Value == "A" ? "AM" : "PM")}";
                return s;
            }

            bool ParseSmart(string s, out DateTime dt)
            {
                s = NormalizeAP(s);
                string[] fmts = { "h:mm tt", "hh:mm tt", "h:mm", "hh:mm" };
                foreach (var f in fmts)
                {
                    if (DateTime.TryParseExact(s, f, CultureInfo.InvariantCulture, DateTimeStyles.None, out dt))
                        return true;
                }
                return DateTime.TryParse(s, out dt);
            }

            // ---------------------------------------------------------
            // READ SCHEDULE
            // ---------------------------------------------------------
            string empName = scheduleRow["Name"]?.ToString() ?? "";
            string schedInRaw = scheduleRow["In"]?.ToString() ?? "";
            string schedOutRaw = scheduleRow["Out"]?.ToString() ?? "";
            string hrsAlloc = scheduleRow["Hrs"]?.ToString() ?? "";

            ParseSmart(schedInRaw, out var schedIn);
            ParseSmart(schedOutRaw, out var schedOut);

            if (schedOut <= schedIn) schedOut = schedOut.AddDays(1);

            // ---------------------------------------------------------
            // READ PUNCHES
            // ---------------------------------------------------------
            int idxIn = GetColumnIndex(punchRecord, "In");
            int idxOut = GetColumnIndex(punchRecord, "Out");
            int idxTime = GetColumnIndex(punchRecord, "Time") + 1;
            int idxCard = GetColumnIndex(punchRecord, "Time Card");
            int idxDept = GetColumnIndex(punchRecord, "Department");

            string inStr = punchRows.Select(r => r[idxIn]?.ToString()).FirstOrDefault(v => !string.IsNullOrWhiteSpace(v));
            string outStr = punchRows.Select(r => r[idxOut]?.ToString()).LastOrDefault(v => !string.IsNullOrWhiteSpace(v));

            ParseSmart(inStr, out var punchIn);
            ParseSmart(outStr, out var punchOut);

            if (punchOut <= punchIn) punchOut = punchOut.AddDays(1);

            string actualHours = idxTime >= 0 ? (punchRows.Last()[idxTime]?.ToString() ?? "") : "";

            // ---------------------------------------------------------
            // CALCULATE DELTAS
            // ---------------------------------------------------------
            const int tol = 15;

            double lateStartMin = (punchIn - schedIn).TotalMinutes > tol ? (punchIn - schedIn).TotalMinutes : 0;
            double earlyStartMin = (schedIn - punchIn).TotalMinutes > tol ? (schedIn - punchIn).TotalMinutes : 0;

            double earlyLeaveMin = (schedOut - punchOut).TotalMinutes > tol ? (schedOut - punchOut).TotalMinutes : 0;
            double lateLeaveMin = (punchOut - schedOut).TotalMinutes > tol ? (punchOut - schedOut).TotalMinutes : 0;

            double rawExtraHours = 0;
            double rawLessHours = 0;

            if (double.Parse(hrsAlloc) < double.Parse(actualHours))
            {
                rawExtraHours =
                    Math.Round((earlyStartMin + lateLeaveMin) / 60.0, 2);
            }
            else
            {
                rawLessHours =
                   Math.Round((lateStartMin + earlyLeaveMin) / 60.0, 2);
            }
            // ---------------------------------------------------------
            // Shift-change detection
            // ---------------------------------------------------------
            bool sameDur = Math.Abs(((schedOut - schedIn) - (punchOut - punchIn)).TotalMinutes) <= 15;
            bool isShiftChange = sameDur &&
                                 (earlyStartMin > 0 || lateStartMin > 0 || earlyLeaveMin > 0);

            bool isLate = lateStartMin > 0;
            bool hasExtra = rawExtraHours > 0;
            bool hasLess = rawLessHours > 0;

            // ---------------------------------------------------------
            // Schedule vs Punch messaging
            // ---------------------------------------------------------
            string schedVsIn =
                lateStartMin > 0 ? $"Late by {Math.Round(lateStartMin)} min" :
                earlyStartMin > 0 ? $"Early by {Math.Round(earlyStartMin)} min" :
                "On time";

            string schedVsOut =
                lateLeaveMin > 0 ? $"Late by {Math.Round(lateLeaveMin)} min" :
                earlyLeaveMin > 0 ? $"Early by {Math.Round(earlyLeaveMin)} min" :
                "On time";

            bool crossesMidnight = schedOut.Date > schedIn.Date;
            string waiverDate = date;

            //// If overnight AND the issue is related to end-of-shift behavior,
            //// move waiver date to next day
            //if (crossesMidnight && hasExtra)
            //{
            //    // Extra caused by late leave → belongs to next day
            //    if (lateLeaveMin > 0 && earlyStartMin == 0)
            //    {
            //        waiverDate = date
            //            .ConvertStringToDateTimeFormat()
            //            .AddDays(1)
            //            .ToString("yyyy-MM-dd");
            //    }

            //    // Extra caused by early start → stays on same day
            //    // (no change needed, explicit for clarity)
            //}

            // ---------------------------------------------------------
            // GET WAIVERS
            // ---------------------------------------------------------
            var waivers = waiverService.GetBehaviorBasedWaivers(
                empName,
                waiverDate,
                isAbsent: false,
                hasExtra: hasExtra,
                hasLess: hasLess,
                isLate: isLate,
                isUnscheduled: false,
                isShiftChange: isShiftChange);

            var applicable = waivers.Where(w => w.waiveType != WaiverService.WaiveType.None).ToList();
            string waiveList = applicable.Any()
                ? string.Join(" + ", applicable.Select(w => w.waiveType))
                : null;

            // extract hours for drop/pick
            double totalDropMin = applicable
                .Where(w => w.waiveType == WaiverService.WaiveType.Scheduled_Drop)
                .Sum(w => (w.waivedTime ?? 0) * 60);

            double totalPickMin = applicable
                .Where(w => w.waiveType == WaiverService.WaiveType.Scheduled_Pick)
                .Sum(w => (w.waivedTime ?? 0) * 60);

            // ---------------------------------------------------------
            // PREMIUM CALCULATION
            // ---------------------------------------------------------
            double premium = 0;

            if (hasExtra)
            {
                bool suppress =
                    applicable.Any(w =>
                        w.waiveType == WaiverService.WaiveType.Scheduled_Pick ||
                        w.waiveType == WaiverService.WaiveType.Scheduled_Following);

                premium = suppress ? 0 : 15;
            }

            if (hasLess)
            {
                bool suppress =
                    applicable.Any(w =>
                        w.waiveType == WaiverService.WaiveType.Scheduled_Drop ||
                        w.waiveType == WaiverService.WaiveType.Tardiness_LateArrival ||
                        w.waiveType == WaiverService.WaiveType.Tardiness_SickPay ||
                        w.waiveType == WaiverService.WaiveType.Tardiness_NoShow);

                premium = suppress ? 0 : 75;
            }

            if (isShiftChange)
            {
                if (applicable.Count == 0)
                {
                    premium = 15;
                }
                else
                {
                    isShiftChange = false;
                }
            }
            double bonus100 = GetEmployeeBonusIfArrivedWithin11hrs(empName, shortDurationEmployees);
            if (bonus100 > 0)
                premium += bonus100;

            // ---------------------------------------------------------
            // WAIVER VARIANCE — correct partial suppression
            // ---------------------------------------------------------
            bool wLate = applicable.Any(w =>
                w.waiveType == WaiverService.WaiveType.Tardiness_LateArrival ||
                w.waiveType == WaiverService.WaiveType.Scheduled_Following);

            bool wDrop = applicable.Any(w =>
                w.waiveType == WaiverService.WaiveType.Scheduled_Drop ||
                w.waiveType == WaiverService.WaiveType.Tardiness_SickPay ||
                w.waiveType == WaiverService.WaiveType.Tardiness_NoShow);

            bool wPick = applicable.Any(w =>
                w.waiveType == WaiverService.WaiveType.Scheduled_Pick);

            // Total raw behaviour in minutes
            double totalExtraMin = rawExtraHours == 0 ? 0 : (earlyStartMin + lateLeaveMin);          // ALL extra
            double totalLessMin = rawLessHours == 0 ? 0 :(lateStartMin + earlyLeaveMin);          // ALL less

            double unExtra = totalExtraMin;
            double unLess = totalLessMin;

            // 1) Late arrival / following → waive lateStart part of "less"
            if (wLate && lateStartMin > 0)
            {
                double covered = Math.Min(unLess, lateStartMin);
                unLess -= covered;
            }

            // 2) Drop / Sick / NoShow → waive "less" minutes (early leave etc.)
            if (wDrop && totalDropMin > 0)
            {
                double covered = Math.Min(unLess, totalDropMin);
                unLess -= covered;
            }

            // 3) Pick → waive "extra" minutes (early start OR late leave)
            if (wPick && totalPickMin > 0)
            {
                double covered = Math.Min(unExtra, totalPickMin);
                unExtra -= covered;
            }

            // Clamp to zero
            if (unExtra < 0) unExtra = 0;
            if (unLess < 0) unLess = 0;

            // Net unwaived minutes
            double netUnwaived = unExtra - unLess;
            double variance = Math.Abs(netUnwaived) >= 1 ? Math.Round(netUnwaived, 1) : 0;


            if (variance > 15) premium += 15;
            else if (variance < -15) premium += 75;

            double waivedTimeHours =
                (totalPickMin - totalDropMin) == 0 ? 0 :
                Math.Abs((totalPickMin - totalDropMin) / 60.0);

            if (waivedTimeHours < 0.01) waivedTimeHours = 0;
            if (Math.Abs(variance) < 1) variance = 0;

            // ---------------------------------------------------------
            // BUILD MODEL
            // ---------------------------------------------------------
            string card = idxCard >= 0 ? punchRows.First()[idxCard]?.ToString() : "";
            string dept = idxDept >= 0 ? punchRows.First()[idxDept]?.ToString() : "";

            list.Add(new ExcelModel
            {
                EmployeeName = empName,
                TimeCard = card,
                DepartmentName = dept,

                scheduleInTime = schedInRaw,
                scheduleOutTime = schedOutRaw,

                InTime = inStr,
                OutTime = outStr,
                TimeLength = hrsAlloc,
                ActualWorkHours = actualHours,

                ScheduledVsPunchedIn = schedVsIn,
                ScheduledVsPunchedOut = schedVsOut,

                ExtraHoursWorked = rawExtraHours > 0 ? rawExtraHours : null,
                LessHoursWorked = rawLessHours > 0 ? rawLessHours : null,

                Absent = false,
                UnScheduled = null,
                IsShiftChange = isShiftChange,
                NewShiftStart = isShiftChange ? inStr : null,
                NewShiftEnd = isShiftChange ? outStr : null,

                bonus = premium,
                WaiveType = waiveList,
                WaivedTime = waivedTimeHours == 0 ? null : Math.Round(waivedTimeHours, 2),
                WaiverVarianceMinutes = variance == 0 ? null : variance
            });
        }



        private List<DataRow> FindPunchRows(DataTable punchRecord, string scheduleName)
        {
            var punchRows = new List<DataRow>();
            bool isEmployeeRowFound = false, isPunchFound = false;

            for (int i = 0; i < punchRecord.Rows.Count - 1; i++)
            {
                string text = punchRecord.Rows[i][2].ToString().Trim();
                if ((!string.IsNullOrEmpty(text) && text.Contains("Employee Name")) || isEmployeeRowFound)
                {
                    isEmployeeRowFound = true;
                    var nameText = punchRecord.Rows[i + 1][2].ToString();
                    var lastname = nameText.Split(',').FirstOrDefault()?.Trim();
                    var firstName = nameText.Split(',').LastOrDefault()?.Trim();

                    if (string.IsNullOrWhiteSpace(firstName) && string.IsNullOrWhiteSpace(lastname)) continue;

                    if (scheduleName.ToLower().Contains(lastname.ToLower()) && scheduleName.ToLower().Contains(firstName.ToLower()))
                    {
                        punchRows.Add(punchRecord.Rows[i + 1]);
                        isPunchFound = true;

                        // Collect rows until next employee block
                        for (int k = i + 2; k < punchRecord.Rows.Count; k++)
                        {
                            string nextHeaderCheck = punchRecord.Rows[k][2].ToString().Trim();
                            bool isLastRow = string.IsNullOrWhiteSpace(punchRecord.Rows[k][5].ToString());
                            if (!string.IsNullOrEmpty(nextHeaderCheck) || isLastRow) break;
                            punchRows.Add(punchRecord.Rows[k]);
                        }
                        if (isPunchFound) break;
                    }
                }
            }
            return punchRows;
        }

        private static string NormalizeApSuffix(string s)
        {
            if (string.IsNullOrWhiteSpace(s)) return s;
            s = s.Trim().ToUpper();

            // Convert "12:18 P" -> "12:18 PM", "9:05 A" -> "9:05 AM"
            // Only touch when a single trailing A/P follows a time.
            var m = System.Text.RegularExpressions.Regex.Match(s, @"^(\d{1,2}):(\d{2})\s*([AP])$");
            if (m.Success)
            {
                return $"{m.Groups[1].Value}:{m.Groups[2].Value} {(m.Groups[3].Value == "A" ? "AM" : "PM")}";
            }

            // Already has AM/PM or is 24h time -> return as-is
            return s;
        }

        private static bool TryParseTime(string s, out DateTime dt)
        {
            s = NormalizeApSuffix(s);
            // Try common formats; fall back to DateTime.Parse
            string[] fmts = { "h:mm tt", "hh:mm tt", "h:mm", "hh:mm" };
            foreach (var f in fmts)
            {
                if (DateTime.TryParseExact(s, f, System.Globalization.CultureInfo.InvariantCulture,
                                           System.Globalization.DateTimeStyles.None, out dt))
                    return true;
            }
            return DateTime.TryParse(s, out dt);
        }



        public static HashSet<string> GetUniquePunchEmployees(DataTable punchRecord)
        {
            HashSet<string> employees = new HashSet<string>();
            for (int i = 0; i < punchRecord.Rows.Count; i++)
            {
                string rowVal = punchRecord.Rows[i][2].ToString().Trim();
                if (!string.IsNullOrEmpty(rowVal) && rowVal.Contains(",")) // "Last, First"
                {
                    employees.Add(rowVal);
                }
            }
            return employees;
        }
    }
}
