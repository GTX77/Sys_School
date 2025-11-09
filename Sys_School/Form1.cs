using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Sys_School
{
    public partial class Form1 : Form
    {
        CrystalReport1 objRpt;

        SchoolSystemEntities DB = new SchoolSystemEntities();
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            objRpt = new CrystalReport1();

            objRpt.SetDataSource(DB.Users.ToList());
            crystalReportViewer1.ReportSource = objRpt;

        }
    }
}
