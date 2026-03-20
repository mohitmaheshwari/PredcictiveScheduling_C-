using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PredictiveSchedulingPortal.Classes
{
    internal class ConfigurationFile
    {
        [JsonProperty("SenderName")]
        public string SenderName { get; set; }

        [JsonProperty("Designation")]
        public string Designation { get; set; }

        [JsonProperty("GroupName")]
        public string GroupName { get; set; }

        [JsonProperty("PhoneNumber")]
        public string PhoneNumber { get; set; }

        [JsonProperty("SendEmail")]
        public string SendEmail { get; set; }

        public static ConfigurationFile config { get; set; }

        [JsonProperty("LogPath")]
        public static string? LogPath { get; set; }

        public static void LoadConfig()
        {
            var text = File.ReadAllText("Classes\\config.json");
            config = JsonConvert.DeserializeObject<ConfigurationFile>(text);
        }

    }
}
