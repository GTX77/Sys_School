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
    public partial class Minu : Form
    {
        SchoolSystemEntities DB = new SchoolSystemEntities();
        User tb_user = new User();
        FRM_Subjects frm_spj = new FRM_Subjects();
        FRM_Student_Subjects frm_s_s = new FRM_Student_Subjects();
        FRM_Minu frm_mm = new FRM_Minu();
        FRM_Users frm_user = new FRM_Users();
        FRM_REPORT frm_rep = new FRM_REPORT();
        FRM_Students frm_stu = new FRM_Students();
        FRM_Grades frn_gg = new FRM_Grades();
        FRM_Setting frm_str = new FRM_Setting();
        Setting frm_ssting = new Setting();
       
        public Minu()
        {
            InitializeComponent();
        }

        private void simpleButton1_Click(object sender, EventArgs e)
        {
            Environment.Exit(0);
            
           
        }

        private void simpleButton4_Click(object sender, EventArgs e)
        {
            LoadStudentCount();
            pn_cl.Controls.Clear();
            pn_cl.Controls.Add(frm_mm.pan_cl);
            txt_cl.Text = "الرئيسية";
            frm_mm.txt_ayp.Text = txt_tayp.Text;
            frm_mm.lab_user.Text = lb_user.Text;

        }

      

        private void simpleButton7_Click(object sender, EventArgs e)
        {
            pn_cl.Controls.Clear();
            pn_cl.Controls.Add(frm_s_s.pan_cl);
            txt_cl.Text = "إضافة المواد للطلاب";
            frm_s_s.LoadGridControlData_combobox_Municipality();
        }

        private void btn_mini_Click(object sender, EventArgs e)
        {
            WindowState = FormWindowState.Minimized;
        }

        private void btn_max_Click(object sender, EventArgs e)
        {
            if (WindowState == FormWindowState.Normal)
            {
                WindowState = FormWindowState.Maximized;
            }
            else
            {
                WindowState = FormWindowState.Normal;
            }
        }


        private void Minu_Load(object sender, EventArgs e)
        {
            LoadStudentCount();

            pn_cl.Controls.Add(frm_mm.pan_cl);
            txt_cl.Text = "الرئيسية";
        }

        private void simpleButton10_Click(object sender, EventArgs e)
        {
            pn_cl.Controls.Clear();
            pn_cl.Controls.Add(frm_user.pan_cl);
            txt_cl.Text = "المستخدمين";
            frm_user.LoadGridControlData();
        }

        private void simpleButton9_Click(object sender, EventArgs e)
        {
            pn_cl.Controls.Clear();
            pn_cl.Controls.Add(frm_rep.pan_cl);
            txt_cl.Text = "التقارير";
        }

        private void simpleButton6_Click(object sender, EventArgs e)
        {

            pn_cl.Controls.Clear();
            pn_cl.Controls.Add(frm_stu.pan_cl);
            txt_cl.Text = "بيانات الطلاب";
            frm_stu.LoadGridControlData_combobox();
        }

        private void simpleButton8_Click(object sender, EventArgs e)
        {
            pn_cl.Controls.Clear();
            pn_cl.Controls.Add(frn_gg.pan_cl);
            txt_cl.Text = "درجات الطلاب";
            frn_gg.LoadGridControlData_combobox_Municipality();
        }

        private void btn_subj_Click(object sender, EventArgs e)
        {
           
                pn_cl.Controls.Clear();
                pn_cl.Controls.Add(frm_spj.pan_cl);

                txt_cl.Text = "المواد";
           
        }

        private void UpdateDateTime()
        {
            label2.Text = DateTime.Now.ToString();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            UpdateDateTime();
        }

        private void pan_cl_Paint(object sender, PaintEventArgs e)
        {

        }

        public void LoadGridControlData_users()
        {
            DB = new SchoolSystemEntities();
        }

        private void btn_log_Click(object sender, EventArgs e)
        {
            
            FRM_Login frm_lg = new FRM_Login();
            tb_user = DB.Users.Where(x => x.User_state == "true").FirstOrDefault();


           tb_user.User_state = "false";
           DB.Entry(tb_user).State = System.Data.Entity.EntityState.Modified;
                DB.SaveChanges();
                this.Enabled = false;
                frm_lg.Show();
                this.Hide();
                
        }

        private void simpleButton11_Click(object sender, EventArgs e)
        {
            pn_cl.Controls.Clear();
            pn_cl.Controls.Add(frm_ssting.pan_cl);

            txt_cl.Text = "الاعدادات";
            frm_str.LoadGridControlData_combobox_Municipality();
        }

        private void Minu_Activated(object sender, EventArgs e)
        {
            if(txt_tayp.Text=="مدخل بيانات")
            {
                simpleButton7.Enabled = false;
                simpleButton8.Enabled = false;
                simpleButton9.Enabled = false;
                simpleButton10.Enabled = false;
                simpleButton11.Enabled = false;
            }
            else if (txt_tayp.Text == "مشرف")
            {
                simpleButton9.Enabled = false;
                simpleButton11.Enabled = false;
            }
        }
        public void ApplyPermissions()
        {
            if (txt_tayp.Text == "مدخل بيانات")
            {
                simpleButton7.Enabled = false;
                simpleButton8.Enabled = false;
                simpleButton9.Enabled = false;
                simpleButton10.Enabled = false;
                simpleButton11.Enabled = false;
            }
            else if (txt_tayp.Text == "مشرف")
            {
                simpleButton9.Enabled = false;
                simpleButton11.Enabled = false;
            }
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
        private void LoadStudentCount()
        {
            using (var db = new SchoolSystemEntities()) // اسم الـ DbContext
            {
                int count = db.Students.Count(); // اسم الجدول (Entity) يجب أن يكون مطابقًا
                lbl_student_count.Text = count.ToString();
                frm_mm.label3.Text = count.ToString();
            }
        }
    }
    
}
