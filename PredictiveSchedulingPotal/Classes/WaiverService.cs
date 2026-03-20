// ============================================
// WaiverService.cs (Behavior-driven multi-waiver logic)
// ============================================
using PredictiveSchedulingPortal.Classes;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EmployeeTimeManagementSystem
{
    public class WaiverService
    {
        public enum WaiveType
        {
            None = 0,
            Scheduled_Drop,
            Scheduled_Pick,
            Scheduled_DayOff,
            Scheduled_Following,
            Tardiness_LateArrival,
            Tardiness_NoShow,
            Tardiness_SickPay
        }

        private readonly List<RequestData> _scheduleRecords;
        private readonly List<RequestData> _tardinessRecords;

        public WaiverService(List<RequestData> scheduleRecords, List<RequestData> tardinessRecords)
        {
            _scheduleRecords = scheduleRecords ?? new List<RequestData>();
            _tardinessRecords = tardinessRecords ?? new List<RequestData>();
        }

        /// <summary>
        /// Returns waivers that justify the observed behavior for the given date/employee.
        /// Handles multiple waivers (Drop + Pick) and ties them to specific behaviors.
        /// </summary>
        public List<(WaiveType waiveType, double? waivedTime)> GetBehaviorBasedWaivers(
    string employeeName,
    string date,
    bool isAbsent,
    bool hasExtra,
    bool hasLess,
    bool isLate,
    bool isUnscheduled,
    bool isShiftChange)
        {
            DateTime targetDate = date.ConvertStringToDateTimeFormat();
            string emp = (employeeName ?? string.Empty).Trim().ToUpper();
            var results = new List<(WaiveType, double?)>();

            // Fetch all waivers for this employee on this date
            var waiversForDay = GetScheduledWaivers(emp, targetDate).ToList();

            bool hasDrop = waiversForDay.Any(w => w.type == WaiveType.Scheduled_Drop);
            bool hasPick = waiversForDay.Any(w => w.type == WaiveType.Scheduled_Pick);
            bool hasDayOff = waiversForDay.Any(w => w.type == WaiveType.Scheduled_DayOff);
            bool hasFollowing = waiversForDay.Any(w => w.type == WaiveType.Scheduled_Following);

            double? dropHours = waiversForDay.FirstOrDefault(w => w.type == WaiveType.Scheduled_Drop).hours;
            double? pickHours = waiversForDay.FirstOrDefault(w => w.type == WaiveType.Scheduled_Pick).hours;

            // --------------------------------------------------
            // 1️⃣ TRUE SHIFT CHANGE (Drop + Pick, same duration)
            // --------------------------------------------------
            if (isShiftChange && hasDrop && hasPick && !hasLess && !hasExtra)
            {
                results.Add((WaiveType.Scheduled_Drop, dropHours));
                results.Add((WaiveType.Scheduled_Pick, pickHours));
            }

            // --------------------------------------------------
            // 2️⃣ PARTIAL SWAP (Drop + Pick both exist but worked less)
            // --------------------------------------------------
            if ((hasLess || hasExtra) && hasDrop && hasPick)
            {
                results.Add((WaiveType.Scheduled_Drop, dropHours));
                results.Add((WaiveType.Scheduled_Pick, pickHours));
            }

            // --------------------------------------------------
            // 3️⃣ LATE ARRIVAL
            // --------------------------------------------------
            if (isLate)
            {
                if (hasFollowing)
                    results.Add((WaiveType.Scheduled_Following, null));
                else if (HasTardinessReason(emp, targetDate, "scheduled work shift"))
                    results.Add((WaiveType.Tardiness_LateArrival, null));
            }

            // --------------------------------------------------
            // 4️⃣ WORKED LESS (no shift-change)
            // --------------------------------------------------
            if (hasLess && !isAbsent && !(hasDrop && hasPick))
            {
                if (hasDrop)
                    results.Add((WaiveType.Scheduled_Drop, dropHours));
                else if (HasTardinessReason(emp, targetDate, "did not come to work") &&
                         !HasTardinessReason(emp, targetDate, "sick"))
                    results.Add((WaiveType.Tardiness_NoShow, null));
                else if (HasTardinessReason(emp, targetDate, "sick"))
                    results.Add((WaiveType.Tardiness_SickPay, null));
            }

            // --------------------------------------------------
            // 5️⃣ WORKED EXTRA
            // --------------------------------------------------
            if (hasExtra && !(hasDrop && hasPick))
            {
                if (hasPick)
                    results.Add((WaiveType.Scheduled_Pick, pickHours));
            }

            // --------------------------------------------------
            // 6️⃣ ABSENT
            // --------------------------------------------------
            if (isAbsent)
            {
                if (hasDayOff)
                    results.Add((WaiveType.Scheduled_DayOff, null));
                else if (hasDrop)
                    results.Add((WaiveType.Scheduled_Drop, dropHours));
                else if (HasTardinessReason(emp, targetDate, "sick"))
                    results.Add((WaiveType.Tardiness_SickPay, null));
                else if (HasTardinessReason(emp, targetDate, "did not come to work"))
                    results.Add((WaiveType.Tardiness_NoShow, null));
            }
            if (isUnscheduled)
            {
                if (hasFollowing)
                    results.Add((WaiveType.Scheduled_Following, null));
            }
            
            if (results.Count == 0)
                results.Add((WaiveType.None, null));

            // =====================================================
            // 🔹 TAG FINAL DECISION (APPLIED / SUPPRESSED)
            // =====================================================
            var decision = GetDecision(emp, targetDate.Day,date);

            // 1️⃣ Tag APPLIED waivers
            foreach (var r in results)
            {
                if (r.Item1 != WaiveType.None)
                {
                    decision.Applied.Add(r.Item1.ToString());
                }
            }

            // 2️⃣ Detect SUPPRESSED TARDINESS
            bool hasAnyScheduledApplied =
                results.Any(r =>
                    r.Item1.ToString().StartsWith("Scheduled_"));

            bool hasAnyTardinessApplied =
                results.Any(r =>
                    r.Item1.ToString().StartsWith("Tardiness_"));

            // Tardiness exists in API but NOT applied
            bool tardinessExistsInApi =
                _tardinessRecords.Any(r =>
                    MatchEmployee(r.EmployeeName, emp) &&
                    DateTime.TryParse(r.SelectedDate, out var d) &&
                    d.Date == targetDate.Date);

            // Only suppress if Scheduled actually applied
            if (tardinessExistsInApi && !hasAnyTardinessApplied && hasAnyScheduledApplied)
            {
                decision.Suppressed["Tardiness"] = "Scheduled";
            }


            return results;
        }

        // =====================================================
        // Helpers
        // =====================================================

        /// <summary>
        /// Fetches all scheduled waivers for this employee on this date
        /// (can include multiple like Drop + Pick)
        /// </summary>
        private IEnumerable<(WaiveType type, double? hours)> GetScheduledWaivers(string emp, DateTime target)
        {
            foreach (var r in _scheduleRecords.Where(x => MatchEmployee(x.EmployeeName, emp)))
            {
                if (IsDayOff(target, r))
                    yield return (WaiveType.Scheduled_DayOff, null);

                if (IsDateMatch(r.DropDate, target))
                    yield return (WaiveType.Scheduled_Drop, ParseTimeToDecimalHours(r.DropHours));

                if (IsDateMatch(r.PickDate, target))
                    yield return (WaiveType.Scheduled_Pick, ParseTimeToDecimalHours(r.PickHours));

                if (IsDateMatch(r.FollowingShiftDate, target))
                    yield return (WaiveType.Scheduled_Following, null);
            }
        }

        private bool HasTardinessReason(string emp, DateTime target, string keyword)
        {
            string key = (keyword ?? string.Empty).Trim().ToLower();
            return _tardinessRecords.Any(r =>
                MatchEmployee(r.EmployeeName, emp)
                && DateTime.TryParse(r.SelectedDate, out var d)
                && d.Date == target.Date
                && (r.Reason ?? string.Empty).Trim().ToLower().Contains(key));
        }

        private static bool MatchEmployee(string recName, string empName) =>
            (recName ?? string.Empty).Trim().ToUpper() == empName.ToUpper();

        private static bool IsDateMatch(string inputDate, DateTime target) =>
            !string.IsNullOrWhiteSpace(inputDate) &&
            DateTime.TryParse(inputDate, out var d) &&
            d.Date == target.Date;

        private static bool IsDayOff(DateTime target, RequestData r)
        {
            bool hasFrom = DateTime.TryParse(r.DayOffFrom, out var from);
            bool hasTo = DateTime.TryParse(r.DayOffTo, out var to);
            return (hasFrom && hasTo && target >= from && target <= to)
                || (hasFrom && target.Date == from.Date)
                || (hasTo && target.Date == to.Date);
        }

        private static double? ParseTimeToDecimalHours(string timeStr)
        {
            if (string.IsNullOrWhiteSpace(timeStr)) return null;
            if (TimeSpan.TryParse(timeStr, out var ts)) return Math.Round(ts.TotalHours, 2);
            if (double.TryParse(timeStr, out var val)) return val;
            return null;
        }

        private WaiverDecision GetDecision(string emp, int day,string date)
        {
            string key = WaiverDecisionRegistry.Key(emp, day.ToString());

            if (!WaiverDecisionRegistry.Decisions.ContainsKey(key))
            {
                WaiverDecisionRegistry.Decisions[key] = new WaiverDecision
                {
                    EmployeeName = emp,
                    Date = date
                };
            }

            return WaiverDecisionRegistry.Decisions[key];
        }

    }
}
