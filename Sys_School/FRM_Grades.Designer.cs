
namespace Sys_School
{
    partial class FRM_Grades
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.pan_cl = new System.Windows.Forms.Panel();
            this.panel3 = new System.Windows.Forms.Panel();
            this.gridControl2 = new DevExpress.XtraGrid.GridControl();
            this.gridView2 = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colGradeID = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colStudent = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colStudent1 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colStudent2 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colSubject = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colClass = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colYearlyWorkScore = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colFinalExamScore = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridControl1 = new DevExpress.XtraGrid.GridControl();
            this.studentBindingSource1 = new System.Windows.Forms.BindingSource(this.components);
            this.schoolSystemDataSet11 = new Sys_School.SchoolSystemDataSet11();
            this.gridView1 = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colStudentID = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colFirstName = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colFatherName = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colSurname = new DevExpress.XtraGrid.Columns.GridColumn();
            this.panel2 = new System.Windows.Forms.Panel();
            this.label8 = new System.Windows.Forms.Label();
            this.txtlkab = new System.Windows.Forms.Label();
            this.txt_nadad = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.txt_final = new Guna.UI.WinForms.GunaLineTextBox();
            this.txt_al = new Guna.UI.WinForms.GunaLineTextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.com_txtna = new Guna.UI.WinForms.GunaComboBox();
            this.studentBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.schoolSystemDataSet12 = new Sys_School.SchoolSystemDataSet12();
            this.com_clas = new Guna.UI.WinForms.GunaComboBox();
            this.classBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.schoolSystemDataSet14 = new Sys_School.SchoolSystemDataSet14();
            this.com_sapj = new Guna.UI.WinForms.GunaComboBox();
            this.subjectBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.schoolSystemDataSet9 = new Sys_School.SchoolSystemDataSet9();
            this.txt_cl = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.txt_share = new Guna.UI.WinForms.GunaLineTextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.btn_update = new Guna.UI.WinForms.GunaGradientButton();
            this.btn_delelt = new Guna.UI.WinForms.GunaGradientButton();
            this.btn_edit = new Guna.UI.WinForms.GunaGradientButton();
            this.btn_add = new Guna.UI.WinForms.GunaGradientButton();
            this.classTableAdapter = new Sys_School.SchoolSystemDataSet14TableAdapters.ClassTableAdapter();
            this.subjectTableAdapter = new Sys_School.SchoolSystemDataSet9TableAdapters.SubjectTableAdapter();
            this.studentTableAdapter = new Sys_School.SchoolSystemDataSet12TableAdapters.StudentTableAdapter();
            this.studentTableAdapter1 = new Sys_School.SchoolSystemDataSet11TableAdapters.StudentTableAdapter();
            this.pan_cl.SuspendLayout();
            this.panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridControl2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridControl1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.studentBindingSource1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.schoolSystemDataSet11)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).BeginInit();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.studentBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.schoolSystemDataSet12)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.classBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.schoolSystemDataSet14)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.subjectBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.schoolSystemDataSet9)).BeginInit();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // pan_cl
            // 
            this.pan_cl.Controls.Add(this.panel3);
            this.pan_cl.Controls.Add(this.panel2);
            this.pan_cl.Controls.Add(this.panel1);
            this.pan_cl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pan_cl.Location = new System.Drawing.Point(0, 0);
            this.pan_cl.Name = "pan_cl";
            this.pan_cl.Size = new System.Drawing.Size(925, 490);
            this.pan_cl.TabIndex = 1;
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.gridControl2);
            this.panel3.Controls.Add(this.gridControl1);
            this.panel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel3.Location = new System.Drawing.Point(0, 90);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(925, 338);
            this.panel3.TabIndex = 3;
            // 
            // gridControl2
            // 
            this.gridControl2.DataSource = typeof(Sys_School.Grade);
            this.gridControl2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridControl2.Location = new System.Drawing.Point(0, 0);
            this.gridControl2.MainView = this.gridView2;
            this.gridControl2.Name = "gridControl2";
            this.gridControl2.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.gridControl2.Size = new System.Drawing.Size(553, 338);
            this.gridControl2.TabIndex = 0;
            this.gridControl2.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gridView2});
            this.gridControl2.DoubleClick += new System.EventHandler(this.gridControl2_DoubleClick);
            // 
            // gridView2
            // 
            this.gridView2.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colGradeID,
            this.colStudent,
            this.colStudent1,
            this.colStudent2,
            this.colSubject,
            this.colClass,
            this.colYearlyWorkScore,
            this.colFinalExamScore});
            this.gridView2.GridControl = this.gridControl2;
            this.gridView2.GroupCount = 1;
            this.gridView2.Name = "gridView2";
            this.gridView2.SortInfo.AddRange(new DevExpress.XtraGrid.Columns.GridColumnSortInfo[] {
            new DevExpress.XtraGrid.Columns.GridColumnSortInfo(this.colClass, DevExpress.Data.ColumnSortOrder.Ascending)});
            // 
            // colGradeID
            // 
            this.colGradeID.AppearanceCell.Font = new System.Drawing.Font("LBC", 9F);
            this.colGradeID.AppearanceCell.Options.UseFont = true;
            this.colGradeID.AppearanceHeader.Font = new System.Drawing.Font("LBC", 9F);
            this.colGradeID.AppearanceHeader.Options.UseFont = true;
            this.colGradeID.Caption = "رقم الدرجة";
            this.colGradeID.FieldName = "GradeID";
            this.colGradeID.Name = "colGradeID";
            this.colGradeID.OptionsColumn.AllowEdit = false;
            this.colGradeID.OptionsColumn.AllowFocus = false;
            this.colGradeID.OptionsFilter.AllowAutoFilter = false;
            this.colGradeID.OptionsFilter.AllowFilter = false;
            this.colGradeID.Visible = true;
            this.colGradeID.VisibleIndex = 0;
            // 
            // colStudent
            // 
            this.colStudent.AppearanceCell.Font = new System.Drawing.Font("LBC", 9F);
            this.colStudent.AppearanceCell.Options.UseFont = true;
            this.colStudent.AppearanceHeader.Font = new System.Drawing.Font("LBC", 9F);
            this.colStudent.AppearanceHeader.Options.UseFont = true;
            this.colStudent.Caption = "اسم الطالب";
            this.colStudent.FieldName = "Student.FirstName";
            this.colStudent.Name = "colStudent";
            this.colStudent.OptionsColumn.AllowEdit = false;
            this.colStudent.OptionsColumn.AllowFocus = false;
            this.colStudent.OptionsFilter.AllowAutoFilter = false;
            this.colStudent.OptionsFilter.AllowFilter = false;
            this.colStudent.Visible = true;
            this.colStudent.VisibleIndex = 1;
            // 
            // colStudent1
            // 
            this.colStudent1.AppearanceCell.Font = new System.Drawing.Font("LBC", 9F);
            this.colStudent1.AppearanceCell.Options.UseFont = true;
            this.colStudent1.AppearanceHeader.Font = new System.Drawing.Font("LBC", 9F);
            this.colStudent1.AppearanceHeader.Options.UseFont = true;
            this.colStudent1.Caption = "اسم الاب";
            this.colStudent1.FieldName = "Student.FatherName";
            this.colStudent1.Name = "colStudent1";
            this.colStudent1.OptionsColumn.AllowEdit = false;
            this.colStudent1.OptionsColumn.AllowFocus = false;
            this.colStudent1.OptionsFilter.AllowAutoFilter = false;
            this.colStudent1.OptionsFilter.AllowFilter = false;
            this.colStudent1.Visible = true;
            this.colStudent1.VisibleIndex = 2;
            // 
            // colStudent2
            // 
            this.colStudent2.AppearanceCell.Font = new System.Drawing.Font("LBC", 9F);
            this.colStudent2.AppearanceCell.Options.UseFont = true;
            this.colStudent2.AppearanceHeader.Font = new System.Drawing.Font("LBC", 9F);
            this.colStudent2.AppearanceHeader.Options.UseFont = true;
            this.colStudent2.Caption = "الكنية";
            this.colStudent2.FieldName = "Student.Surname";
            this.colStudent2.Name = "colStudent2";
            this.colStudent2.OptionsColumn.AllowEdit = false;
            this.colStudent2.OptionsColumn.AllowFocus = false;
            this.colStudent2.OptionsFilter.AllowAutoFilter = false;
            this.colStudent2.OptionsFilter.AllowFilter = false;
            this.colStudent2.Visible = true;
            this.colStudent2.VisibleIndex = 3;
            // 
            // colSubject
            // 
            this.colSubject.AppearanceCell.Font = new System.Drawing.Font("LBC", 9F);
            this.colSubject.AppearanceCell.Options.UseFont = true;
            this.colSubject.AppearanceHeader.Font = new System.Drawing.Font("LBC", 9F);
            this.colSubject.AppearanceHeader.Options.UseFont = true;
            this.colSubject.Caption = "اسم المادة";
            this.colSubject.FieldName = "Subject.SubjectName";
            this.colSubject.Name = "colSubject";
            this.colSubject.OptionsColumn.AllowEdit = false;
            this.colSubject.OptionsColumn.AllowFocus = false;
            this.colSubject.OptionsFilter.AllowAutoFilter = false;
            this.colSubject.OptionsFilter.AllowFilter = false;
            this.colSubject.Visible = true;
            this.colSubject.VisibleIndex = 4;
            // 
            // colClass
            // 
            this.colClass.AppearanceCell.Font = new System.Drawing.Font("LBC", 9F);
            this.colClass.AppearanceCell.Options.UseFont = true;
            this.colClass.AppearanceHeader.Font = new System.Drawing.Font("LBC", 9F);
            this.colClass.AppearanceHeader.Options.UseFont = true;
            this.colClass.Caption = "الصف";
            this.colClass.FieldName = "Class.ClassName";
            this.colClass.Name = "colClass";
            this.colClass.OptionsColumn.AllowEdit = false;
            this.colClass.OptionsColumn.AllowFocus = false;
            this.colClass.OptionsFilter.AllowAutoFilter = false;
            this.colClass.OptionsFilter.AllowFilter = false;
            this.colClass.Visible = true;
            this.colClass.VisibleIndex = 5;
            // 
            // colYearlyWorkScore
            // 
            this.colYearlyWorkScore.AppearanceCell.Font = new System.Drawing.Font("LBC", 9F);
            this.colYearlyWorkScore.AppearanceCell.Options.UseFont = true;
            this.colYearlyWorkScore.AppearanceHeader.Font = new System.Drawing.Font("LBC", 9F);
            this.colYearlyWorkScore.AppearanceHeader.Options.UseFont = true;
            this.colYearlyWorkScore.Caption = "اعمال السنة";
            this.colYearlyWorkScore.FieldName = "YearlyWorkScore";
            this.colYearlyWorkScore.Name = "colYearlyWorkScore";
            this.colYearlyWorkScore.OptionsColumn.AllowEdit = false;
            this.colYearlyWorkScore.OptionsColumn.AllowFocus = false;
            this.colYearlyWorkScore.OptionsFilter.AllowAutoFilter = false;
            this.colYearlyWorkScore.OptionsFilter.AllowFilter = false;
            this.colYearlyWorkScore.Visible = true;
            this.colYearlyWorkScore.VisibleIndex = 5;
            // 
            // colFinalExamScore
            // 
            this.colFinalExamScore.AppearanceCell.Font = new System.Drawing.Font("LBC", 9F);
            this.colFinalExamScore.AppearanceCell.Options.UseFont = true;
            this.colFinalExamScore.AppearanceHeader.Font = new System.Drawing.Font("LBC", 9F);
            this.colFinalExamScore.AppearanceHeader.Options.UseFont = true;
            this.colFinalExamScore.Caption = "الامتحان النهائي";
            this.colFinalExamScore.FieldName = "FinalExamScore";
            this.colFinalExamScore.Name = "colFinalExamScore";
            this.colFinalExamScore.OptionsColumn.AllowEdit = false;
            this.colFinalExamScore.OptionsColumn.AllowFocus = false;
            this.colFinalExamScore.OptionsFilter.AllowAutoFilter = false;
            this.colFinalExamScore.OptionsFilter.AllowFilter = false;
            this.colFinalExamScore.Visible = true;
            this.colFinalExamScore.VisibleIndex = 6;
            // 
            // gridControl1
            // 
            this.gridControl1.DataSource = this.studentBindingSource1;
            this.gridControl1.Dock = System.Windows.Forms.DockStyle.Right;
            this.gridControl1.Location = new System.Drawing.Point(553, 0);
            this.gridControl1.MainView = this.gridView1;
            this.gridControl1.Name = "gridControl1";
            this.gridControl1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.gridControl1.Size = new System.Drawing.Size(372, 338);
            this.gridControl1.TabIndex = 0;
            this.gridControl1.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gridView1});
            this.gridControl1.DoubleClick += new System.EventHandler(this.gridControl1_DoubleClick);
            // 
            // studentBindingSource1
            // 
            this.studentBindingSource1.DataMember = "Student";
            this.studentBindingSource1.DataSource = this.schoolSystemDataSet11;
            // 
            // schoolSystemDataSet11
            // 
            this.schoolSystemDataSet11.DataSetName = "SchoolSystemDataSet11";
            this.schoolSystemDataSet11.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // gridView1
            // 
            this.gridView1.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colStudentID,
            this.colFirstName,
            this.colFatherName,
            this.colSurname});
            this.gridView1.GridControl = this.gridControl1;
            this.gridView1.Name = "gridView1";
            // 
            // colStudentID
            // 
            this.colStudentID.AppearanceCell.Font = new System.Drawing.Font("LBC", 9F);
            this.colStudentID.AppearanceCell.Options.UseFont = true;
            this.colStudentID.AppearanceHeader.Font = new System.Drawing.Font("LBC", 9F);
            this.colStudentID.AppearanceHeader.Options.UseFont = true;
            this.colStudentID.Caption = "رقم الطالب";
            this.colStudentID.FieldName = "StudentID";
            this.colStudentID.Name = "colStudentID";
            this.colStudentID.OptionsColumn.AllowEdit = false;
            this.colStudentID.OptionsColumn.AllowFocus = false;
            this.colStudentID.OptionsFilter.AllowAutoFilter = false;
            this.colStudentID.OptionsFilter.AllowFilter = false;
            this.colStudentID.Visible = true;
            this.colStudentID.VisibleIndex = 0;
            // 
            // colFirstName
            // 
            this.colFirstName.AppearanceCell.Font = new System.Drawing.Font("LBC", 9F);
            this.colFirstName.AppearanceCell.Options.UseFont = true;
            this.colFirstName.AppearanceHeader.Font = new System.Drawing.Font("LBC", 9F);
            this.colFirstName.AppearanceHeader.Options.UseFont = true;
            this.colFirstName.Caption = "الاسم";
            this.colFirstName.FieldName = "FirstName";
            this.colFirstName.Name = "colFirstName";
            this.colFirstName.OptionsColumn.AllowEdit = false;
            this.colFirstName.OptionsColumn.AllowFocus = false;
            this.colFirstName.OptionsFilter.AllowAutoFilter = false;
            this.colFirstName.OptionsFilter.AllowFilter = false;
            this.colFirstName.Visible = true;
            this.colFirstName.VisibleIndex = 1;
            // 
            // colFatherName
            // 
            this.colFatherName.AppearanceCell.Font = new System.Drawing.Font("LBC", 9F);
            this.colFatherName.AppearanceCell.Options.UseFont = true;
            this.colFatherName.AppearanceHeader.Font = new System.Drawing.Font("LBC", 9F);
            this.colFatherName.AppearanceHeader.Options.UseFont = true;
            this.colFatherName.Caption = "إسم الاب";
            this.colFatherName.FieldName = "FatherName";
            this.colFatherName.Name = "colFatherName";
            this.colFatherName.OptionsColumn.AllowEdit = false;
            this.colFatherName.OptionsColumn.AllowFocus = false;
            this.colFatherName.OptionsFilter.AllowAutoFilter = false;
            this.colFatherName.OptionsFilter.AllowFilter = false;
            this.colFatherName.Visible = true;
            this.colFatherName.VisibleIndex = 2;
            // 
            // colSurname
            // 
            this.colSurname.AppearanceCell.Font = new System.Drawing.Font("LBC", 9F);
            this.colSurname.AppearanceCell.Options.UseFont = true;
            this.colSurname.AppearanceHeader.Font = new System.Drawing.Font("LBC", 9F);
            this.colSurname.AppearanceHeader.Options.UseFont = true;
            this.colSurname.Caption = "اللقب";
            this.colSurname.FieldName = "Surname";
            this.colSurname.Name = "colSurname";
            this.colSurname.OptionsColumn.AllowEdit = false;
            this.colSurname.OptionsColumn.AllowFocus = false;
            this.colSurname.OptionsFilter.AllowAutoFilter = false;
            this.colSurname.OptionsFilter.AllowFilter = false;
            this.colSurname.Visible = true;
            this.colSurname.VisibleIndex = 3;
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.label8);
            this.panel2.Controls.Add(this.txtlkab);
            this.panel2.Controls.Add(this.txt_nadad);
            this.panel2.Controls.Add(this.label9);
            this.panel2.Controls.Add(this.txt_final);
            this.panel2.Controls.Add(this.txt_al);
            this.panel2.Controls.Add(this.label4);
            this.panel2.Controls.Add(this.label3);
            this.panel2.Controls.Add(this.com_txtna);
            this.panel2.Controls.Add(this.com_clas);
            this.panel2.Controls.Add(this.com_sapj);
            this.panel2.Controls.Add(this.txt_cl);
            this.panel2.Controls.Add(this.label5);
            this.panel2.Controls.Add(this.label6);
            this.panel2.Controls.Add(this.label2);
            this.panel2.Controls.Add(this.label1);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel2.Location = new System.Drawing.Point(0, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(925, 90);
            this.panel2.TabIndex = 2;
            // 
            // label8
            // 
            this.label8.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("LBC", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(463, 12);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(47, 21);
            this.label8.TabIndex = 6;
            this.label8.Text = "الكنية";
            // 
            // txtlkab
            // 
            this.txtlkab.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtlkab.AutoSize = true;
            this.txtlkab.Font = new System.Drawing.Font("LBC", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtlkab.Location = new System.Drawing.Point(408, 12);
            this.txtlkab.Name = "txtlkab";
            this.txtlkab.Size = new System.Drawing.Size(54, 21);
            this.txtlkab.TabIndex = 7;
            this.txtlkab.Text = "...........";
            // 
            // txt_nadad
            // 
            this.txt_nadad.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txt_nadad.AutoSize = true;
            this.txt_nadad.Font = new System.Drawing.Font("LBC", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_nadad.Location = new System.Drawing.Point(531, 12);
            this.txt_nadad.Name = "txt_nadad";
            this.txt_nadad.Size = new System.Drawing.Size(54, 21);
            this.txt_nadad.TabIndex = 8;
            this.txt_nadad.Text = "...........";
            // 
            // label9
            // 
            this.label9.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("LBC", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(588, 9);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(67, 21);
            this.label9.TabIndex = 9;
            this.label9.Text = "إسم الاب";
            // 
            // txt_final
            // 
            this.txt_final.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txt_final.BackColor = System.Drawing.Color.White;
            this.txt_final.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt_final.FocusedLineColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.txt_final.Font = new System.Drawing.Font("LBC", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_final.LineColor = System.Drawing.Color.Gainsboro;
            this.txt_final.Location = new System.Drawing.Point(167, 56);
            this.txt_final.Name = "txt_final";
            this.txt_final.PasswordChar = '\0';
            this.txt_final.SelectedText = "";
            this.txt_final.Size = new System.Drawing.Size(81, 31);
            this.txt_final.TabIndex = 5;
            this.txt_final.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txt_al
            // 
            this.txt_al.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txt_al.BackColor = System.Drawing.Color.White;
            this.txt_al.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt_al.FocusedLineColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.txt_al.Font = new System.Drawing.Font("LBC", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_al.LineColor = System.Drawing.Color.Gainsboro;
            this.txt_al.Location = new System.Drawing.Point(166, 9);
            this.txt_al.Name = "txt_al";
            this.txt_al.PasswordChar = '\0';
            this.txt_al.SelectedText = "";
            this.txt_al.Size = new System.Drawing.Size(82, 31);
            this.txt_al.TabIndex = 5;
            this.txt_al.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label4
            // 
            this.label4.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("LBC", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(254, 59);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(129, 20);
            this.label4.TabIndex = 3;
            this.label4.Text = "درجة الإمتحان النهائي";
            // 
            // label3
            // 
            this.label3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("LBC", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(251, 15);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(78, 20);
            this.label3.TabIndex = 3;
            this.label3.Text = "اعمال السنة";
            // 
            // com_txtna
            // 
            this.com_txtna.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.com_txtna.BackColor = System.Drawing.Color.Transparent;
            this.com_txtna.BaseColor = System.Drawing.Color.White;
            this.com_txtna.BorderColor = System.Drawing.Color.Silver;
            this.com_txtna.DataBindings.Add(new System.Windows.Forms.Binding("SelectedValue", this.studentBindingSource, "StudentID", true));
            this.com_txtna.DataSource = this.studentBindingSource;
            this.com_txtna.DisplayMember = "FirstName";
            this.com_txtna.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.com_txtna.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.com_txtna.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.com_txtna.FocusedColor = System.Drawing.Color.Empty;
            this.com_txtna.Font = new System.Drawing.Font("LBC", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.com_txtna.ForeColor = System.Drawing.Color.Black;
            this.com_txtna.FormattingEnabled = true;
            this.com_txtna.Location = new System.Drawing.Point(663, 6);
            this.com_txtna.Name = "com_txtna";
            this.com_txtna.OnHoverItemBaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            this.com_txtna.OnHoverItemForeColor = System.Drawing.Color.White;
            this.com_txtna.Size = new System.Drawing.Size(160, 29);
            this.com_txtna.TabIndex = 1;
            this.com_txtna.ValueMember = "StudentID";
            // 
            // studentBindingSource
            // 
            this.studentBindingSource.DataMember = "Student";
            this.studentBindingSource.DataSource = this.schoolSystemDataSet12;
            // 
            // schoolSystemDataSet12
            // 
            this.schoolSystemDataSet12.DataSetName = "SchoolSystemDataSet12";
            this.schoolSystemDataSet12.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // com_clas
            // 
            this.com_clas.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.com_clas.BackColor = System.Drawing.Color.Transparent;
            this.com_clas.BaseColor = System.Drawing.Color.White;
            this.com_clas.BorderColor = System.Drawing.Color.Silver;
            this.com_clas.DataBindings.Add(new System.Windows.Forms.Binding("SelectedValue", this.classBindingSource, "clasID", true));
            this.com_clas.DataSource = this.classBindingSource;
            this.com_clas.DisplayMember = "ClassName";
            this.com_clas.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.com_clas.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.com_clas.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.com_clas.FocusedColor = System.Drawing.Color.Empty;
            this.com_clas.Font = new System.Drawing.Font("LBC", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.com_clas.ForeColor = System.Drawing.Color.Black;
            this.com_clas.FormattingEnabled = true;
            this.com_clas.Location = new System.Drawing.Point(444, 58);
            this.com_clas.Name = "com_clas";
            this.com_clas.OnHoverItemBaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            this.com_clas.OnHoverItemForeColor = System.Drawing.Color.White;
            this.com_clas.Size = new System.Drawing.Size(155, 29);
            this.com_clas.TabIndex = 1;
            this.com_clas.ValueMember = "clasID";
            // 
            // classBindingSource
            // 
            this.classBindingSource.DataMember = "Class";
            this.classBindingSource.DataSource = this.schoolSystemDataSet14;
            // 
            // schoolSystemDataSet14
            // 
            this.schoolSystemDataSet14.DataSetName = "SchoolSystemDataSet14";
            this.schoolSystemDataSet14.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // com_sapj
            // 
            this.com_sapj.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.com_sapj.BackColor = System.Drawing.Color.Transparent;
            this.com_sapj.BaseColor = System.Drawing.Color.White;
            this.com_sapj.BorderColor = System.Drawing.Color.Silver;
            this.com_sapj.DataBindings.Add(new System.Windows.Forms.Binding("SelectedValue", this.subjectBindingSource, "SubjectID", true));
            this.com_sapj.DataSource = this.subjectBindingSource;
            this.com_sapj.DisplayMember = "SubjectName";
            this.com_sapj.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.com_sapj.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.com_sapj.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.com_sapj.FocusedColor = System.Drawing.Color.Empty;
            this.com_sapj.Font = new System.Drawing.Font("LBC", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.com_sapj.ForeColor = System.Drawing.Color.Black;
            this.com_sapj.FormattingEnabled = true;
            this.com_sapj.Location = new System.Drawing.Point(663, 58);
            this.com_sapj.Name = "com_sapj";
            this.com_sapj.OnHoverItemBaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            this.com_sapj.OnHoverItemForeColor = System.Drawing.Color.White;
            this.com_sapj.Size = new System.Drawing.Size(160, 29);
            this.com_sapj.TabIndex = 1;
            this.com_sapj.ValueMember = "SubjectID";
            // 
            // subjectBindingSource
            // 
            this.subjectBindingSource.DataMember = "Subject";
            this.subjectBindingSource.DataSource = this.schoolSystemDataSet9;
            // 
            // schoolSystemDataSet9
            // 
            this.schoolSystemDataSet9.DataSetName = "SchoolSystemDataSet9";
            this.schoolSystemDataSet9.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // txt_cl
            // 
            this.txt_cl.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txt_cl.AutoSize = true;
            this.txt_cl.Font = new System.Drawing.Font("LBC", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_cl.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.txt_cl.Location = new System.Drawing.Point(19, 14);
            this.txt_cl.Name = "txt_cl";
            this.txt_cl.Size = new System.Drawing.Size(50, 21);
            this.txt_cl.TabIndex = 0;
            this.txt_cl.Text = "00.00";
            // 
            // label5
            // 
            this.label5.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("LBC", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(610, 58);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(45, 21);
            this.label5.TabIndex = 0;
            this.label5.Text = "الصف";
            // 
            // label6
            // 
            this.label6.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("LBC", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.label6.Location = new System.Drawing.Point(68, 14);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(92, 20);
            this.label6.TabIndex = 0;
            this.label6.Text = ":الدرجة النهائية";
            // 
            // label2
            // 
            this.label2.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("LBC", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(834, 58);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(79, 21);
            this.label2.TabIndex = 0;
            this.label2.Text = "اسم المادة";
            // 
            // label1
            // 
            this.label1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("LBC", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(829, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(84, 21);
            this.label1.TabIndex = 0;
            this.label1.Text = "اسم الطالب";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.BlanchedAlmond;
            this.panel1.Controls.Add(this.txt_share);
            this.panel1.Controls.Add(this.label7);
            this.panel1.Controls.Add(this.btn_update);
            this.panel1.Controls.Add(this.btn_delelt);
            this.panel1.Controls.Add(this.btn_edit);
            this.panel1.Controls.Add(this.btn_add);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel1.Location = new System.Drawing.Point(0, 428);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(925, 62);
            this.panel1.TabIndex = 1;
            // 
            // txt_share
            // 
            this.txt_share.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)));
            this.txt_share.BackColor = System.Drawing.Color.White;
            this.txt_share.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt_share.FocusedLineColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.txt_share.Font = new System.Drawing.Font("LBC", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_share.LineColor = System.Drawing.Color.Gainsboro;
            this.txt_share.Location = new System.Drawing.Point(65, 19);
            this.txt_share.Name = "txt_share";
            this.txt_share.PasswordChar = '\0';
            this.txt_share.SelectedText = "";
            this.txt_share.Size = new System.Drawing.Size(205, 31);
            this.txt_share.TabIndex = 7;
            this.txt_share.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txt_share.TextChanged += new System.EventHandler(this.txt_share_TextChanged);
            // 
            // label7
            // 
            this.label7.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("LBC", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(276, 21);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(107, 21);
            this.label7.TabIndex = 6;
            this.label7.Text = "البحث عن طالب";
            // 
            // btn_update
            // 
            this.btn_update.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btn_update.AnimationHoverSpeed = 0.07F;
            this.btn_update.AnimationSpeed = 0.03F;
            this.btn_update.BaseColor1 = System.Drawing.Color.Wheat;
            this.btn_update.BaseColor2 = System.Drawing.Color.Khaki;
            this.btn_update.BorderColor = System.Drawing.Color.Transparent;
            this.btn_update.DialogResult = System.Windows.Forms.DialogResult.None;
            this.btn_update.FocusedColor = System.Drawing.Color.Empty;
            this.btn_update.Font = new System.Drawing.Font("LBC", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_update.ForeColor = System.Drawing.Color.Black;
            this.btn_update.Image = null;
            this.btn_update.ImageSize = new System.Drawing.Size(20, 20);
            this.btn_update.Location = new System.Drawing.Point(487, 8);
            this.btn_update.Name = "btn_update";
            this.btn_update.OnHoverBaseColor1 = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            this.btn_update.OnHoverBaseColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.btn_update.OnHoverBorderColor = System.Drawing.Color.Black;
            this.btn_update.OnHoverForeColor = System.Drawing.Color.White;
            this.btn_update.OnHoverImage = null;
            this.btn_update.OnPressedColor = System.Drawing.Color.Black;
            this.btn_update.Size = new System.Drawing.Size(100, 42);
            this.btn_update.TabIndex = 1;
            this.btn_update.Text = "تحديث";
            this.btn_update.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.btn_update.Click += new System.EventHandler(this.btn_update_Click);
            // 
            // btn_delelt
            // 
            this.btn_delelt.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btn_delelt.AnimationHoverSpeed = 0.07F;
            this.btn_delelt.AnimationSpeed = 0.03F;
            this.btn_delelt.BaseColor1 = System.Drawing.Color.OrangeRed;
            this.btn_delelt.BaseColor2 = System.Drawing.Color.OrangeRed;
            this.btn_delelt.BorderColor = System.Drawing.Color.Transparent;
            this.btn_delelt.DialogResult = System.Windows.Forms.DialogResult.None;
            this.btn_delelt.FocusedColor = System.Drawing.Color.Empty;
            this.btn_delelt.Font = new System.Drawing.Font("LBC", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_delelt.ForeColor = System.Drawing.Color.Black;
            this.btn_delelt.Image = null;
            this.btn_delelt.ImageSize = new System.Drawing.Size(20, 20);
            this.btn_delelt.Location = new System.Drawing.Point(593, 8);
            this.btn_delelt.Name = "btn_delelt";
            this.btn_delelt.OnHoverBaseColor1 = System.Drawing.Color.Red;
            this.btn_delelt.OnHoverBaseColor2 = System.Drawing.Color.Red;
            this.btn_delelt.OnHoverBorderColor = System.Drawing.Color.Black;
            this.btn_delelt.OnHoverForeColor = System.Drawing.Color.White;
            this.btn_delelt.OnHoverImage = null;
            this.btn_delelt.OnPressedColor = System.Drawing.Color.Black;
            this.btn_delelt.Size = new System.Drawing.Size(100, 42);
            this.btn_delelt.TabIndex = 1;
            this.btn_delelt.Text = "حذف";
            this.btn_delelt.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.btn_delelt.Click += new System.EventHandler(this.btn_delelt_Click);
            // 
            // btn_edit
            // 
            this.btn_edit.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btn_edit.AnimationHoverSpeed = 0.07F;
            this.btn_edit.AnimationSpeed = 0.03F;
            this.btn_edit.BaseColor1 = System.Drawing.Color.Moccasin;
            this.btn_edit.BaseColor2 = System.Drawing.Color.Peru;
            this.btn_edit.BorderColor = System.Drawing.Color.Transparent;
            this.btn_edit.DialogResult = System.Windows.Forms.DialogResult.None;
            this.btn_edit.FocusedColor = System.Drawing.Color.Empty;
            this.btn_edit.Font = new System.Drawing.Font("LBC", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_edit.ForeColor = System.Drawing.Color.Black;
            this.btn_edit.Image = null;
            this.btn_edit.ImageSize = new System.Drawing.Size(20, 20);
            this.btn_edit.Location = new System.Drawing.Point(699, 8);
            this.btn_edit.Name = "btn_edit";
            this.btn_edit.OnHoverBaseColor1 = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btn_edit.OnHoverBaseColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btn_edit.OnHoverBorderColor = System.Drawing.Color.Black;
            this.btn_edit.OnHoverForeColor = System.Drawing.Color.White;
            this.btn_edit.OnHoverImage = null;
            this.btn_edit.OnPressedColor = System.Drawing.Color.Black;
            this.btn_edit.Size = new System.Drawing.Size(100, 42);
            this.btn_edit.TabIndex = 1;
            this.btn_edit.Text = "تعديل";
            this.btn_edit.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.btn_edit.Click += new System.EventHandler(this.btn_edit_Click);
            // 
            // btn_add
            // 
            this.btn_add.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btn_add.AnimationHoverSpeed = 0.07F;
            this.btn_add.AnimationSpeed = 0.03F;
            this.btn_add.BaseColor1 = System.Drawing.Color.PaleGreen;
            this.btn_add.BaseColor2 = System.Drawing.Color.SpringGreen;
            this.btn_add.BorderColor = System.Drawing.Color.Transparent;
            this.btn_add.DialogResult = System.Windows.Forms.DialogResult.None;
            this.btn_add.FocusedColor = System.Drawing.Color.Empty;
            this.btn_add.Font = new System.Drawing.Font("LBC", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_add.ForeColor = System.Drawing.Color.Black;
            this.btn_add.Image = null;
            this.btn_add.ImageSize = new System.Drawing.Size(20, 20);
            this.btn_add.Location = new System.Drawing.Point(805, 8);
            this.btn_add.Name = "btn_add";
            this.btn_add.OnHoverBaseColor1 = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.btn_add.OnHoverBaseColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.btn_add.OnHoverBorderColor = System.Drawing.Color.Black;
            this.btn_add.OnHoverForeColor = System.Drawing.Color.White;
            this.btn_add.OnHoverImage = null;
            this.btn_add.OnPressedColor = System.Drawing.Color.Black;
            this.btn_add.Size = new System.Drawing.Size(100, 42);
            this.btn_add.TabIndex = 1;
            this.btn_add.Text = "إضافة";
            this.btn_add.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.btn_add.Click += new System.EventHandler(this.btn_add_Click);
            // 
            // classTableAdapter
            // 
            this.classTableAdapter.ClearBeforeFill = true;
            // 
            // subjectTableAdapter
            // 
            this.subjectTableAdapter.ClearBeforeFill = true;
            // 
            // studentTableAdapter
            // 
            this.studentTableAdapter.ClearBeforeFill = true;
            // 
            // studentTableAdapter1
            // 
            this.studentTableAdapter1.ClearBeforeFill = true;
            // 
            // FRM_Grades
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 21F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(925, 490);
            this.Controls.Add(this.pan_cl);
            this.Font = new System.Drawing.Font("LBC", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "FRM_Grades";
            this.Text = "FRM_Grades";
            this.Activated += new System.EventHandler(this.FRM_Grades_Activated);
            this.Load += new System.EventHandler(this.FRM_Grades_Load);
            this.pan_cl.ResumeLayout(false);
            this.panel3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridControl2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridControl1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.studentBindingSource1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.schoolSystemDataSet11)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.studentBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.schoolSystemDataSet12)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.classBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.schoolSystemDataSet14)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.subjectBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.schoolSystemDataSet9)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        public System.Windows.Forms.Panel pan_cl;
        private System.Windows.Forms.Panel panel3;
        private DevExpress.XtraGrid.GridControl gridControl1;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView1;
        private System.Windows.Forms.Panel panel2;
        private Guna.UI.WinForms.GunaLineTextBox txt_final;
        private Guna.UI.WinForms.GunaLineTextBox txt_al;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private Guna.UI.WinForms.GunaComboBox com_sapj;
        private System.Windows.Forms.Label txt_cl;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel1;
        private Guna.UI.WinForms.GunaGradientButton btn_update;
        private Guna.UI.WinForms.GunaGradientButton btn_delelt;
        private Guna.UI.WinForms.GunaGradientButton btn_edit;
        private Guna.UI.WinForms.GunaGradientButton btn_add;
        private Guna.UI.WinForms.GunaComboBox com_txtna;
        private Guna.UI.WinForms.GunaComboBox com_clas;
        private System.Windows.Forms.Label label5;
        private SchoolSystemDataSet14 schoolSystemDataSet14;
        private System.Windows.Forms.BindingSource classBindingSource;
        private SchoolSystemDataSet14TableAdapters.ClassTableAdapter classTableAdapter;
        private SchoolSystemDataSet9 schoolSystemDataSet9;
        private System.Windows.Forms.BindingSource subjectBindingSource;
        private SchoolSystemDataSet9TableAdapters.SubjectTableAdapter subjectTableAdapter;
        private Guna.UI.WinForms.GunaLineTextBox txt_share;
        private System.Windows.Forms.Label label7;
        private DevExpress.XtraGrid.Columns.GridColumn colStudentID;
        private DevExpress.XtraGrid.Columns.GridColumn colFirstName;
        private DevExpress.XtraGrid.Columns.GridColumn colFatherName;
        private DevExpress.XtraGrid.Columns.GridColumn colSurname;
        private SchoolSystemDataSet12 schoolSystemDataSet12;
        private System.Windows.Forms.BindingSource studentBindingSource;
        private SchoolSystemDataSet12TableAdapters.StudentTableAdapter studentTableAdapter;
        private DevExpress.XtraGrid.GridControl gridControl2;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView2;
        private DevExpress.XtraGrid.Columns.GridColumn colGradeID;
        private DevExpress.XtraGrid.Columns.GridColumn colStudent;
        private DevExpress.XtraGrid.Columns.GridColumn colSubject;
        private DevExpress.XtraGrid.Columns.GridColumn colClass;
        private DevExpress.XtraGrid.Columns.GridColumn colYearlyWorkScore;
        private DevExpress.XtraGrid.Columns.GridColumn colFinalExamScore;
        private SchoolSystemDataSet11 schoolSystemDataSet11;
        private System.Windows.Forms.BindingSource studentBindingSource1;
        private SchoolSystemDataSet11TableAdapters.StudentTableAdapter studentTableAdapter1;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label txtlkab;
        private System.Windows.Forms.Label txt_nadad;
        private System.Windows.Forms.Label label9;
        private DevExpress.XtraGrid.Columns.GridColumn colStudent1;
        private DevExpress.XtraGrid.Columns.GridColumn colStudent2;
    }
}