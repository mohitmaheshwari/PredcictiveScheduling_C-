using System.Drawing.Drawing2D;

namespace WinFormsApp1
{
    partial class Form2
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void HeadingPanel_Paint(object sender, PaintEventArgs e)
        {
            if (sender is Panel headingPanel)
            {
                using (var brush = new LinearGradientBrush(
                    headingPanel.ClientRectangle,
                    ColorTranslator.FromHtml("#89f7fe"),
                    ColorTranslator.FromHtml("#66a6ff"),
                    LinearGradientMode.Horizontal))
                {
                    e.Graphics.FillRectangle(brush, headingPanel.ClientRectangle);
                }
            }
        }


        private void InitializeComponent()
        {
            headingPanel = new Panel();
            headingLabel = new Label();
            tableLayoutPanel1 = new TableLayoutPanel();
            btnExportAsSheet = new RoundedButton();
            button2 = new RoundedButton();
            button1 = new RoundedButton();
            lblEmailFilePath = new Label();
            emailFilePath = new Label();
            button3 = new RoundedButton();
            headingPanel.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // headingPanel
            // 
            headingPanel.Controls.Add(headingLabel);
            headingPanel.Dock = DockStyle.Top;
            headingPanel.Location = new Point(0, 90);
            headingPanel.Margin = new Padding(3, 2, 3, 2);
            headingPanel.Name = "headingPanel";
            headingPanel.Size = new Size(959, 52);
            headingPanel.TabIndex = 0;
            headingPanel.Paint += HeadingPanel_Paint;
            // 
            // headingLabel
            // 
            headingLabel.Dock = DockStyle.Fill;
            headingLabel.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            headingLabel.ForeColor = Color.White;
            headingLabel.Location = new Point(0, 0);
            headingLabel.Name = "headingLabel";
            headingLabel.Size = new Size(959, 52);
            headingLabel.TabIndex = 0;
            headingLabel.Text = "Result View Dashboard";
            headingLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.BackColor = Color.FromArgb(240, 240, 240);
            tableLayoutPanel1.ColumnCount = 3;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            tableLayoutPanel1.Controls.Add(btnExportAsSheet, 0, 0);
            tableLayoutPanel1.Controls.Add(button2, 1, 0);
            tableLayoutPanel1.Controls.Add(button1, 2, 0);
            tableLayoutPanel1.Controls.Add(lblEmailFilePath, 0, 1);
            tableLayoutPanel1.Controls.Add(emailFilePath, 1, 1);
            tableLayoutPanel1.Controls.Add(button3, 2, 1);
            tableLayoutPanel1.Dock = DockStyle.Top;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Margin = new Padding(3, 2, 3, 2);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 2;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 45F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 45F));
            tableLayoutPanel1.Size = new Size(959, 90);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // btnExportAsSheet
            // 
            btnExportAsSheet.BackColor = Color.FromArgb(0, 122, 204);
            btnExportAsSheet.Dock = DockStyle.Fill;
            btnExportAsSheet.Enabled = false;
            btnExportAsSheet.FlatStyle = FlatStyle.Flat;
            btnExportAsSheet.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnExportAsSheet.ForeColor = Color.White;
            btnExportAsSheet.Location = new Point(3, 2);
            btnExportAsSheet.Margin = new Padding(3, 2, 3, 2);
            btnExportAsSheet.Name = "btnExportAsSheet";
            btnExportAsSheet.Size = new Size(313, 41);
            btnExportAsSheet.TabIndex = 0;
            btnExportAsSheet.UseVisualStyleBackColor = false;
            // 
            // button2
            // 
            button2.BackColor = Color.FromArgb(0, 122, 204);
            button2.Dock = DockStyle.Fill;
            button2.FlatStyle = FlatStyle.Flat;
            button2.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            button2.ForeColor = Color.White;
            button2.Location = new Point(322, 2);
            button2.Margin = new Padding(3, 2, 3, 2);
            button2.Name = "button2";
            button2.Size = new Size(313, 41);
            button2.TabIndex = 1;
            button2.Text = "Send Email For All";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(0, 122, 204);
            button1.Dock = DockStyle.Fill;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            button1.ForeColor = Color.White;
            button1.Location = new Point(641, 2);
            button1.Margin = new Padding(3, 2, 3, 2);
            button1.Name = "button1";
            button1.Size = new Size(315, 41);
            button1.TabIndex = 2;
            button1.Text = "Close";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // lblEmailFilePath
            // 
            lblEmailFilePath.AutoSize = true;
            lblEmailFilePath.Dock = DockStyle.Fill;
            lblEmailFilePath.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblEmailFilePath.ForeColor = Color.FromArgb(0, 122, 204);
            lblEmailFilePath.Location = new Point(3, 45);
            lblEmailFilePath.Name = "lblEmailFilePath";
            lblEmailFilePath.Padding = new Padding(4);
            lblEmailFilePath.Size = new Size(313, 45);
            lblEmailFilePath.TabIndex = 3;
            lblEmailFilePath.Text = "Email File Path:";
            lblEmailFilePath.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // emailFilePath
            // 
            emailFilePath.Dock = DockStyle.Fill;
            emailFilePath.ForeColor = Color.Gray;
            emailFilePath.Location = new Point(322, 45);
            emailFilePath.Name = "emailFilePath";
            emailFilePath.Padding = new Padding(4);
            emailFilePath.Size = new Size(313, 45);
            emailFilePath.TabIndex = 4;
            emailFilePath.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // button3
            // 
            button3.BackColor = Color.FromArgb(0, 122, 204);
            button3.Dock = DockStyle.Fill;
            button3.FlatStyle = FlatStyle.Flat;
            button3.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            button3.ForeColor = Color.White;
            button3.Location = new Point(641, 47);
            button3.Margin = new Padding(3, 2, 3, 2);
            button3.Name = "button3";
            button3.Size = new Size(315, 41);
            button3.TabIndex = 5;
            button3.Text = "Change";
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(959, 493);
            Controls.Add(headingPanel);
            Controls.Add(tableLayoutPanel1);
            Name = "Form2";
            Text = "Result View";
            WindowState = FormWindowState.Maximized;
            Load += Form2_Load_1;
            headingPanel.ResumeLayout(false);
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            ResumeLayout(false);
        }

        private TableLayoutPanel tableLayoutPanel1;
        private RoundedButton btnExportAsSheet;
        private RoundedButton button2;
        private RoundedButton button1;
        private Label emailFilePath;
        private Label lblEmailFilePath;
        private RoundedButton button3;
        private Panel headingPanel;
        private Label headingLabel;
        //private Microsoft.Web.WebView2.WinForms.WebView2 tableView;
    }
    public class RoundedButton : Button
    {
        public RoundedButton()
        {
            this.FlatStyle = FlatStyle.Flat;
            this.FlatAppearance.BorderSize = 0;
            this.BackColor = Color.FromArgb(161, 196, 253); // Soft Light Blue
            this.ForeColor = Color.White;
            this.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.Cursor = Cursors.Hand;
        }

        protected override void OnPaint(PaintEventArgs pevent)
        {
            GraphicsPath path = new GraphicsPath();
            int radius = 20;
            path.AddArc(0, 0, radius, radius, 180, 90);
            path.AddArc(this.Width - radius, 0, radius, radius, 270, 90);
            path.AddArc(this.Width - radius, this.Height - radius, radius, radius, 0, 90);
            path.AddArc(0, this.Height - radius, radius, radius, 90, 90);
            path.CloseAllFigures();

            this.Region = new Region(path);

            using (SolidBrush brush = new SolidBrush(this.BackColor))
            {
                pevent.Graphics.FillPath(brush, path);
            }

            TextRenderer.DrawText(pevent.Graphics, this.Text, this.Font, this.ClientRectangle,
                this.ForeColor, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);

            base.OnPaint(pevent);
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            this.BackColor = Color.FromArgb(121, 169, 233); // Hover effect softer
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            this.BackColor = Color.FromArgb(161, 196, 253); // Restore back
        }
    }

    //public class RoundedButton : Button
    //{
    //    public RoundedButton()
    //    {
    //        this.FlatStyle = FlatStyle.Flat;
    //        this.FlatAppearance.BorderSize = 0;
    //        this.BackColor = Color.FromArgb(0, 122, 204); // Default button color
    //        this.ForeColor = Color.White; // Default text color
    //        this.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
    //    }

    //    protected override void OnPaint(PaintEventArgs pevent)
    //    {
    //        GraphicsPath path = new GraphicsPath();
    //        int radius = 20; // Adjust the radius for roundness
    //        path.AddArc(0, 0, radius, radius, 180, 90);
    //        path.AddArc(this.Width - radius, 0, radius, radius, 270, 90);
    //        path.AddArc(this.Width - radius, this.Height - radius, radius, radius, 0, 90);
    //        path.AddArc(0, this.Height - radius, radius, radius, 90, 90);
    //        path.CloseAllFigures();

    //        this.Region = new Region(path);

    //        using (SolidBrush brush = new SolidBrush(this.BackColor))
    //        {
    //            pevent.Graphics.FillPath(brush, path);
    //        }

    //        TextRenderer.DrawText(pevent.Graphics, this.Text, this.Font, this.ClientRectangle, this.ForeColor, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);

    //        base.OnPaint(pevent);
    //    }
    //}
}
