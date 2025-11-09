using DevExpress.XtraSplashScreen;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Sys_School
{
    public partial class Loding : SplashScreen
    {

        SchoolSystemEntities DB = new SchoolSystemEntities();
        User tb_user = new User();
        FRM_Login frm_lg = new FRM_Login();
        Minu mu = new Minu();

        public Loding()
        {
            InitializeComponent();
          
        }

        #region Overrides

        public override void ProcessCommand(Enum cmd, object arg)
        {
            base.ProcessCommand(cmd, arg);
        }

        #endregion

        public enum SplashScreenCommand
        {
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            tb_user = DB.Users.Where(x => x.User_state == "true").FirstOrDefault();
            if (tb_user != null)
            {
                mu.txt_tayp.Text = tb_user.UserType;
                mu.lb_user.Text = tb_user.Username;
                mu.Show();

            }
            else
            {
                frm_lg.Show();
            }

            this.Hide();
            timer1.Enabled = false;
        }

        private void Loding_Load(object sender, EventArgs e)
        {
            if (!CanConnectToDatabase())
            {
                MessageBox.Show("تعذر الاتصال بقاعدة البيانات. يرجى التحقق من إعدادات السيرفر.", "خطأ الاتصال", MessageBoxButtons.OK, MessageBoxIcon.Error);
                // فتح نافذة إعدادات السيرفر
                FRM_Setting settingForm = new FRM_Setting();
                settingForm.Show();
                this.Hide();
                return;
            }

            // إذا كان الاتصال ناجحًا، شغل المؤقت لفتح النظام
            timer1.Enabled = true;
        }
        private bool CanConnectToDatabase()
        {
            try
            {
                using (var db = new SchoolSystemEntities())
                {
                    // محاولة استعلام بسيط
                    return db.Users.Any();
                }
            }
            catch
            {
                return false;
            }
        }

    }
}