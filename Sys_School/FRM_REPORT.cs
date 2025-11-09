using DevExpress.XtraReports.UI;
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
    public partial class FRM_REPORT : Form
    {
        SchoolSystemEntities DB = new SchoolSystemEntities();
        Grade tb_gt = new Grade();
        Form1 fr = new Form1();
        
        public FRM_REPORT()
        {
            InitializeComponent();
        }
        public List<GradeReportItem> GetGradesReport()
        {
            // مثال بيانات ثابتة للتجربة
            
            
        var query = from g in DB.Grades
                    join s in DB.Students on g.StudentID equals s.StudentID
                    join sub in DB.Subjects on g.SubjectID equals sub.SubjectID
                    join c in DB.Classes on g.clasID equals c.clasID
                    select new GradeReportItem
                    {
                        StudentName = s.FirstName + " " + s.FatherName + " " + s.LastName,
                        SubjectName = sub.SubjectName,
                        ClassName = c.ClassName,
                        YearlyWorkScore = (decimal)g.YearlyWorkScore,
                        FinalExamScore = (decimal)g.FinalExamScore
                    };
            return query.ToList();
            
        }
        private void simpleButton1_Click(object sender, EventArgs e)
        {
            
        }

        private void simpleButton1_Click_1(object sender, EventArgs e)
        {
            XtraReport1 re1 = new XtraReport1();
            re1.ShowPreview();
        }

        private void simpleButton2_Click(object sender, EventArgs e)
        {
            XtraReport2 ra2 = new XtraReport2();
            ra2.ShowPreview();
        }

        private void simpleButton3_Click(object sender, EventArgs e)
        {
            XtraReport3 ra3 = new XtraReport3();
            ra3.ShowPreview();
        }

        private void simpleButton4_Click(object sender, EventArgs e)
        {
            var data = GetGradesReport();  // جلب البيانات
            var report = new GradesReport(data); // إنشاء التقرير مع البيانات
            report.CreateDocument();

            DevExpress.XtraReports.UI.ReportPrintTool tool = new DevExpress.XtraReports.UI.ReportPrintTool(report);
            tool.ShowPreviewDialog();  // عرض نافذة المعاينة
        }
    }
}
