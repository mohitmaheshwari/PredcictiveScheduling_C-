using PredictiveSchedulingPortal;
using Microsoft.Web.WebView2.WinForms;
using Microsoft.Win32;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using Serilog;
using System.Data;
using Org.BouncyCastle.Pqc.Crypto.Lms;

namespace WinFormsApp1
{
    public partial class Form2 : Form
    {
        private DataTable dt = new DataTable();

        public string tempFilePath = string.Empty;

        public bool isExported;

        private string EmailFileName = string.Empty;

        private string MarketName = string.Empty;

        private string weeklySalesFile = string.Empty;

        private Form1 _form1;

        private string HtmlContent = string.Empty;

        private string WeekDetails = string.Empty;

        private string market_type = string.Empty;


        public Dictionary<string, string> htmlContentList { get; set; }
        public Dictionary<string, string> pdfScreenshotsDict { get; set; }

        public Form2(Form1 form1, Dictionary<string, string> HtmlContentList, string marketName, string weeklySalesReportFilePath, string weekDetails, Dictionary<string, string> psdfScreenshots)
        {
            Log.Information("Initiationg Form 2");
            InitializeComponent();
            _form1 = form1;
            emailFilePath.Text = GetLocalEmailFile();
            WeekDetails = weekDetails;

            MarketName = marketName;
            weeklySalesFile = weeklySalesReportFilePath;
            htmlContentList = new Dictionary<string, string>();
            htmlContentList = HtmlContentList;
            GenerateDynamicControls(htmlContentList);
            WeekDetails = weekDetails;
            pdfScreenshotsDict = psdfScreenshots;
        }

        private string GetLocalEmailFile()
        {
            Log.Information("Getting Email file in base directoy");
            string filePath = Path.Combine(Directory.GetCurrentDirectory().Split("bin").First(), "EmailTemplate", "Emails", "Email.xls");
            if (File.Exists(filePath))
            {
                Log.Information("File found");
                return filePath;
            }
            Log.Information("File not Found");
            return "";
        }

