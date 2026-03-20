using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class loaderForm : Form
    {
        public loaderForm()
        {
            InitializeComponent();
        }
        public delegate Task LoaderTask();
        internal async Task StartLoaderAsync(LoaderTask task)
        {
            progressBar.Visible = true;
            this.Enabled = false; // Make this form unclickable

            // Simulate a long-running process
            await Task.Run(() => task());
            progressBar.Visible = false;
            this.Enabled = true; // Make this form clickable again
            this.Close();
        }
     

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}

