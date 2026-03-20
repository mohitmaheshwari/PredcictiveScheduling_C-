using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace PredictiveSchedulingPortal
{
    public partial class Form1 : Form
    {
        private System.ComponentModel.IContainer components = null;


        // Dispose method
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        [DllImport("Gdi32.dll", EntryPoint = "CreateRoundRectRgn")]
        private static extern IntPtr CreateRoundRectRgn(int nLeftRect, int nTopRect, int nRightRect,
                                                        int nBottomRect, int nWidthEllipse, int nHeightEllipse);

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.panel1 = new System.Windows.Forms.Panel();
            this.button2 = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.Heading = new System.Windows.Forms.Label();
            this.panelTop = new System.Windows.Forms.Panel();
            this.panelBottom = new System.Windows.Forms.Panel();
            this.panelLeft = new System.Windows.Forms.Panel();
            this.panelRight = new System.Windows.Forms.Panel();
            this.lblSchedule = new System.Windows.Forms.Label();
            this.ScheduleBtn = new System.Windows.Forms.Button();
            this.lblSchedulePath = new System.Windows.Forms.Label();
            this.lblPunch = new System.Windows.Forms.Label();
            this.punchBtn = new System.Windows.Forms.Button();
            this.lblPunchPath = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.ResetBtn = new System.Windows.Forms.Button();
            this.StartDatePicker = new System.Windows.Forms.DateTimePicker();
            this.EndDatePicker = new System.Windows.Forms.DateTimePicker();
            this.lblLocation = new System.Windows.Forms.Label();
            this.cmbLocation = new System.Windows.Forms.ComboBox();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(237)))), ((int)(((byte)(245)))));
            this.panel1.Controls.Add(this.button2);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.Heading);
            this.panel1.Controls.Add(this.panelTop);
            this.panel1.Controls.Add(this.panelBottom);
            this.panel1.Controls.Add(this.panelLeft);
            this.panel1.Controls.Add(this.panelRight);
            this.panel1.Controls.Add(this.lblSchedule);
            this.panel1.Controls.Add(this.ScheduleBtn);
            this.panel1.Controls.Add(this.lblSchedulePath);
            this.panel1.Controls.Add(this.lblPunch);
            this.panel1.Controls.Add(this.punchBtn);
            this.panel1.Controls.Add(this.lblPunchPath);
            this.panel1.Controls.Add(this.button1);
            this.panel1.Controls.Add(this.ResetBtn);
            this.panel1.Controls.Add(this.StartDatePicker);
            this.panel1.Controls.Add(this.EndDatePicker);
            this.panel1.Controls.Add(this.lblLocation);
            this.panel1.Controls.Add(this.cmbLocation);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(997, 498);
            this.panel1.TabIndex = 0;
            // 
            // button2 (Open Report)
            // 
            this.button2.Location = new System.Drawing.Point(614, 355);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(200, 45);
            this.button2.TabIndex = 20;
            this.button2.Text = "Open Report";
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // label4 (To Date)
            // 
            this.label4.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.label4.Location = new System.Drawing.Point(614, 90);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(200, 25);
            this.label4.TabIndex = 19;
            this.label4.Text = "To Date:";
            // 
            // label3 (From Date)
            // 
            this.label3.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.label3.Location = new System.Drawing.Point(348, 90);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(200, 25);
            this.label3.TabIndex = 18;
            this.label3.Text = "From Date:";
            // 
            // Heading
            // 
            this.Heading.Dock = System.Windows.Forms.DockStyle.Top;
            this.Heading.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.Heading.ForeColor = System.Drawing.Color.White;
            this.Heading.Location = new System.Drawing.Point(2, 2);
            this.Heading.Name = "Heading";
            this.Heading.Size = new System.Drawing.Size(993, 74);
            this.Heading.TabIndex = 4;
            this.Heading.Text = "Predictive Schedule Report Portal";
            this.Heading.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panelTop
            // 
            this.panelTop.BackColor = System.Drawing.Color.Black;
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(2, 0);
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new System.Drawing.Size(993, 2);
            this.panelTop.TabIndex = 0;
            // 
            // panelBottom
            // 
            this.panelBottom.BackColor = System.Drawing.Color.Black;
            this.panelBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelBottom.Location = new System.Drawing.Point(2, 496);
            this.panelBottom.Name = "panelBottom";
            this.panelBottom.Size = new System.Drawing.Size(993, 2);
            this.panelBottom.TabIndex = 1;
            // 
            // panelLeft
            // 
            this.panelLeft.BackColor = System.Drawing.Color.Black;
            this.panelLeft.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelLeft.Location = new System.Drawing.Point(0, 0);
            this.panelLeft.Name = "panelLeft";
            this.panelLeft.Size = new System.Drawing.Size(2, 498);
            this.panelLeft.TabIndex = 2;
            // 
            // panelRight
            // 
            this.panelRight.BackColor = System.Drawing.Color.Black;
            this.panelRight.Dock = System.Windows.Forms.DockStyle.Right;
            this.panelRight.Location = new System.Drawing.Point(995, 0);
            this.panelRight.Name = "panelRight";
            this.panelRight.Size = new System.Drawing.Size(2, 498);
            this.panelRight.TabIndex = 3;
            // 
            // lblSchedule
            // 
            this.lblSchedule.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblSchedule.Location = new System.Drawing.Point(50, 90);
            this.lblSchedule.Name = "lblSchedule";
            this.lblSchedule.Size = new System.Drawing.Size(200, 25);
            this.lblSchedule.TabIndex = 5;
            this.lblSchedule.Text = "Schedule File:";
            // 
            // ScheduleBtn
            // 
            this.ScheduleBtn.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.ScheduleBtn.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.ScheduleBtn.Location = new System.Drawing.Point(50, 120);
            this.ScheduleBtn.Name = "ScheduleBtn";
            this.ScheduleBtn.Size = new System.Drawing.Size(240, 45);
            this.ScheduleBtn.TabIndex = 6;
            this.ScheduleBtn.Text = "Choose Schedule File";
            this.ScheduleBtn.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.ScheduleBtn.Click += this.NYChooseFL_Click;
            // 
            // lblSchedulePath
            // 
            this.lblSchedulePath.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point);
            this.lblSchedulePath.ForeColor = System.Drawing.Color.DimGray;
            this.lblSchedulePath.Location = new System.Drawing.Point(50, 170);
            this.lblSchedulePath.Name = "lblSchedulePath";
            this.lblSchedulePath.Size = new System.Drawing.Size(600, 20);
            this.lblSchedulePath.TabIndex = 7;
            this.lblSchedulePath.Text = "(no file selected)";
            // 
            // lblPunch
            // 
            this.lblPunch.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblPunch.Location = new System.Drawing.Point(50, 202);
            this.lblPunch.Name = "lblPunch";
            this.lblPunch.Size = new System.Drawing.Size(200, 25);
            this.lblPunch.TabIndex = 8;
            this.lblPunch.Text = "Punch File:";
            // 
            // punchBtn
            // 
            this.punchBtn.Location = new System.Drawing.Point(50, 232);
            this.punchBtn.Name = "punchBtn";
            this.punchBtn.Size = new System.Drawing.Size(240, 45);
            this.punchBtn.TabIndex = 9;
            this.punchBtn.Text = "Choose Punch File";
            this.punchBtn.Click += this.NYChooseFL_Click;
            // 
            // lblPunchPath
            // 
            this.lblPunchPath.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point);
            this.lblPunchPath.ForeColor = System.Drawing.Color.DimGray;
            this.lblPunchPath.Location = new System.Drawing.Point(50, 280);
            this.lblPunchPath.Name = "lblPunchPath";
            this.lblPunchPath.Size = new System.Drawing.Size(600, 20);
            this.lblPunchPath.TabIndex = 10;
            this.lblPunchPath.Text = "(no file selected)";
            // 
            // button1 (Generate Report)
            // 
            this.button1.Location = new System.Drawing.Point(389, 355);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(200, 45);
            this.button1.TabIndex = 11;
            this.button1.Text = "Generate Report";
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // ResetBtn
            // 
            this.ResetBtn.Location = new System.Drawing.Point(161, 355);
            this.ResetBtn.Name = "ResetBtn";
            this.ResetBtn.Size = new System.Drawing.Size(200, 45);
            this.ResetBtn.TabIndex = 12;
            this.ResetBtn.Text = "Reset Form";
            // 
            // StartDatePicker
            // 
            this.StartDatePicker.CalendarFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.StartDatePicker.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.StartDatePicker.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.StartDatePicker.Location = new System.Drawing.Point(348, 120);
            this.StartDatePicker.Name = "StartDatePicker";
            this.StartDatePicker.Size = new System.Drawing.Size(200, 42);
            this.StartDatePicker.TabIndex = 14;
            // 
            // EndDatePicker
            // 
            this.EndDatePicker.CalendarFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.EndDatePicker.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.EndDatePicker.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.EndDatePicker.Location = new System.Drawing.Point(614, 119);
            this.EndDatePicker.Name = "EndDatePicker";
            this.EndDatePicker.Size = new System.Drawing.Size(200, 42);
            this.EndDatePicker.TabIndex = 15;
            // 
            // lblLocation
            // 
            this.lblLocation.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblLocation.Location = new System.Drawing.Point(348, 200);
            this.lblLocation.Name = "lblLocation";
            this.lblLocation.Size = new System.Drawing.Size(200, 25);
            this.lblLocation.TabIndex = 21;
            this.lblLocation.Text = "Restaurant Location:";
            // 
            // cmbLocation
            // 
            this.cmbLocation.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbLocation.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.cmbLocation.FormattingEnabled = true;
            this.cmbLocation.Location = new System.Drawing.Point(348, 250);
            this.cmbLocation.Name = "cmbLocation";
            this.cmbLocation.Size = new System.Drawing.Size(466, 30);
            this.cmbLocation.TabIndex = 22;
            this.cmbLocation.Items.AddRange(new object[] {
                "2549 - Shore Pkwy",
                "105355 - 86 Street"
            });
            // 
            // Form1
            // 
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(997, 498);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Predictive Scheduling";
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private void ApplyRuntimeStyling()
        {
            // Gradient colors for buttons
            Color btnStart = ColorTranslator.FromHtml("#3498DB"); // blue
            Color btnEnd = ColorTranslator.FromHtml("#ECF0F1");   // light gray

            Button[] buttons = { ResetBtn, ScheduleBtn, punchBtn, button1, button2 };

            foreach (Button btn in buttons)
            {
                btn.BackColor = btnStart;
                btn.ForeColor = Color.White;
                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderSize = 0;
                btn.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
                btn.Cursor = Cursors.Hand;

                // Rounded corners
                btn.Region = Region.FromHrgn(CreateRoundRectRgn(0, 0, btn.Width, btn.Height, 12, 12));

                // Hover animation
                var originalSize = btn.Size;
                var originalLocation = btn.Location;

                btn.MouseEnter += (s, e) =>
                {
                    btn.Size = new Size(originalSize.Width + 6, originalSize.Height + 4);
                    btn.Location = new Point(originalLocation.X - 3, originalLocation.Y - 2);
                    btn.BackColor = btnEnd;
                    btn.ForeColor = ColorTranslator.FromHtml("#0c0d0d");
                };

                btn.MouseLeave += (s, e) =>
                {
                    btn.Size = originalSize;
                    btn.Location = originalLocation;
                    btn.BackColor = btnStart;
                    btn.ForeColor = Color.White;
                };
            }

            // Gradient background for Heading Label
            Heading.Paint += (s, e) =>
            {
                using (var brush = new System.Drawing.Drawing2D.LinearGradientBrush(
                    Heading.ClientRectangle,
                    ColorTranslator.FromHtml("#0f2027"), // dark blue
                    ColorTranslator.FromHtml("#203a43"), // navy
                    0f))
                {
                    e.Graphics.FillRectangle(brush, Heading.ClientRectangle);
                }
                TextRenderer.DrawText(e.Graphics, Heading.Text, Heading.Font,
                    Heading.ClientRectangle, Color.White,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            };

            // Gradient background for the form
            this.Paint += (s, e) =>
            {
                using (var bgBrush = new System.Drawing.Drawing2D.LinearGradientBrush(
                    this.ClientRectangle,
                    ColorTranslator.FromHtml("#fdfbfb"),
                    ColorTranslator.FromHtml("#ebedee"),
                    90f))
                {
                    e.Graphics.FillRectangle(bgBrush, this.ClientRectangle);
                }
            };

            // DateTimePickers
            StartDatePicker.Font = new Font("Segoe UI", 10F);
            EndDatePicker.Font = new Font("Segoe UI", 10F);
            StartDatePicker.BackColor = Color.White;
            EndDatePicker.BackColor = Color.White;
            StartDatePicker.ForeColor = Color.Black;
            EndDatePicker.ForeColor = Color.Black;
            StartDatePicker.Format = DateTimePickerFormat.Short;
            EndDatePicker.Format = DateTimePickerFormat.Short;
            StartDatePicker.Padding = new Padding(5);
            EndDatePicker.Padding = new Padding(5);

            // Labels
            lblSchedule.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
            lblPunch.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
            lblSchedule.ForeColor = Color.DarkSlateGray;
            lblPunch.ForeColor = Color.DarkSlateGray;

            lblSchedulePath.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
            lblPunchPath.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
            lblSchedulePath.ForeColor = Color.DimGray;
            lblPunchPath.ForeColor = Color.DimGray;

            // Restaurant Location controls
            lblLocation.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
            lblLocation.ForeColor = Color.DarkSlateGray;

            cmbLocation.BackColor = Color.White;
            cmbLocation.ForeColor = Color.Black;
            cmbLocation.FlatStyle = FlatStyle.Standard;
            cmbLocation.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panelBottom;
        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Panel panelRight;
        private System.Windows.Forms.Panel panelLeft;
        private System.Windows.Forms.Label Heading;
        private System.Windows.Forms.Label lblSchedule;
        private System.Windows.Forms.Button ScheduleBtn;
        private System.Windows.Forms.Label lblSchedulePath;
        private System.Windows.Forms.Label lblPunch;
        private System.Windows.Forms.Button punchBtn;
        private System.Windows.Forms.Label lblPunchPath;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button ResetBtn;
        private System.Windows.Forms.DateTimePicker StartDatePicker;
        private System.Windows.Forms.DateTimePicker EndDatePicker;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Label lblLocation;
        private System.Windows.Forms.ComboBox cmbLocation;

        // Your existing event handlers must exist in the code-behind:
        // private void NYChooseFL_Click(object sender, EventArgs e) { ... }
        // private void button1_Click(object sender, EventArgs e) { ... }
        // private void button2_Click(object sender, EventArgs e) { ... }
    }
}