        private void GenerateDynamicControls(Dictionary<string, string> htmlContentList)
        {
            try
            {
                this.SuspendLayout();  // 🛑 Pause layout to prevent flicker

                // Setup sizes
                int columns = 2;
                int webViewWidth = 900;
                int webViewHeight = 400;  // ✅ Reduced height for smoother scroll
                int panelHeight = 70;
                int buttonWidth = webViewWidth;
                int buttonHeight = 50;
                int horizontalSpacing = 20;
                int verticalSpacing = 30;
                int xOffset = 50; // More margin
                int yOffset = 150; // Enough space after heading panel

                int currentX = xOffset;
                int currentY = yOffset;

                int currentColumn = 0;

                foreach (var kvp in htmlContentList)
                {
                    // === Panel ===
                    Panel panel = new Panel
                    {
                        Size = new Size(webViewWidth, panelHeight),
                        BackColor = Color.FromArgb(0, 122, 204),
                        Location = new Point(currentX, currentY)
                    };

                    Label headingLabel = new Label
                    {
                        Text = "View for " + kvp.Key,
                        ForeColor = Color.White,
                        Font = new Font("Segoe UI", 12f, FontStyle.Bold),
                        Dock = DockStyle.Fill,
                        TextAlign = ContentAlignment.MiddleCenter
                    };
                    panel.Controls.Add(headingLabel);
                    this.Controls.Add(panel);

                    // === WebView2 ===
                    WebView2 webView = new WebView2
                    {
                        Size = new Size(webViewWidth, webViewHeight),
                        Location = new Point(currentX, currentY + panelHeight + 5),
                        DefaultBackgroundColor = Color.White
                    };

                    // Save HTML to temp file
                    string tempFilePath = $"{kvp.Key}_temp.html";
                    File.WriteAllText(tempFilePath, kvp.Value);
                    Uri fileUri = new Uri(Path.Combine(Directory.GetCurrentDirectory(), tempFilePath));
                    webView.Source = fileUri;

                    this.Controls.Add(webView);

                    // === Send Email Button ===
                    RoundedButton sendEmailButton = new RoundedButton
                    {
                        Text = "Send Email for " + kvp.Key,
                        Size = new Size(buttonWidth, buttonHeight),
                        Location = new Point(currentX, currentY + panelHeight + webViewHeight + 10),
                        BackColor = Color.FromArgb(161, 196, 253)
                    };

                    string htmlContent = kvp.Value;
                    sendEmailButton.Click += (sender, e) =>
                    {
                        SendEmailButton_Click(sender, e, htmlContent);
                    };

                    this.Controls.Add(sendEmailButton);

                    // === Update Position ===
                    currentColumn++;

                    if (currentColumn >= columns)
                    {
                        currentColumn = 0;
                        currentX = xOffset;
                        currentY += panelHeight + webViewHeight + buttonHeight + verticalSpacing;
                    }
                    else
                    {
                        currentX += webViewWidth + horizontalSpacing;
                    }
                }

                // === Auto Scroll Handling ===
                this.AutoScroll = true;
                this.AutoScrollMinSize = new Size(this.ClientSize.Width - 50, currentY + 300);  // ✅ Allow scrolling nicely
            }
            catch (Exception ex)
            {
                Log.Information("Error while Initializing Form2: " + ex.ToString());
                MessageBox.Show("An error occurred while initializing the email view.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                this.ResumeLayout();  // ✅ Resume Layout
            }
        }


        private void SendEmailButton_Click(object sender, EventArgs e, string htmlContent)
        {
            button2_Click(sender, e);
        }

        private string GetEmailFileText()
        {
            RegistryKey key = Registry.CurrentUser.OpenSubKey("SOFTWARE\\MyApp");
            if (key != null)
            {
                object value = key.GetValue("FileSavePath");
                if (value != null)
                {
                    string fileName = value.ToString();
                    if (File.Exists(fileName))
                    {
                        return fileName;
                    }
                    return string.Empty;
                }
            }
            return string.Empty;
        }

        private void ExportToExcel(DataTable dataTable, string filePath)
        {
            IWorkbook workbook = new XSSFWorkbook();
            ISheet sheet = workbook.CreateSheet("Sheet1");
            IRow headerRow = sheet.CreateRow(0);
            foreach (DataColumn column in dataTable.Columns)
            {
                headerRow.CreateCell(column.Ordinal).SetCellValue(column.ColumnName);
            }
            for (int i = 0; i < dataTable.Rows.Count; i++)
            {
                DataRow dataRow = dataTable.Rows[i];
                IRow row = sheet.CreateRow(i + 1);
                foreach (DataColumn column in dataTable.Columns)
                {
                    row.CreateCell(column.Ordinal).SetCellValue(dataRow[column].ToString());
                }
            }
            using FileStream stream = new FileStream(filePath, FileMode.Create, FileAccess.Write);
            workbook.Write(stream);
        }

        private void Form2_Load(object sender, EventArgs e)
        {
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (!isExported)
            {
                if (MessageBox.Show("Warning : Are you sure you want to close this page", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    if (_form1 != null)
                    {
                        _form1.Focus();
                    }
                    Close();
                }
            }
            else
            {
                if (_form1 != null)
                {
                    _form1.Focus();
                }
                Close();
            }
        }

        private void webView21_Click(object sender, EventArgs e)
        {
        }

        //private void btnExportAsSheet_Click(object sender, EventArgs e)
        //{
        //    try
        //    {
        //        new DownloadPopup(htmlContentList, market_type).ShowDialog();
        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show(ex.Message);
        //    }
        //    isExported = true;
        //}

        //private void button2_Click(object sender, EventArgs e)
        //{
        //    Button btn = sender as Button;
        //    if (btn.Text.Equals("Send Email For All"))
        //    {
        //        Log.Information("Sending E-Mail for all Markets");
        //        int i;
        //        List<string> mailSentFor = new List<string>();
        //        for (i = 0; i < htmlContentList.Count; i++)
        //        {
        //            Log.Information($"Sending Email for {htmlContentList.Keys.ElementAt(i)}");
        //            try
        //            {
        //                button2.Text = "Sending Email for " + htmlContentList.Keys.ElementAt(i);
        //                button2.Enabled = false;
        //                List<EmailHelper.ExcelModel> EmailDetails = EmailHelper.GetEmailDetails(emailFilePath.Text);
        //                excelDetails = EmailDetails.Where((EmailHelper.ExcelModel x) => x.City.ToLower().Contains(htmlContentList.Keys.ElementAt(i).ToLower())).ToList();
        //                string subject = htmlContentList.Keys.ElementAt(i) + " Daily Dining Room Sales and First/Last Transactions Report";
        //                //string weeklyFile = market_type.ToLower().Contains("taco") ? GetWeeklyFilePath(market_type, htmlContentList.Keys.ElementAt(i) + ".xlsx") : GetWeeklyFilePath(market_type, htmlContentList.Keys.ElementAt(i) + ".xlsx");
        //                var emailSent = EmailHelper.SendMail(excelDetails.First().ToEmails, excelDetails.First().CCEmails, subject, htmlContentList.Values.ElementAt(i), "");
        //                button2.Enabled = true;
        //                button2.Text = $"Sent for {htmlContentList.Keys.ElementAt(i)}";
        //                Thread.Sleep(500);
        //                if (emailSent)
        //                {
        //                    Log.Information("Email sent successfully");
        //                    mailSentFor.Add(htmlContentList.Keys.ElementAt(i));
        //                }

        //            }
        //            catch (Exception ex)
        //            {
        //                Log.Information($"Error:- {ex}");
        //                MessageBox.Show("Error :- " + ex.Message);
        //            }
        //        }
        //        Thread.Sleep(500);
        //        button2.Text = "Send Email For All";
        //        if (mailSentFor.Count == htmlContentList.Count)
        //        {
        //            MessageBox.Show("Emails for all markets have been sent");
        //        }
        //        else
        //        {
        //            MessageBox.Show($"Email sent Successfully for {string.Join(',', mailSentFor.ToArray())} \nFailed For :- {string.Join(", ", htmlContentList.Keys.Except(mailSentFor))}");
        //        }
        //    }
        //    else
        //    {
        //        string marketName = btn.Text.Split("Send Email for").Last().Trim();
        //        Log.Information($"Sending email for {marketName}");
        //        btn.Text = "Sending Email for " + marketName;
        //        btn.Enabled = false;
        //        List<EmailHelper.ExcelModel> EmailDetails = EmailHelper.GetEmailDetails(emailFilePath.Text);
        //        excelDetails = EmailDetails.Where((EmailHelper.ExcelModel x) => x.City.ToLower().Contains(marketName.ToLower())).ToList();
        //        string subject = "";
        //        subject = marketName + "Daily Dining Room Sales and First/Last Transactions Report ";
        //        string htmlContent = htmlContentList[marketName.Replace("Send mail for","").Trim()];
        //        //string screenshotFile = pdfScreenshotsDict.Where(x => x.Key.Contains(marketName)).FirstOrDefault().Value;
        //        //Log.Information("sending email and taking attachment from path " + weeklyFile);
        //        var emailSent = EmailHelper.SendMail(excelDetails.First().ToEmails, excelDetails.First().CCEmails, subject, htmlContent, "");
        //        if (!emailSent)
        //        {
        //            btn.Text = "Sent Fail";
        //        }
        //        else
        //            btn.Text = "Sent";
        //        Thread.Sleep(3000);
        //        btn.Enabled = true;
        //        btn.Text = $"Send Email for {marketName}";
        //        if (emailSent)
        //        {
        //            Log.Information("Email sent successfully");
        //            MessageBox.Show("Email sent for " + marketName);
        //        }
        //    }
        //}

        private void button2_Click(object sender, EventArgs e)
        {
            // Your existing logic here...

            // After sending email
            //ShowToast("Emails Sent Successfully!");
        }

        //private void ShowToast(string message)
        //{
        //    var toast = new ToastNotification(message);
        //    // Position bottom right
        //    toast.Location = new Point(Screen.PrimaryScreen.WorkingArea.Width - toast.Width - 10,
        //                                Screen.PrimaryScreen.WorkingArea.Height - toast.Height - 10);
        //    toast.Show();
        //}

        private bool IsValidFile(string filePath)
        {
            if (Path.GetExtension(filePath).ToLower() == ".xls" || Path.GetExtension(filePath).ToLower() == ".xlsx")
            {
                if (new FileInfo(filePath).Length <= 0)
                {
                    return false;
                }
                return true;
            }
            return false;
        }

        public string GetWeeklyFilePath(string marketType, string fileName)
        {
            // Get the base directory of the application, whether running in development or after publishing
            string baseDirectory = Directory.GetCurrentDirectory().Split("bin").First();

            // Determine the folder based on the market type
            string folderName = marketType.ToLower().Contains("taco") ? "taco-bell" : "Wendys";

            // Construct the full path using Path.Combine
            string filePath = Path.Combine(baseDirectory, "Files", "Sales", folderName, $"{fileName}");

            return filePath;
        }


        private void button3_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Excel 97-2003 Files (*.xls)|*.xls|Excel Files (*.xlsx)|*.xlsx";
            ofd.Title = "Select an Excel File";
            ofd.Multiselect = false;
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                if (IsValidFile(ofd.FileName))
                {
                    if (ofd.OpenFile() != null)
                    {
                        EmailFileName = ofd.FileName;
                        emailFilePath.Text = EmailFileName;
                    }
                }
                else
                {
                    MessageBox.Show("choose an excel file");
                }
            }
            RegistryKey registryKey = Registry.CurrentUser.CreateSubKey("SOFTWARE\\MyApp");
            registryKey.SetValue("FileSavePath", EmailFileName);
            registryKey.Close();
        }

