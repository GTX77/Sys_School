using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sys_School
{
    public class GradeReportItem
    {
        public string StudentName { get; set; }
        public string SubjectName { get; set; }
        public string ClassName { get; set; }
        public decimal YearlyWorkScore { get; set; }
        public decimal FinalExamScore { get; set; }
        public decimal TotalScore => YearlyWorkScore + FinalExamScore;
    }

}
