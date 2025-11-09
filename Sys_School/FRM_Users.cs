using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.Entity;

namespace Sys_School
{
    public partial class FRM_Users : Form
    {
        SchoolSystemEntities DB = new SchoolSystemEntities();
        User tb_us = new User();
        int id;
        public FRM_Users()
        {
            InitializeComponent();
        }

        private void pan_cl_Paint(object sender, PaintEventArgs e)
        {

        }

        private void gridControl1_DoubleClick(object sender, EventArgs e)
        {
            id = Convert.ToInt32(gridView1.GetFocusedRowCellValue("UserID"));
            tb_us = DB.Users.Where(x => x.UserID== id).FirstOrDefault();
            txt_name.Text = tb_us.Username;
            txt_pass.Text = tb_us.Password;
            comboBox1.Text = tb_us.UserType;
        }
        public void LoadGridControlData()
        {
            DB = new SchoolSystemEntities();
            grid_users.DataSource = DB.Users.ToList();
        }

        private void gunaGradientButton5_Click(object sender, EventArgs e)
        {
            LoadGridControlData();
        }

        private void gunaGradientButton1_Click_1(object sender, EventArgs e)
        {
            if(txt_name.Text==""&& txt_pass.Text == "")
            {
                MessageBox.Show("يرجي ادخال اسم المستخدم وكلمة المرور");
            }
            else
            {
                tb_us.UserID = id;
                tb_us.Username = txt_name.Text;
                tb_us.Password = txt_pass.Text;
                tb_us.UserType = comboBox1.Text;
                tb_us.User_state = "false";
                DB.Users.Add(tb_us);
                DB.SaveChanges();
                LoadGridControlData();
                txt_pass.Text = "";
                txt_name.Text = "";
                comboBox1.Text = "";
                MessageBox.Show("تم الحفظ بنجاح");
            }
           
            
        }

        private void gunaGradientButton3_Click_1(object sender, EventArgs e)
        {
            if (txt_name.Text == "" && txt_pass.Text == "")
            {
                MessageBox.Show("لا يمكن تعديل حقل فارغ");
            }
            else
            {
                tb_us.Username = txt_name.Text;
                tb_us.Password = txt_pass.Text;
                tb_us.UserType = comboBox1.Text;
                DB.Entry(tb_us).State = EntityState.Modified;
                DB.SaveChanges();
                MessageBox.Show("تم التعديل بنجاح");
                LoadGridControlData();
                txt_pass.Text = "";
                comboBox1.Text = "";
                txt_name.Text = "";
            }
        }

        private void gunaGradientButton4_Click(object sender, EventArgs e)
        {
            try
            {
                id = Convert.ToInt32(gridView1.GetFocusedRowCellValue("UserID"));
                var rs = MessageBox.Show("هل انت متاكد من الحذف", "عملية حذف", MessageBoxButtons.YesNo);
                if (rs == DialogResult.Yes)
                {
                    tb_us = DB.Users.Where(x => x.UserID == id).FirstOrDefault();
                    DB.Entry(tb_us).State = EntityState.Deleted;
                    DB.SaveChanges();
                    MessageBox.Show("تم الحذف بنجاح");
                    LoadGridControlData();
                }
            }
            catch
            {
                MessageBox.Show("لا يوجد شي لحذفه");
            }

        }

        private void FRM_Users_Load(object sender, EventArgs e)
        {
            LoadGridControlData();

        }

        private void grid_users_Click(object sender, EventArgs e)
        {

        }

        private void FRM_Users_Activated(object sender, EventArgs e)
        {
            LoadGridControlData();
        }

        private void gunaGradientButton5_Click_1(object sender, EventArgs e)
        {
            tb_us = new User();
            LoadGridControlData();
        }
    }
}
