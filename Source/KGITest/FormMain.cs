using Q1_WarrantSystem;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KGITest
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();

            btnQ1.Click += BtnQ1_Click;
        }

        private void BtnQ1_Click(object sender, EventArgs e)
        {
            FormWarrantTrialLog form = new FormWarrantTrialLog() { WindowState = FormWindowState.Maximized };
            form.Show();
        }
    }
}