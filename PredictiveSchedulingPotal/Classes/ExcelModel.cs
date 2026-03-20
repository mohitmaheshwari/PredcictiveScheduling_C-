using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeTimeManagementSystem
{
    public class ExcelModel
    {
        public string TimeCard { get; set; }
        public string EmployeeName { get; set; }
        public string DepartmentName { get; set; }
        public string InTime { get; set; }
        public string OutTime { get; set; }
        public string TimeLength { get; set; }
        public string ScheduledVsPunchedIn { get; set; } = "N/A";
        public string ScheduledVsPunchedOut { get; set; } = "N/A";
        public double? ExtraHoursWorked { get; set; }
        public double? LessHoursWorked { get; set; }
        public bool IsShiftChange { get; set; }
        public string NewShiftStart { get; set; }
        public string NewShiftEnd { get; set; }
        public string ActualWorkHours { get; set; }
        public bool? UnScheduled { get; set; }
        public bool? Absent { get; set; }
        public string scheduleInTime { get; set; }
        public string scheduleOutTime { get; set; }
        public double bonus { get; set; }

        // 🔹 New properties
        public string WaiveType { get; set; }
        public double? WaivedTime { get; set; }
        public double? WaiverVarianceMinutes { get; set; }

    }

}
