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
    
    public partial class FRM_Login : Form
    {
        Minu mu = new Minu();
        FRM_Minu fm = new FRM_Minu();
        SchoolSystemEntities DB = new SchoolSystemEntities();
        User tb_us = new User();
       public int id;
        public FRM_Login()
        {
            InitializeComponent();
        }
        private void UpdateDateTime()
        {
            label3.Text = DateTime.Now.ToString();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            UpdateDateTime();
        }

        private void btn_out_Click(object sender, EventArgs e)
        {
            Environment.Exit(0);
        }

        private void btn_login_Click(object sender, EventArgs e)
        {
            if (comboBox1.Text == "")
            {
                MessageBox.Show("اسم المستخدم مطلوب");

            }
            else
            {
                tb_us = DB.Users.Where(x => x.Username == comboBox1.Text && x.Password == txt_pass.Text).FirstOrDefault();
                if (tb_us != null)
                {
                    
                   
                   
                    mu.lb_user.Text = comboBox1.Text;
                    mu.txt_tayp.Text = tb_us.UserType;
                    mu.ApplyPermissions();
                    mu.Show();
                    tb_us.User_state = "true";
                    DB.Entry(tb_us).State = System.Data.Entity.EntityState.Modified;
                    DB.SaveChanges();
                    mu.Enabled = true;
                    this.Hide();
                    mu.btn_subj.Enabled = true;

                }
                else
                {
                    MessageBox.Show("يرجي التأكد من اسم المستخدم وكلمة المرور");
                }
            }
           
            
            
        }

        private void pan_cl_Paint(object sender, PaintEventArgs e)
        {

        }

        private void FRM_Login_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'schoolSystemDataSet13.User' table. You can move, or remove it, as needed.
            this.userTableAdapter.Fill(this.schoolSystemDataSet13.User);
            this.AcceptButton = btn_login;
            mu.Enabled = false;
          
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
           
        }

        private void gunaWinSwitch1_CheckedChanged(object sender, EventArgs e)
        {
           
        }
    }
}
