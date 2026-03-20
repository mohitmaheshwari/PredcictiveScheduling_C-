using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PredictiveSchedulingPortal.Classes
{
    public static class WaiverDecisionRegistry
    {
        // Key = EMPLOYEE|DATE
        public static Dictionary<string, WaiverDecision> Decisions
            = new(StringComparer.OrdinalIgnoreCase);

        public static string Key(string name, string date)
            => $"{name.Trim().ToUpperInvariant()}|{date}";
    }

    public class WaiverDecision
    {
        public string EmployeeName { get; set; }
        public string Date { get; set; }

        public HashSet<string> Applied { get; } = new();
        public Dictionary<string, string> Suppressed { get; } = new();
    }


}
