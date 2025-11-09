
namespace Sys_School
{
    partial class FRM_Students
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FRM_Students));
            this.pan_cl = new System.Windows.Forms.Panel();
            this.panel3 = new System.Windows.Forms.Panel();
            this.gridControl1 = new DevExpress.XtraGrid.GridControl();
            this.gridView1 = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colclasID = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colFirstName = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colFatherName = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colLastName = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colSurname = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colMotherName = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colNationalID = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colGender = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colDateOfBirth = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colPlaceOfBirth = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colNationality1 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.RegistrationDate = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colStu_stats = new DevExpress.XtraGrid.Columns.GridColumn();
            this.panel2 = new System.Windows.Forms.Panel();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.stet_montsb = new System.Windows.Forms.RadioButton();
            this.stet_ndam = new System.Windows.Forms.RadioButton();
            this.stat_montkl = new System.Windows.Forms.RadioButton();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.radio_man = new System.Windows.Forms.RadioButton();
            this.radio_wman = new System.Windows.Forms.RadioButton();
            this.com_clas = new System.Windows.Forms.ComboBox();
            this.classBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.schoolSystemDataSet14 = new Sys_School.SchoolSystemDataSet14();
            this.combo_gansya = new System.Windows.Forms.ComboBox();
            this.nationalitieBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.schoolSystemDataSet5 = new Sys_School.SchoolSystemDataSet5();
            this.btn_gan = new DevExpress.XtraEditors.SimpleButton();
            this.date_dip = new System.Windows.Forms.DateTimePicker();
            this.txtlkab = new Guna.UI.WinForms.GunaLineTextBox();
            this.txt_nadad = new Guna.UI.WinForms.GunaLineTextBox();
            this.txt_mam = new Guna.UI.WinForms.GunaLineTextBox();
            this.txt_mahal = new Guna.UI.WinForms.GunaLineTextBox();
            this.txt_makan = new Guna.UI.WinForms.GunaLineTextBox();
            this.txt_nID = new Guna.UI.WinForms.GunaLineTextBox();
            this.txt_jad = new Guna.UI.WinForms.GunaLineTextBox();
            this.txt_1name = new Guna.UI.WinForms.GunaLineTextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.gunaGradientButton5 = new Guna.UI.WinForms.GunaGradientButton();
            this.gunaGradientButton4 = new Guna.UI.WinForms.GunaGradientButton();
            this.btn_edit = new Guna.UI.WinForms.GunaGradientButton();
            this.btn_add = new Guna.UI.WinForms.GunaGradientButton();
            this.nationalitieTableAdapter = new Sys_School.SchoolSystemDataSet5TableAdapters.NationalitieTableAdapter();
            this.classTableAdapter = new Sys_School.SchoolSystemDataSet14TableAdapters.ClassTableAdapter();
            this.colClass = new DevExpress.XtraGrid.Columns.GridColumn();
            this.pan_cl.SuspendLayout();
            this.panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridControl1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).BeginInit();
            this.panel2.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.classBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.schoolSystemDataSet14)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nationalitieBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.schoolSystemDataSet5)).BeginInit();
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
            this.pan_cl.Size = new System.Drawing.Size(983, 482);
            this.pan_cl.TabIndex = 1;
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.gridControl1);
            this.panel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel3.Location = new System.Drawing.Point(0, 0);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(651, 420);
            this.panel3.TabIndex = 7;
            // 
            // gridControl1
            // 
            this.gridControl1.DataSource = typeof(Sys_School.Student);
            this.gridControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridControl1.Location = new System.Drawing.Point(0, 0);
            this.gridControl1.MainView = this.gridView1;
            this.gridControl1.Name = "gridControl1";
            this.gridControl1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.gridControl1.Size = new System.Drawing.Size(651, 420);
            this.gridControl1.TabIndex = 0;
            this.gridControl1.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gridView1});
            this.gridControl1.DoubleClick += new System.EventHandler(this.gridControl1_DoubleClick);
            // 
            // gridView1
            // 
            this.gridView1.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colclasID,
            this.colFirstName,
            this.colFatherName,
            this.colLastName,
            this.colSurname,
            this.colMotherName,
            this.colNationalID,
            this.colGender,
            this.colDateOfBirth,
            this.colPlaceOfBirth,
            this.colNationality1,
            this.RegistrationDate,
            this.colStu_stats,
            this.colClass});
            this.gridView1.GridControl = this.gridControl1;
            this.gridView1.HorzScrollVisibility = DevExpress.XtraGrid.Views.Base.ScrollVisibility.Always;
            this.gridView1.Name = "gridView1";
            this.gridView1.OptionsBehavior.AllowPixelScrolling = DevExpress.Utils.DefaultBoolean.True;
            this.gridView1.OptionsDetail.EnableMasterViewMode = false;
            this.gridView1.SortInfo.AddRange(new DevExpress.XtraGrid.Columns.GridColumnSortInfo[] {
            new DevExpress.XtraGrid.Columns.GridColumnSortInfo(this.RegistrationDate, DevExpress.Data.ColumnSortOrder.Ascending)});
            this.gridView1.VertScrollVisibility = DevExpress.XtraGrid.Views.Base.ScrollVisibility.Always;
            this.gridView1.AfterPrintRow += new DevExpress.XtraGrid.Views.Base.AfterPrintRowEventHandler(this.sc);
            // 
            // colclasID
            // 
            this.colclasID.Caption = "رقم الطالب";
            this.colclasID.FieldName = "clasID";
            this.colclasID.Name = "colclasID";
            this.colclasID.OptionsColumn.AllowEdit = false;
            this.colclasID.OptionsColumn.AllowFocus = false;
            this.colclasID.OptionsFilter.AllowAutoFilter = false;
            this.colclasID.OptionsFilter.AllowFilter = false;
            this.colclasID.Visible = true;
            this.colclasID.VisibleIndex = 0;
            this.colclasID.Width = 56;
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
            this.colFirstName.Width = 119;
            // 
            // colFatherName
            // 
            this.colFatherName.AppearanceCell.Font = new System.Drawing.Font("LBC", 9F);
            this.colFatherName.AppearanceCell.Options.UseFont = true;
            this.colFatherName.AppearanceHeader.Font = new System.Drawing.Font("LBC", 9F);
            this.colFatherName.AppearanceHeader.Options.UseFont = true;
            this.colFatherName.Caption = "اسم الاب";
            this.colFatherName.FieldName = "FatherName";
            this.colFatherName.Name = "colFatherName";
            this.colFatherName.OptionsColumn.AllowEdit = false;
            this.colFatherName.OptionsColumn.AllowFocus = false;
            this.colFatherName.OptionsFilter.AllowAutoFilter = false;
            this.colFatherName.OptionsFilter.AllowFilter = false;
            this.colFatherName.Visible = true;
            this.colFatherName.VisibleIndex = 2;
            this.colFatherName.Width = 119;
            // 
            // colLastName
            // 
            this.colLastName.AppearanceCell.Font = new System.Drawing.Font("LBC", 9F);
            this.colLastName.AppearanceCell.Options.UseFont = true;
            this.colLastName.AppearanceHeader.Font = new System.Drawing.Font("LBC", 9F);
            this.colLastName.AppearanceHeader.Options.UseFont = true;
            this.colLastName.Caption = "اسم الجد";
            this.colLastName.FieldName = "LastName";
            this.colLastName.Name = "colLastName";
            this.colLastName.OptionsColumn.AllowEdit = false;
            this.colLastName.OptionsColumn.AllowFocus = false;
            this.colLastName.OptionsFilter.AllowAutoFilter = false;
            this.colLastName.OptionsFilter.AllowFilter = false;
            this.colLastName.Visible = true;
            this.colLastName.VisibleIndex = 3;
            this.colLastName.Width = 119;
            // 
            // colSurname
            // 
            this.colSurname.AppearanceCell.Font = new System.Drawing.Font("LBC", 9F);
            this.colSurname.AppearanceCell.Options.UseFont = true;
            this.colSurname.AppearanceHeader.Font = new System.Drawing.Font("LBC", 9F);
            this.colSurname.AppearanceHeader.Options.UseFont = true;
            this.colSurname.Caption = "الكنية";
            this.colSurname.FieldName = "Surname";
            this.colSurname.Name = "colSurname";
            this.colSurname.OptionsColumn.AllowEdit = false;
            this.colSurname.OptionsColumn.AllowFocus = false;
            this.colSurname.Visible = true;
            this.colSurname.VisibleIndex = 4;
            this.colSurname.Width = 119;
            // 
            // colMotherName
            // 
            this.colMotherName.AppearanceCell.Font = new System.Drawing.Font("LBC", 9F);
            this.colMotherName.AppearanceCell.Options.UseFont = true;
            this.colMotherName.AppearanceHeader.Font = new System.Drawing.Font("LBC", 9F);
            this.colMotherName.AppearanceHeader.Options.UseFont = true;
            this.colMotherName.Caption = "اسم الام";
            this.colMotherName.FieldName = "MotherName";
            this.colMotherName.Name = "colMotherName";
            this.colMotherName.OptionsColumn.AllowEdit = false;
            this.colMotherName.OptionsColumn.AllowFocus = false;
            this.colMotherName.Visible = true;
            this.colMotherName.VisibleIndex = 5;
            this.colMotherName.Width = 119;
            // 
            // colNationalID
            // 
            this.colNationalID.AppearanceCell.Font = new System.Drawing.Font("LBC", 9F);
            this.colNationalID.AppearanceCell.Options.UseFont = true;
            this.colNationalID.AppearanceHeader.Font = new System.Drawing.Font("LBC", 9F);
            this.colNationalID.AppearanceHeader.Options.UseFont = true;
            this.colNationalID.Caption = "الرقم الوطني/رقم الجواز لغير الليبين";
            this.colNationalID.FieldName = "NationalID";
            this.colNationalID.Name = "colNationalID";
            this.colNationalID.OptionsColumn.AllowEdit = false;
            this.colNationalID.OptionsColumn.AllowFocus = false;
            this.colNationalID.Visible = true;
            this.colNationalID.VisibleIndex = 6;
            this.colNationalID.Width = 119;
            // 
            // colGender
            // 
            this.colGender.AppearanceCell.Font = new System.Drawing.Font("LBC", 9F);
            this.colGender.AppearanceCell.Options.UseFont = true;
            this.colGender.AppearanceHeader.Font = new System.Drawing.Font("LBC", 9F);
            this.colGender.AppearanceHeader.Options.UseFont = true;
            this.colGender.Caption = "الجنس";
            this.colGender.FieldName = "Gender";
            this.colGender.Name = "colGender";
            this.colGender.OptionsColumn.AllowEdit = false;
            this.colGender.OptionsColumn.AllowFocus = false;
            this.colGender.Visible = true;
            this.colGender.VisibleIndex = 9;
            this.colGender.Width = 119;
            // 
            // colDateOfBirth
            // 
            this.colDateOfBirth.AppearanceCell.Font = new System.Drawing.Font("LBC", 9F);
            this.colDateOfBirth.AppearanceCell.Options.UseFont = true;
            this.colDateOfBirth.AppearanceHeader.Font = new System.Drawing.Font("LBC", 9F);
            this.colDateOfBirth.AppearanceHeader.Options.UseFont = true;
            this.colDateOfBirth.Caption = "تاريخ الميلاد";
            this.colDateOfBirth.FieldName = "DateOfBirth";
            this.colDateOfBirth.Name = "colDateOfBirth";
            this.colDateOfBirth.OptionsColumn.AllowEdit = false;
            this.colDateOfBirth.OptionsColumn.AllowFocus = false;
            this.colDateOfBirth.Visible = true;
            this.colDateOfBirth.VisibleIndex = 8;
            this.colDateOfBirth.Width = 119;
            // 
            // colPlaceOfBirth
            // 
            this.colPlaceOfBirth.AppearanceCell.Font = new System.Drawing.Font("LBC", 9F);
            this.colPlaceOfBirth.AppearanceCell.Options.UseFont = true;
            this.colPlaceOfBirth.AppearanceHeader.Font = new System.Drawing.Font("LBC", 9F);
            this.colPlaceOfBirth.AppearanceHeader.Options.UseFont = true;
            this.colPlaceOfBirth.Caption = "مكان الميلاد";
            this.colPlaceOfBirth.FieldName = "PlaceOfBirth";
            this.colPlaceOfBirth.Name = "colPlaceOfBirth";
            this.colPlaceOfBirth.OptionsColumn.AllowEdit = false;
            this.colPlaceOfBirth.OptionsColumn.AllowFocus = false;
            this.colPlaceOfBirth.Visible = true;
            this.colPlaceOfBirth.VisibleIndex = 7;
            this.colPlaceOfBirth.Width = 119;
            // 
            // colNationality1
            // 
            this.colNationality1.AppearanceCell.Font = new System.Drawing.Font("LBC", 9F);
            this.colNationality1.AppearanceCell.Options.UseFont = true;
            this.colNationality1.AppearanceHeader.Font = new System.Drawing.Font("LBC", 9F);
            this.colNationality1.AppearanceHeader.Options.UseFont = true;
            this.colNationality1.Caption = "الجنسية";
            this.colNationality1.FieldName = "Nationality";
            this.colNationality1.Name = "colNationality1";
            this.colNationality1.OptionsColumn.AllowEdit = false;
            this.colNationality1.OptionsColumn.AllowFocus = false;
            this.colNationality1.Visible = true;
            this.colNationality1.VisibleIndex = 10;
            this.colNationality1.Width = 62;
            // 
            // RegistrationDate
            // 
            this.RegistrationDate.AppearanceCell.Font = new System.Drawing.Font("LBC", 9F);
            this.RegistrationDate.AppearanceCell.Options.UseFont = true;
            this.RegistrationDate.AppearanceHeader.Font = new System.Drawing.Font("LBC", 9F);
            this.RegistrationDate.AppearanceHeader.Options.UseFont = true;
            this.RegistrationDate.Caption = "تاريخ  التسجيل";
            this.RegistrationDate.FieldName = "RegistrationDate";
            this.RegistrationDate.Name = "RegistrationDate";
            this.RegistrationDate.OptionsColumn.AllowEdit = false;
            this.RegistrationDate.OptionsColumn.AllowFocus = false;
            this.RegistrationDate.OptionsFilter.AllowAutoFilter = false;
            this.RegistrationDate.OptionsFilter.AllowFilter = false;
            this.RegistrationDate.Visible = true;
            this.RegistrationDate.VisibleIndex = 13;
            this.RegistrationDate.Width = 190;
            // 
            // colStu_stats
            // 
            this.colStu_stats.AppearanceCell.Font = new System.Drawing.Font("LBC", 9F);
            this.colStu_stats.AppearanceCell.Options.UseFont = true;
            this.colStu_stats.AppearanceHeader.Font = new System.Drawing.Font("LBC", 9F);
            this.colStu_stats.AppearanceHeader.Options.UseFont = true;
            this.colStu_stats.Caption = "حالة الطالب";
            this.colStu_stats.FieldName = "Stu_stats";
            this.colStu_stats.Name = "colStu_stats";
            this.colStu_stats.OptionsColumn.AllowEdit = false;
            this.colStu_stats.Visible = true;
            this.colStu_stats.VisibleIndex = 12;
            this.colStu_stats.Width = 140;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.SystemColors.Control;
            this.panel2.Controls.Add(this.groupBox2);
            this.panel2.Controls.Add(this.groupBox1);
            this.panel2.Controls.Add(this.com_clas);
            this.panel2.Controls.Add(this.combo_gansya);
            this.panel2.Controls.Add(this.btn_gan);
            this.panel2.Controls.Add(this.date_dip);
            this.panel2.Controls.Add(this.txtlkab);
            this.panel2.Controls.Add(this.txt_nadad);
            this.panel2.Controls.Add(this.txt_mam);
            this.panel2.Controls.Add(this.txt_mahal);
            this.panel2.Controls.Add(this.txt_makan);
            this.panel2.Controls.Add(this.txt_nID);
            this.panel2.Controls.Add(this.txt_jad);
            this.panel2.Controls.Add(this.txt_1name);
            this.panel2.Controls.Add(this.label3);
            this.panel2.Controls.Add(this.label2);
            this.panel2.Controls.Add(this.label8);
            this.panel2.Controls.Add(this.label10);
            this.panel2.Controls.Add(this.label11);
            this.panel2.Controls.Add(this.label9);
            this.panel2.Controls.Add(this.label7);
            this.panel2.Controls.Add(this.label6);
            this.panel2.Controls.Add(this.label5);
            this.panel2.Controls.Add(this.label4);
            this.panel2.Controls.Add(this.label1);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Right;
            this.panel2.Location = new System.Drawing.Point(651, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(332, 420);
            this.panel2.TabIndex = 6;
            this.panel2.Paint += new System.Windows.Forms.PaintEventHandler(this.panel2_Paint);
            // 
            // groupBox2
            // 
            this.groupBox2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox2.Controls.Add(this.stet_montsb);
            this.groupBox2.Controls.Add(this.stet_ndam);
            this.groupBox2.Controls.Add(this.stat_montkl);
            this.groupBox2.Font = new System.Drawing.Font("LBC", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox2.Location = new System.Drawing.Point(10, 377);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.groupBox2.Size = new System.Drawing.Size(310, 40);
            this.groupBox2.TabIndex = 89;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "حالة الطالب";
            // 
            // stet_montsb
            // 
            this.stet_montsb.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.stet_montsb.AutoSize = true;
            this.stet_montsb.Font = new System.Drawing.Font("LBC", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.stet_montsb.Location = new System.Drawing.Point(78, 10);
            this.stet_montsb.Name = "stet_montsb";
            this.stet_montsb.Size = new System.Drawing.Size(71, 24);
            this.stet_montsb.TabIndex = 12;
            this.stet_montsb.TabStop = true;
            this.stet_montsb.Text = "منتسب";
            this.stet_montsb.UseVisualStyleBackColor = true;
            // 
            // stet_ndam
            // 
            this.stet_ndam.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.stet_ndam.AutoSize = true;
            this.stet_ndam.Font = new System.Drawing.Font("LBC", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.stet_ndam.Location = new System.Drawing.Point(153, 10);
            this.stet_ndam.Name = "stet_ndam";
            this.stet_ndam.Size = new System.Drawing.Size(68, 24);
            this.stet_ndam.TabIndex = 12;
            this.stet_ndam.TabStop = true;
            this.stet_ndam.Text = "نظامي";
            this.stet_ndam.UseVisualStyleBackColor = true;
            // 
            // stat_montkl
            // 
            this.stat_montkl.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.stat_montkl.AutoSize = true;
            this.stat_montkl.Font = new System.Drawing.Font("LBC", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.stat_montkl.Location = new System.Drawing.Point(-5, 10);
            this.stat_montkl.Name = "stat_montkl";
            this.stat_montkl.Size = new System.Drawing.Size(63, 24);
            this.stat_montkl.TabIndex = 11;
            this.stat_montkl.TabStop = true;
            this.stat_montkl.Text = "منتقل";
            this.stat_montkl.UseVisualStyleBackColor = true;
            // 
            // groupBox1
            // 
            this.groupBox1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox1.Controls.Add(this.radio_man);
            this.groupBox1.Controls.Add(this.radio_wman);
            this.groupBox1.Font = new System.Drawing.Font("LBC", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(10, 167);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.groupBox1.Size = new System.Drawing.Size(310, 40);
            this.groupBox1.TabIndex = 89;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "الجنس";
            // 
            // radio_man
            // 
            this.radio_man.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.radio_man.AutoSize = true;
            this.radio_man.Font = new System.Drawing.Font("LBC", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radio_man.Location = new System.Drawing.Point(186, 9);
            this.radio_man.Name = "radio_man";
            this.radio_man.Size = new System.Drawing.Size(48, 24);
            this.radio_man.TabIndex = 12;
            this.radio_man.TabStop = true;
            this.radio_man.Text = "ذكر";
            this.radio_man.UseVisualStyleBackColor = true;
            // 
            // radio_wman
            // 
            this.radio_wman.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.radio_wman.AutoSize = true;
            this.radio_wman.Font = new System.Drawing.Font("LBC", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radio_wman.Location = new System.Drawing.Point(79, 9);
            this.radio_wman.Name = "radio_wman";
            this.radio_wman.Size = new System.Drawing.Size(52, 24);
            this.radio_wman.TabIndex = 11;
            this.radio_wman.TabStop = true;
            this.radio_wman.Text = "انثي";
            this.radio_wman.UseVisualStyleBackColor = true;
            // 
            // com_clas
            // 
            this.com_clas.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.com_clas.DataBindings.Add(new System.Windows.Forms.Binding("SelectedValue", this.classBindingSource, "clasID", true));
            this.com_clas.DataSource = this.classBindingSource;
            this.com_clas.DisplayMember = "ClassName";
            this.com_clas.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.com_clas.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.com_clas.FormattingEnabled = true;
            this.com_clas.Location = new System.Drawing.Point(64, 352);
            this.com_clas.Name = "com_clas";
            this.com_clas.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.com_clas.Size = new System.Drawing.Size(175, 21);
            this.com_clas.TabIndex = 88;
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
            // combo_gansya
            // 
            this.combo_gansya.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.combo_gansya.DataSource = this.nationalitieBindingSource;
            this.combo_gansya.DisplayMember = "NationalityName";
            this.combo_gansya.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.combo_gansya.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.combo_gansya.FormattingEnabled = true;
            this.combo_gansya.Location = new System.Drawing.Point(64, 322);
            this.combo_gansya.Name = "combo_gansya";
            this.combo_gansya.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.combo_gansya.Size = new System.Drawing.Size(175, 21);
            this.combo_gansya.TabIndex = 88;
            this.combo_gansya.ValueMember = "NationalityID";
            // 
            // nationalitieBindingSource
            // 
            this.nationalitieBindingSource.DataMember = "Nationalitie";
            this.nationalitieBindingSource.DataSource = this.schoolSystemDataSet5;
            // 
            // schoolSystemDataSet5
            // 
            this.schoolSystemDataSet5.DataSetName = "SchoolSystemDataSet5";
            this.schoolSystemDataSet5.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // btn_gan
            // 
            this.btn_gan.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btn_gan.AutoSize = true;
            this.btn_gan.ImageOptions.SvgImage = ((DevExpress.Utils.Svg.SvgImage)(resources.GetObject("btn_gan.ImageOptions.SvgImage")));
            this.btn_gan.Location = new System.Drawing.Point(20, 317);
            this.btn_gan.Name = "btn_gan";
            this.btn_gan.PaintStyle = DevExpress.XtraEditors.Controls.PaintStyles.Light;
            this.btn_gan.Size = new System.Drawing.Size(38, 36);
            this.btn_gan.TabIndex = 87;
            this.btn_gan.Click += new System.EventHandler(this.btn_gan_Click_1);
            // 
            // date_dip
            // 
            this.date_dip.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.date_dip.Font = new System.Drawing.Font("LBC", 10.5F);
            this.date_dip.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.date_dip.Location = new System.Drawing.Point(143, 210);
            this.date_dip.Name = "date_dip";
            this.date_dip.Size = new System.Drawing.Size(96, 25);
            this.date_dip.TabIndex = 84;
            // 
            // txtlkab
            // 
            this.txtlkab.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txtlkab.BackColor = System.Drawing.Color.White;
            this.txtlkab.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtlkab.FocusedLineColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.txtlkab.Font = new System.Drawing.Font("LBC", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtlkab.LineColor = System.Drawing.Color.Gainsboro;
            this.txtlkab.Location = new System.Drawing.Point(5, 59);
            this.txtlkab.Name = "txtlkab";
            this.txtlkab.PasswordChar = '\0';
            this.txtlkab.SelectedText = "";
            this.txtlkab.Size = new System.Drawing.Size(87, 31);
            this.txtlkab.TabIndex = 82;
            this.txtlkab.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txt_nadad
            // 
            this.txt_nadad.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txt_nadad.BackColor = System.Drawing.Color.White;
            this.txt_nadad.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt_nadad.FocusedLineColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.txt_nadad.Font = new System.Drawing.Font("LBC", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_nadad.LineColor = System.Drawing.Color.Gainsboro;
            this.txt_nadad.Location = new System.Drawing.Point(5, 14);
            this.txt_nadad.Name = "txt_nadad";
            this.txt_nadad.PasswordChar = '\0';
            this.txt_nadad.SelectedText = "";
            this.txt_nadad.Size = new System.Drawing.Size(87, 31);
            this.txt_nadad.TabIndex = 81;
            this.txt_nadad.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txt_mam
            // 
            this.txt_mam.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txt_mam.BackColor = System.Drawing.Color.White;
            this.txt_mam.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt_mam.FocusedLineColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.txt_mam.Font = new System.Drawing.Font("LBC", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_mam.LineColor = System.Drawing.Color.Gainsboro;
            this.txt_mam.Location = new System.Drawing.Point(6, 99);
            this.txt_mam.Name = "txt_mam";
            this.txt_mam.PasswordChar = '\0';
            this.txt_mam.SelectedText = "";
            this.txt_mam.Size = new System.Drawing.Size(200, 31);
            this.txt_mam.TabIndex = 80;
            this.txt_mam.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txt_mahal
            // 
            this.txt_mahal.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txt_mahal.BackColor = System.Drawing.Color.White;
            this.txt_mahal.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt_mahal.FocusedLineColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.txt_mahal.Font = new System.Drawing.Font("LBC", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_mahal.LineColor = System.Drawing.Color.Gainsboro;
            this.txt_mahal.Location = new System.Drawing.Point(88, 284);
            this.txt_mahal.Name = "txt_mahal";
            this.txt_mahal.PasswordChar = '\0';
            this.txt_mahal.SelectedText = "";
            this.txt_mahal.Size = new System.Drawing.Size(147, 31);
            this.txt_mahal.TabIndex = 79;
            this.txt_mahal.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txt_makan
            // 
            this.txt_makan.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txt_makan.BackColor = System.Drawing.Color.White;
            this.txt_makan.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt_makan.FocusedLineColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.txt_makan.Font = new System.Drawing.Font("LBC", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_makan.LineColor = System.Drawing.Color.Gainsboro;
            this.txt_makan.Location = new System.Drawing.Point(88, 246);
            this.txt_makan.Name = "txt_makan";
            this.txt_makan.PasswordChar = '\0';
            this.txt_makan.SelectedText = "";
            this.txt_makan.Size = new System.Drawing.Size(147, 31);
            this.txt_makan.TabIndex = 78;
            this.txt_makan.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txt_nID
            // 
            this.txt_nID.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txt_nID.BackColor = System.Drawing.Color.White;
            this.txt_nID.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt_nID.FocusedLineColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.txt_nID.Font = new System.Drawing.Font("LBC", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_nID.LineColor = System.Drawing.Color.Gainsboro;
            this.txt_nID.Location = new System.Drawing.Point(10, 135);
            this.txt_nID.Name = "txt_nID";
            this.txt_nID.PasswordChar = '\0';
            this.txt_nID.SelectedText = "";
            this.txt_nID.Size = new System.Drawing.Size(219, 31);
            this.txt_nID.TabIndex = 83;
            this.txt_nID.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txt_jad
            // 
            this.txt_jad.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txt_jad.BackColor = System.Drawing.Color.White;
            this.txt_jad.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt_jad.FocusedLineColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.txt_jad.Font = new System.Drawing.Font("LBC", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_jad.LineColor = System.Drawing.Color.Gainsboro;
            this.txt_jad.Location = new System.Drawing.Point(164, 59);
            this.txt_jad.Name = "txt_jad";
            this.txt_jad.PasswordChar = '\0';
            this.txt_jad.SelectedText = "";
            this.txt_jad.Size = new System.Drawing.Size(89, 31);
            this.txt_jad.TabIndex = 77;
            this.txt_jad.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txt_1name
            // 
            this.txt_1name.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txt_1name.BackColor = System.Drawing.Color.White;
            this.txt_1name.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt_1name.FocusedLineColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.txt_1name.Font = new System.Drawing.Font("LBC", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_1name.LineColor = System.Drawing.Color.Gainsboro;
            this.txt_1name.Location = new System.Drawing.Point(164, 14);
            this.txt_1name.Name = "txt_1name";
            this.txt_1name.PasswordChar = '\0';
            this.txt_1name.SelectedText = "";
            this.txt_1name.Size = new System.Drawing.Size(89, 31);
            this.txt_1name.TabIndex = 76;
            this.txt_1name.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label3
            // 
            this.label3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("LBC", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(245, 349);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(42, 20);
            this.label3.TabIndex = 65;
            this.label3.Text = "الصف";
            // 
            // label2
            // 
            this.label2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("LBC", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(245, 319);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(55, 20);
            this.label2.TabIndex = 65;
            this.label2.Text = "الجنسية";
            // 
            // label8
            // 
            this.label8.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("LBC", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(212, 104);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(108, 20);
            this.label8.TabIndex = 74;
            this.label8.Text = "اسم الام (الثلاثي)";
            // 
            // label10
            // 
            this.label10.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("LBC", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(243, 284);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(77, 20);
            this.label10.TabIndex = 73;
            this.label10.Text = "محل الإقامة";
            // 
            // label11
            // 
            this.label11.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("LBC", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.Location = new System.Drawing.Point(249, 210);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(77, 20);
            this.label11.TabIndex = 71;
            this.label11.Text = "تاريخ الميلاد";
            // 
            // label9
            // 
            this.label9.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("LBC", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(245, 246);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(78, 20);
            this.label9.TabIndex = 70;
            this.label9.Text = "مكان الميلاد";
            // 
            // label7
            // 
            this.label7.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("LBC", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(235, 141);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(86, 20);
            this.label7.TabIndex = 69;
            this.label7.Text = "الرقم الوطني";
            // 
            // label6
            // 
            this.label6.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("LBC", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(98, 62);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(43, 20);
            this.label6.TabIndex = 68;
            this.label6.Text = "الكنية";
            // 
            // label5
            // 
            this.label5.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("LBC", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(258, 62);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(61, 20);
            this.label5.TabIndex = 67;
            this.label5.Text = "اسم الجد";
            // 
            // label4
            // 
            this.label4.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("LBC", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(92, 19);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(61, 20);
            this.label4.TabIndex = 75;
            this.label4.Text = "اسم الاب";
            // 
            // label1
            // 
            this.label1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("LBC", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(253, 19);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(77, 20);
            this.label1.TabIndex = 66;
            this.label1.Text = "اسم الطالب";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.BlanchedAlmond;
            this.panel1.Controls.Add(this.gunaGradientButton5);
            this.panel1.Controls.Add(this.gunaGradientButton4);
            this.panel1.Controls.Add(this.btn_edit);
            this.panel1.Controls.Add(this.btn_add);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel1.Location = new System.Drawing.Point(0, 420);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(983, 62);
            this.panel1.TabIndex = 4;
            // 
            // gunaGradientButton5
            // 
            this.gunaGradientButton5.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.gunaGradientButton5.AnimationHoverSpeed = 0.07F;
            this.gunaGradientButton5.AnimationSpeed = 0.03F;
            this.gunaGradientButton5.BaseColor1 = System.Drawing.Color.Wheat;
            this.gunaGradientButton5.BaseColor2 = System.Drawing.Color.Khaki;
            this.gunaGradientButton5.BorderColor = System.Drawing.Color.Transparent;
            this.gunaGradientButton5.DialogResult = System.Windows.Forms.DialogResult.None;
            this.gunaGradientButton5.FocusedColor = System.Drawing.Color.Empty;
            this.gunaGradientButton5.Font = new System.Drawing.Font("LBC", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gunaGradientButton5.ForeColor = System.Drawing.Color.Black;
            this.gunaGradientButton5.Image = null;
            this.gunaGradientButton5.ImageSize = new System.Drawing.Size(20, 20);
            this.gunaGradientButton5.Location = new System.Drawing.Point(545, 8);
            this.gunaGradientButton5.Name = "gunaGradientButton5";
            this.gunaGradientButton5.OnHoverBaseColor1 = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            this.gunaGradientButton5.OnHoverBaseColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.gunaGradientButton5.OnHoverBorderColor = System.Drawing.Color.Black;
            this.gunaGradientButton5.OnHoverForeColor = System.Drawing.Color.White;
            this.gunaGradientButton5.OnHoverImage = null;
            this.gunaGradientButton5.OnPressedColor = System.Drawing.Color.Black;
            this.gunaGradientButton5.Size = new System.Drawing.Size(100, 42);
            this.gunaGradientButton5.TabIndex = 1;
            this.gunaGradientButton5.Text = "تحديث";
            this.gunaGradientButton5.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.gunaGradientButton5.Click += new System.EventHandler(this.gunaGradientButton5_Click);
            // 
            // gunaGradientButton4
            // 
            this.gunaGradientButton4.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.gunaGradientButton4.AnimationHoverSpeed = 0.07F;
            this.gunaGradientButton4.AnimationSpeed = 0.03F;
            this.gunaGradientButton4.BaseColor1 = System.Drawing.Color.OrangeRed;
            this.gunaGradientButton4.BaseColor2 = System.Drawing.Color.OrangeRed;
            this.gunaGradientButton4.BorderColor = System.Drawing.Color.Transparent;
            this.gunaGradientButton4.DialogResult = System.Windows.Forms.DialogResult.None;
            this.gunaGradientButton4.FocusedColor = System.Drawing.Color.Empty;
            this.gunaGradientButton4.Font = new System.Drawing.Font("LBC", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gunaGradientButton4.ForeColor = System.Drawing.Color.Black;
            this.gunaGradientButton4.Image = null;
            this.gunaGradientButton4.ImageSize = new System.Drawing.Size(20, 20);
            this.gunaGradientButton4.Location = new System.Drawing.Point(651, 8);
            this.gunaGradientButton4.Name = "gunaGradientButton4";
            this.gunaGradientButton4.OnHoverBaseColor1 = System.Drawing.Color.Red;
            this.gunaGradientButton4.OnHoverBaseColor2 = System.Drawing.Color.Red;
            this.gunaGradientButton4.OnHoverBorderColor = System.Drawing.Color.Black;
            this.gunaGradientButton4.OnHoverForeColor = System.Drawing.Color.White;
            this.gunaGradientButton4.OnHoverImage = null;
            this.gunaGradientButton4.OnPressedColor = System.Drawing.Color.Black;
            this.gunaGradientButton4.Size = new System.Drawing.Size(100, 42);
            this.gunaGradientButton4.TabIndex = 1;
            this.gunaGradientButton4.Text = "حذف";
            this.gunaGradientButton4.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.gunaGradientButton4.Click += new System.EventHandler(this.gunaGradientButton4_Click);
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
            this.btn_edit.Location = new System.Drawing.Point(757, 8);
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
            this.btn_add.Location = new System.Drawing.Point(863, 8);
            this.btn_add.Name = "btn_add";
            this.btn_add.OnHoverBaseColor1 = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.btn_add.OnHoverBaseColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.btn_add.OnHoverBorderColor = System.Drawing.Color.Black;
            this.btn_add.OnHoverForeColor = System.Drawing.Color.White;
            this.btn_add.OnHoverImage = null;
            this.btn_add.OnPressedColor = System.Drawing.Color.Black;
            this.btn_add.Size = new System.Drawing.Size(100, 42);
            this.btn_add.TabIndex = 1;
            this.btn_add.Text = "تسجيل";
            this.btn_add.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.btn_add.Click += new System.EventHandler(this.btn_add_Click);
            // 
            // nationalitieTableAdapter
            // 
            this.nationalitieTableAdapter.ClearBeforeFill = true;
            // 
            // classTableAdapter
            // 
            this.classTableAdapter.ClearBeforeFill = true;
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
            this.colClass.Visible = true;
            this.colClass.VisibleIndex = 11;
            this.colClass.Width = 79;
            // 
            // FRM_Students
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(983, 482);
            this.Controls.Add(this.pan_cl);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FRM_Students";
            this.Text = "FRM_Students";
            this.Activated += new System.EventHandler(this.FRM_Students_Activated);
            this.Load += new System.EventHandler(this.FRM_Students_Load);
            this.pan_cl.ResumeLayout(false);
            this.panel3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridControl1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.classBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.schoolSystemDataSet14)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nationalitieBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.schoolSystemDataSet5)).EndInit();
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        public System.Windows.Forms.Panel pan_cl;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.RadioButton radio_man;
        private System.Windows.Forms.RadioButton radio_wman;
        public System.Windows.Forms.ComboBox combo_gansya;
        private DevExpress.XtraEditors.SimpleButton btn_gan;
        private System.Windows.Forms.DateTimePicker date_dip;
        private Guna.UI.WinForms.GunaLineTextBox txtlkab;
        private Guna.UI.WinForms.GunaLineTextBox txt_nadad;
        private Guna.UI.WinForms.GunaLineTextBox txt_mam;
        private Guna.UI.WinForms.GunaLineTextBox txt_mahal;
        private Guna.UI.WinForms.GunaLineTextBox txt_makan;
        private Guna.UI.WinForms.GunaLineTextBox txt_nID;
        private Guna.UI.WinForms.GunaLineTextBox txt_jad;
        private Guna.UI.WinForms.GunaLineTextBox txt_1name;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel1;
        private Guna.UI.WinForms.GunaGradientButton gunaGradientButton5;
        private Guna.UI.WinForms.GunaGradientButton gunaGradientButton4;
        private Guna.UI.WinForms.GunaGradientButton btn_edit;
        private Guna.UI.WinForms.GunaGradientButton btn_add;
        private System.Windows.Forms.Panel panel3;
        private DevExpress.XtraGrid.GridControl gridControl1;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView1;
        private DevExpress.XtraGrid.Columns.GridColumn colFirstName;
        private DevExpress.XtraGrid.Columns.GridColumn colFatherName;
        private DevExpress.XtraGrid.Columns.GridColumn colLastName;
        private DevExpress.XtraGrid.Columns.GridColumn colSurname;
        private DevExpress.XtraGrid.Columns.GridColumn colMotherName;
        private DevExpress.XtraGrid.Columns.GridColumn colNationalID;
        private DevExpress.XtraGrid.Columns.GridColumn colGender;
        private DevExpress.XtraGrid.Columns.GridColumn colDateOfBirth;
        private DevExpress.XtraGrid.Columns.GridColumn colPlaceOfBirth;
        private DevExpress.XtraGrid.Columns.GridColumn colNationality1;
        private SchoolSystemDataSet5 schoolSystemDataSet5;
        private System.Windows.Forms.BindingSource nationalitieBindingSource;
        private SchoolSystemDataSet5TableAdapters.NationalitieTableAdapter nationalitieTableAdapter;
        public System.Windows.Forms.ComboBox com_clas;
        private System.Windows.Forms.Label label3;
        private SchoolSystemDataSet14 schoolSystemDataSet14;
        private System.Windows.Forms.BindingSource classBindingSource;
        private SchoolSystemDataSet14TableAdapters.ClassTableAdapter classTableAdapter;
        private DevExpress.XtraGrid.Columns.GridColumn colclasID;
        private DevExpress.XtraGrid.Columns.GridColumn RegistrationDate;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.RadioButton stet_montsb;
        private System.Windows.Forms.RadioButton stet_ndam;
        private System.Windows.Forms.RadioButton stat_montkl;
        private DevExpress.XtraGrid.Columns.GridColumn colStu_stats;
        private DevExpress.XtraGrid.Columns.GridColumn colClass;
    }
}