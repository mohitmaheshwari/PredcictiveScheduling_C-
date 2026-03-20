using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeTimeManagementSystem
{
    public class RootObject
    {
        public bool Status { get; set; }
        public string Message { get; set; }
        public List<RequestData> Data { get; set; }
    }

    public class RequestData
    {
        public int Id { get; set; }
        public string RequestDate_EST { get; set; }
        public string RequestDate { get; set; }
        public string EmployeeName { get; set; }
        public string CountryCode { get; set; }
        public string MobileNumber { get; set; }
        public string RestaurantLocation { get; set; }
        public string SelectedDate { get; set; }
        public string Reason { get; set; }
        public string DropDate { get; set; }
        public string DropHours { get; set; }
        public string ReplacementName { get; set; }
        public string PickDate { get; set; }
        public string PickHours { get; set; }
        public string ScheduledEmployee { get; set; }
        public string? DayOffFrom { get; set; }
        public string? DayOffTo { get; set; }
        public string DayOffReason { get; set; }
        public string FollowingShiftDate { get; set; }
        public string FollowingShiftHoursFrom { get; set; }
        public string FollowingShiftHoursTo { get; set; }
        public string FollowingShiftPosition { get; set; }
    }
}
