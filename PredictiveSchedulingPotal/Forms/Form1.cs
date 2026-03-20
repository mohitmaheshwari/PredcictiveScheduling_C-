using EmployeeTimeManagementSystem;
using OfficeOpenXml;
using PdfiumViewer;
using PredictiveSchedulingPortal.Classes;
using PredictiveSchedulingPortal.Helpers;
using Serilog;
using System.Data;
using System.Diagnostics;
using System.Drawing.Imaging;
using System.Windows.Forms;
using WinFormsApp1;


namespace PredictiveSchedulingPortal
{

    public partial class Form1 : Form
    {


        public static Dictionary<string, string> emails = new Dictionary<string, string>();
        public static Dictionary<string, string> psdfScreenshots = new Dictionary<string, string>();
        public string SceduleFilePath { get; set; }
        public string PunchFilePath { get; set; }
        public string PresentFilePath { get; set; }
        public string FromDate { get; set; }
        public string RestaurantLocation { get; set; }
        public string ToDate { get; set; }
        public string filePath = Directory.GetCurrentDirectory();

        public Form1()
        {
            InitializeComponent();
            ApplyRuntimeStyling();
            lblLocation.BringToFront();
            cmbLocation.BringToFront();
        }
        private async Task StartProcess()
        {
            Log.Information("Starting process...");
            DateTime startDate = StartDatePicker.Value;
            DateTime endDate = EndDatePicker.Value;
            ToDate = endDate.ToString("yyyy-MM-dd");
            FromDate = startDate.ToString("yyyy-MM-dd");
            RestaurantLocation = cmbLocation.Text;
            loaderForm loader;
            loader = new loaderForm
            {
                Owner = this
            };

            Invoke(delegate
            {

            });
            Log.Information("Loading started ......");
            loader.Show();

            try
            {
                await loader.StartLoaderAsync(LongRunningProcess).ConfigureAwait(continueOnCapturedContext: false);
            }
            catch (Exception ex)
            {
                Invoke(delegate
                {
                    MessageBox.Show("An error occurred during the process. Please try again later.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                });
            }
            finally
            {
                Invoke(delegate
                {
                    base.Enabled = true;

                });

                loader.Close();
            }
            Invoke(delegate
            {
                ShowBanner($"✅ Report Generated");

            });


        }

        private void ShowBanner(string message, bool isError = false)
        {
            Label banner = new Label();
            banner.Text = message;
            banner.BackColor = isError ? Color.FromArgb(220, 53, 69) : Color.FromArgb(40, 167, 69); // red if error, green if success
            banner.ForeColor = Color.White;
            banner.AutoSize = false;
            banner.TextAlign = ContentAlignment.MiddleCenter;
            banner.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            banner.Size = new Size(this.Width, 40);
            banner.Dock = DockStyle.Top;
            banner.Name = "ResultBanner";

            // remove old banner if already exists
            var oldBanner = this.Controls.Find("ResultBanner", true).FirstOrDefault();
            if (oldBanner != null) this.Controls.Remove(oldBanner);

            this.Controls.Add(banner);
            banner.BringToFront();
        }



        private void OpenProcess(string filePath)
        {
            ProcessStartInfo startInfo = new ProcessStartInfo
            {
                FileName = filePath,
                UseShellExecute = true, // Make sure the file is opened using its associated application
                Verb = "open"  // Use "open" verb to open with default app
            };

            // Start the process (open the file)
            Process.Start(startInfo);
        }

        private async Task LongRunningProcess()
        {
            try
            {
                var mangerInstance = new TimeManagement();
                await mangerInstance.FindEmployeesDebtTime(SceduleFilePath, PunchFilePath, FromDate, ToDate, RestaurantLocation);
            }
            catch (Exception ex)
            {

            }
        }
        static string ConvertImageToBase64(string imagePath)
        {
            byte[] imageBytes = File.ReadAllBytes(imagePath);
            return Convert.ToBase64String(imageBytes);
        }
        //private EmailObject CreateEmail(string marketName, string pdfScreenshotPath, string excelScreenshotPath)
        //{
        //    return new EmailObject
        //    {
        //        MarketName = marketName,
        //        PdfScreenshotPath = pdfScreenshotPath,
        //        ExcelScreenshotPath = excelScreenshotPath,
        //        Attachments = new List<string> { pdfScreenshotPath, excelScreenshotPath }
        //    };
        //}


        private void panel5_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        //private void ChooseFileButton_Click(object sender, EventArgs e)
        //{
        //    Stream stream;
        //    OpenFileDialog ofd = new OpenFileDialog();
        //    Button button = sender as Button;
        //    if (button.Text.Contains("Excel"))
        //    {
        //        ofd.Filter = "Excel Files (*.xls, *.xlsx)|*.xls;*.xlsx";
        //        ofd.Title = "Select an Excel File";
        //    }
        //    else if (button.Text.Contains("Pdf"))
        //    {
        //        ofd.Filter = "Excel Files (*.xls, *.xlsx)|*.xls;*.xlsx";
        //        ofd.Title = "Select an Excel File";
        //    }
        //    ofd.Multiselect = false;

        //    if (ofd.ShowDialog() == DialogResult.OK)
        //    {
        //        string fileName = ofd.FileName;
        //        string btnId = button.Name;
        //    }
        //}







        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private bool isUserAction = true; // Flag to track if the action is user-initiated

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void Heading_Click(object sender, EventArgs e)
        {

        }

        private void NYChooseFL_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                Button btn = sender as Button;
                if (btn.Text.Contains("Choose Schedule File"))
                {
                    lblSchedulePath.Text = ofd.FileName;
                    SceduleFilePath = ofd.FileName;
                }
                else if (btn.Text.Contains("Choose Punch File"))
                {
                    lblPunchPath.Text = ofd.FileName;
                    PunchFilePath = ofd.FileName;
                }
                //else
                //{
                //    label2.Text = ofd.FileName;
                //    PresentFilePath = ofd.FileName;
                //}
            }
        }

        private void ResetBtn_Click_1(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Warning: Clicking the reset button will clear all form data.  \r\nAre you sure you want to proceed?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result == DialogResult.Yes)
            {
                lblSchedulePath.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
                lblSchedulePath.ForeColor = Color.DimGray;
                lblSchedulePath.Name = "lblSchedulePath";
                lblSchedulePath.TabIndex = 7;
                lblSchedulePath.Text = "(no file selected)";
                SceduleFilePath = string.Empty;

                lblPunchPath.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
                lblPunchPath.ForeColor = Color.DimGray;
                lblPunchPath.Name = "lblPunchPath";
                lblPunchPath.TabIndex = 10;
                lblPunchPath.Text = "(no file selected)";
                PunchFilePath = string.Empty;

                lblSchedulePath.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
                lblSchedulePath.ForeColor = Color.DimGray;
                lblSchedulePath.Name = "lblSchedulePath";
                lblSchedulePath.TabIndex = 7;
                lblSchedulePath.Text = "(no file selected)";
                SceduleFilePath = string.Empty;

                //label2.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
                //label2.ForeColor = Color.DimGray;
                //label2.Name = "lblPunchPath";
                //label2.TabIndex = 10;
                //label2.Text = "(no file selected)";
                //PresentFilePath= string.Empty;
            }

        }

        private async void button1_Click(object sender, EventArgs e)
        {
            // remove old banner if exists
            var oldBanner = this.Controls.Find("ResultBanner", true).FirstOrDefault();
            if (oldBanner != null) this.Controls.Remove(oldBanner);

            if (string.IsNullOrEmpty(SceduleFilePath) || string.IsNullOrEmpty(PunchFilePath))
            {
                ShowBanner("⚠️ Please upload all required files.", isError: true);
                return;
            }

            await StartProcess();
        }

        private void EndDatePicker_ValueChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            OpenProcess(Path.Combine(filePath, "predictive scheduling premiums.xlsx"));
        }

    }
}