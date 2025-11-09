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
    public partial class FRM_Minu : Form
    {
        SchoolSystemEntities DB = new SchoolSystemEntities();
        public FRM_Minu()
        {
            InitializeComponent();
        }
        private void UpdateDateTime()
        {
            label1.Text = DateTime.Now.ToString();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            UpdateDateTime();
        }

        private void simpleButton1_Click(object sender, EventArgs e)
        {
            Environment.Exit(0);
        }

       
        private void LoadStudentCount()
        {
           
        }

        private void FRM_Minu_Activated(object sender, EventArgs e)
        {
            LoadStudentCount();
        }

        private void FRM_Minu_Load(object sender, EventArgs e)
        {
            LoadStudentCount();

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
    }
  
}
