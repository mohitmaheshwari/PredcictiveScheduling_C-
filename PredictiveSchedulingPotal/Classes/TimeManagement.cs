using MathNet.Numerics.Interpolation;
using Newtonsoft.Json.Linq;
using NPOI.SS.Formula.Functions;
using PredictiveSchedulingPortal.Classes;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using static System.Net.WebRequestMethods;
using File = System.IO.File;

namespace EmployeeTimeManagementSystem
{
    internal class TimeManagement
    {
        public async Task FindEmployeesDebtTime(
     string schedulreReportPath,
     string punchRecordPath,
     string fromDate,
     string toDate,
     string restaurantLocation)
        {
            var api = new ApiClient();
            string apiUrl = "https://api.delightrgext.xyz";
            var filePath = @"predictive scheduling premiums.xlsx";

            if (System.IO.File.Exists(filePath))
            {
                System.IO.File.Delete(filePath);
            }

            var scheduleEndpoint = $"/admin/get-emp-data?fromDate={fromDate}&toDate={toDate}&type=Schedule";
            var tardinessEndpoint = $"/admin/get-emp-data?fromDate={fromDate}&toDate={toDate}&type=Tardiness";

            List<RequestData> scheduleRecords =
                await api.GetAllRecordsAsync(apiUrl, scheduleEndpoint);

            List<RequestData> tardinessRecords =
                await api.GetAllRecordsAsync(apiUrl, tardinessEndpoint);

         
            scheduleRecords = scheduleRecords
                .Where(r => r.RestaurantLocation == restaurantLocation)
                .ToList();

            tardinessRecords = tardinessRecords
                .Where(r => r.RestaurantLocation == restaurantLocation)
                .ToList();


            var scheduledreport = ExcelHelper.ReadXLS(schedulreReportPath);
            var dataInstance = new DataHelper();
            var allDates = dataInstance.GetDateFromTable(scheduledreport);

            var missingApiRecordsPerDate = new Dictionary<string, List<RequestData>>();
            DataTable? previousPunch = null;

            foreach (var dateStr in allDates)
            {
                if (!DateTime.TryParseExact(
                        dateStr,
                        new[] { "MM/dd/yyyy", "M/d/yyyy", "MM-d-yyyy", "M-d-yyyy" },
                        CultureInfo.InvariantCulture,
                        DateTimeStyles.None,
                        out var currentDate))
                {
                    continue;
                }

                var tableForDate = dataInstance.CreateDatatable(scheduledreport, dateStr);
                var punchRecordPrev = previousPunch;

                var punchRecord = ExcelHelper.ReadPunchRecords(punchRecordPath, dateStr);

                ExcelHelper.CreateExcel(
                    tableForDate,
                    punchRecord,
                    dateStr,
                    filePath,
                    scheduleRecords,
                    tardinessRecords,
                    punchRecordPrev);

                previousPunch = punchRecord;

                var scheduledEmployees = tableForDate.AsEnumerable()
                    .Select(r => r.Field<string>("Name")?.Trim().ToUpper())
                    .Distinct()
                    .ToHashSet();

            }

            ExcelHelper.AddSummarySheetToExcel(
                filePath,
                scheduleRecords,
                tardinessRecords,
                missingApiRecordsPerDate);
        }

    }
}
