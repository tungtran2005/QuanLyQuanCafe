using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using QuanLyCafe.Common;

namespace QuanLyCafe.View
{
    public partial class frmMain : Form
    {
        private readonly IServiceProvider _provider;
        public frmMain(IServiceProvider provider)
        {
            InitializeComponent();
            _provider = provider;
        }
        private void frmMain_Load(object sender, EventArgs e)
        {
            if (CurrentSession.IsAdmin)
            {
                adminToolStripMenuItem.Enabled = true;
            }
            else
            {
                adminToolStripMenuItem.Enabled = false;
            }
        }
        private void adminToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            var adminForm = _provider.GetRequiredService<frmAdmin>();
            adminForm.FormClosed += (s, args) => this.Close();
            adminForm.Show();
        }
    }
}
