using System;
using System.Diagnostics;
using System.Windows.Forms;

namespace PropertyManagement.UserControlsForms
{
    public partial class ucAbout : UserControl
    {
        public ucAbout()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Process.Start("https://github.com/RedHDDD");
        }
    }
}