        private void button2_Click_1(object sender, EventArgs e)
        {

        }

        private void btnExportAsSheet_Click_1(object sender, EventArgs e)
        {

        }

        private void Form2_Load_1(object sender, EventArgs e)
        {
            this.Size = Screen.PrimaryScreen.WorkingArea.Size;

            // Optional: Set starting position (Top-Left corner of screen)
            this.Location = new Point(0, 0);

            // Set maximum allowed size to match screen
            this.MaximumSize = Screen.PrimaryScreen.WorkingArea.Size;

            // 🌤 Light background for form
            this.BackColor = ColorTranslator.FromHtml("#f8f9fa");

            // Table background
            tableLayoutPanel1.BackColor = Color.White;

            // Label styles
            lblEmailFilePath.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblEmailFilePath.ForeColor = Color.FromArgb(0, 122, 204);
            emailFilePath.ForeColor = Color.Gray;
            emailFilePath.TextAlign = ContentAlignment.MiddleLeft;

            // Button colors
            btnExportAsSheet.BackColor = Color.FromArgb(161, 196, 253);
            button2.BackColor = Color.FromArgb(161, 196, 253);
            button1.BackColor = Color.FromArgb(161, 196, 253);
            button3.BackColor = Color.FromArgb(161, 196, 253);

            btnExportAsSheet.Enabled = true;

            this.BackColor = ColorTranslator.FromHtml("#f8f9fa"); // very soft white-gray

            // 🎨 Table Layout Panel Background
            tableLayoutPanel1.BackColor = ColorTranslator.FromHtml("#ffffff"); // clean white

            // 🎯 Labels Styling
            lblEmailFilePath.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblEmailFilePath.ForeColor = Color.FromArgb(0, 122, 204);
            lblEmailFilePath.TextAlign = ContentAlignment.MiddleLeft;

            emailFilePath.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            emailFilePath.ForeColor = Color.Gray;
            emailFilePath.TextAlign = ContentAlignment.MiddleLeft;
            emailFilePath.Text = "(No File Selected)";

            // 🖌 Buttons (already rounded) - adjust text and colors if needed
            btnExportAsSheet.Text = "Export As Sheet";
            btnExportAsSheet.BackColor = Color.FromArgb(161, 196, 253);

            button2.BackColor = Color.FromArgb(161, 196, 253);
            button1.BackColor = Color.FromArgb(161, 196, 253);
            button3.BackColor = Color.FromArgb(161, 196, 253);

            btnExportAsSheet.Enabled = true; // You had this disabled initially
        }
    }
}
