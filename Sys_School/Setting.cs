using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using System.Configuration;

namespace Sys_School
{
    public partial class Setting : Form
    {
        MemoryStream ma;
        private SchoolSystemEntities DB;
        public Setting()
        {
            InitializeComponent();
        }

        private void btn_add_Click(object sender, EventArgs e)
        {
            FRM_Setting frm_str = new FRM_Setting();
            frm_str.ShowDialog();
            frm_str.LoadGridControlData_combobox_Municipality();
            
        }
        private async void gunaGradientButton2_Click(object sender, EventArgs e)
        {
            try
            {
                FolderBrowserDialog folder = new FolderBrowserDialog();
                var rs = folder.ShowDialog();
                if (rs == DialogResult.OK)
                {
                    pn_progress.Visible = true;
                    var result = await Task.Run(() => Backup(folder));
                    if (result == true)
                    {
                        MessageBox.Show("تم إنشاء سخة احتياطية بنجاح");
                        pn_progress.Visible = false;

                    }
                    else
                    {
                        MessageBox.Show("لا يمكن إنشاء نسخة احتياطية الي المسار المطلوب");
                        pn_progress.Visible = false;
                    }
                }
            }
            catch
            {
                MessageBox.Show("لا يمكن إنشاء نسخة احتياطية الي المسار المطلوب");
                pn_progress.Visible = false;
            }
        }

       

        private bool Backup(FolderBrowserDialog folder)
        {
            try
            {
                DB = new SchoolSystemEntities();
                string dbnam = DB.Database.Connection.Database;
                string dbBackup = "SchoolSystembackup" + DateTime.Now.ToString("yyyyMMddHHmm");
                var fullpath = folder.SelectedPath.ToString() + dbBackup + ".bak";
                //string sqlcommand = $"BACKUP DATABASE {0} TO DISK =  WITH FORMAT = COMPLETE";
               string sqlcommand = @"BACKUP DATABASE [{0}] TO DISK = '" + fullpath + "' WITH NOFORMAT, NOINIT, NAME = N'SchoolSystem', SKIP, NOREWIND, NOUNLOAD, STATS = 10";
                int Path = DB.Database.ExecuteSqlCommand(System.Data.Entity.TransactionalBehavior.DoNotEnsureTransaction, string.Format(sqlcommand, dbnam, dbBackup));
                return true;
            }
            catch
            {
                return false;
            }
        }

        private async void btn_restore_Click(object sender, EventArgs e)
        {
            try
            {
                OpenFileDialog folder = new OpenFileDialog();
                var rs = folder.ShowDialog();
                if (rs == DialogResult.OK)
                {
                    pn_progress.Visible = true;
                    var result = await Task.Run(() => Restoref(folder));
                    if (result == true)
                    {
                        pn_progress.Visible = false;
                        MessageBox.Show("تم إستعادة نسخة احتياطية بنجاح");
                    }
                    else
                    {
                        pn_progress.Visible = false;
                        MessageBox.Show("لا يمكن إستعادة نسخة احتياطية ");
                       
                    }
                }
            }
            catch 
            {
                
                pn_progress.Visible = false;
                MessageBox.Show("لا يمكن إستعادة نسخة احتياطية");
            }
        }
        private bool Restoref(OpenFileDialog folder)
        {
            try
            {
                string dbName = "SchoolSystem"; // اسم قاعدة البيانات
                string backupFilePath = folder.FileName;

                using (var connection = new System.Data.SqlClient.SqlConnection("Data Source=.;Initial Catalog=master;Integrated Security=True"))
                {
                    connection.Open();

                    // اغلاق جميع الاتصالات بقاعدة البيانات
                    var setSingleUser = $"ALTER DATABASE [{dbName}] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;";
                    var restoreDb = $@"RESTORE DATABASE [{dbName}] FROM DISK = N'{backupFilePath}' WITH REPLACE;";
                    var setMultiUser = $"ALTER DATABASE [{dbName}] SET MULTI_USER;";

                    using (var command = new System.Data.SqlClient.SqlCommand(setSingleUser, connection))
                    {
                        command.ExecuteNonQuery();
                    }

                    using (var command = new System.Data.SqlClient.SqlCommand(restoreDb, connection))
                    {
                        command.ExecuteNonQuery();
                    }

                    using (var command = new System.Data.SqlClient.SqlCommand(setMultiUser, connection))
                    {
                        command.ExecuteNonQuery();
                    }

                    return true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ أثناء الاستعادة: " + ex.Message);
                return false;
            }
        }

        private void btn_edit_DB_Click(object sender, EventArgs e)
        {
           

            const string qu="\" ";
            var sv = txt_db.Text;
            var constring = @"metadata=res://*/Model1.csdl|res://*/Model1.ssdl|res://*/Model1.msl;provider=System.Data.SqlClient;provider connection string="+ qu + ";data source="+sv+";initial catalog=SchoolSystem;integrated security=True;MultipleActiveResultSets=True;App=EntityFramework\";";
            var config = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);
            config.ConnectionStrings.ConnectionStrings["DB_SQOEntities"].ConnectionString = constring;
            config.Save();
            ConfigurationManager.RefreshSection("connectionString");
            var strl = config.ConnectionStrings.ConnectionStrings["DB_SQOEntities"].ConnectionString;
            MessageBox.Show(strl);
            Application.Restart();
        }
    }
    
}
