using PredictiveSchedulingPortal.Classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PredictiveSchedulingPortal.Helpers
{
    internal class EmailHelper
    {
        public static string GenerateEmail(string templatePath, string htmlTable, string imagePath, string teamName)
        {
            string template = File.ReadAllText(templatePath);
            template = template.Replace("@FirstTable", htmlTable);
            template = template.Replace("@SecondTable", imagePath);
            template = template.Replace("@TeamName", teamName);
            template = template.Replace("@SenderName", ConfigurationFile.config.SenderName);
            template = template.Replace("@groupName", ConfigurationFile.config.GroupName);
            template = template.Replace("@contactNumber", ConfigurationFile.config.PhoneNumber);
            template = template.Replace("@senderEmail", ConfigurationFile.config.SendEmail);
            template = template.Replace("@senderDesignation", ConfigurationFile.config.Designation);

            template = template.Replace("<img   alt=\"Sales Report Image\">", $"<img src='data:image/jpeg;base64,\" + {imagePath} + @\"' />");
            return template;
        }
    }
}
