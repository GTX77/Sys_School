using DevExpress.XtraReports.UI;
using Sys_School;
using System.Collections.Generic;
using System.Drawing;

public class GradesReport : XtraReport
{
    private TopMarginBand topMarginBand1;
    private DetailBand detailBand1;
    private BottomMarginBand bottomMarginBand1;

    public GradesReport(List<GradeReportItem> data)
    {
        this.DataSource = data;
        this.Margins = new System.Drawing.Printing.Margins(50, 50, 50, 50);
        CreateReport();
    }

    void CreateReport()
    {
        var pageHeader = new PageHeaderBand() { HeightF = 30 };
        var detail = new DetailBand() { HeightF = 25 };

        // ➊ GroupHeader لفصل كل طالب في صفحة
        var groupHeader = new GroupHeaderBand()
        {
            HeightF = 0,
            GroupFields = { new GroupField("StudentName") },
            PageBreak = PageBreak.AfterBand
        };

        Bands.Add(pageHeader);
        Bands.Add(groupHeader);  // ← مهم إضافته قبل detail
        Bands.Add(detail);

        float posX = 0;
        float width = 120;
        float height = 25;

        XRLabel CreateLabel(string text, float x, float w, bool bold = false)
        {
            return new XRLabel()
            {
                Text = text,
                BoundsF = new RectangleF(x, 0, w, height),
                Borders = DevExpress.XtraPrinting.BorderSide.All,
                TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter,
                Font = new Font("Tahoma", 9, bold ? FontStyle.Bold : FontStyle.Regular)
            };
        }

        // رؤوس الأعمدة
        pageHeader.Controls.Add(CreateLabel("الطالب", posX, width, true));
        posX += width;
        pageHeader.Controls.Add(CreateLabel("المادة", posX, width, true));
        posX += width;
        pageHeader.Controls.Add(CreateLabel("الفصل", posX, width, true));
        posX += width;
        pageHeader.Controls.Add(CreateLabel("درجات الأعمال السنوية", posX, width, true));
        posX += width;
        pageHeader.Controls.Add(CreateLabel("درجات الامتحان النهائي", posX, width, true));
        posX += width;
        pageHeader.Controls.Add(CreateLabel("المجموع", posX, width, true));

        // تفاصيل البيانات - ربط الحقول
        posX = 0;
        XRLabel CreateDataLabel(string binding, float x)
        {
            var lbl = CreateLabel("", x, width);
            lbl.DataBindings.Add("Text", null, binding);
            return lbl;
        }

        detail.Controls.Add(CreateDataLabel("StudentName", posX));
        posX += width;
        detail.Controls.Add(CreateDataLabel("SubjectName", posX));
        posX += width;
        detail.Controls.Add(CreateDataLabel("ClassName", posX));
        posX += width;
        detail.Controls.Add(CreateDataLabel("YearlyWorkScore", posX));
        posX += width;
        detail.Controls.Add(CreateDataLabel("FinalExamScore", posX));
        posX += width;
        detail.Controls.Add(CreateDataLabel("TotalScore", posX));
    }
}

