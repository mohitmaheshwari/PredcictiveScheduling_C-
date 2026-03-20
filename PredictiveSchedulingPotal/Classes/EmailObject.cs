using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PredictiveSchedulingPortal.Classes
{
    internal class EmailObject
    {
        public string MarketName { get; set; }
        public string PdfScreenshotPath { get; set; }
        public string ExcelScreenshotPath { get; set; }
        public List<string> Attachments { get; set; }

        public EmailObject()
        {
            Attachments = new List<string>();
        }
    }
}
