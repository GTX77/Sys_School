
namespace Sys_School
{
    partial class FRM___Gender_ADD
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FRM___Gender_ADD));
            this.panel1 = new System.Windows.Forms.Panel();
            this.gridControl1 = new DevExpress.XtraGrid.GridControl();
            this.gridView1 = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colNationalityID = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colNationalityName = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gunaLabel1 = new Guna.UI.WinForms.GunaLabel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.btn_out = new DevExpress.XtraEditors.SimpleButton();
            this.txt_nati = new Bunifu.Framework.UI.BunifuMaterialTextbox();
            this.simpleButton2 = new DevExpress.XtraEditors.SimpleButton();
            this.simpleButton1 = new DevExpress.XtraEditors.SimpleButton();
            this.btn_login = new DevExpress.XtraEditors.SimpleButton();
            this.bunifuDragControl1 = new Bunifu.Framework.UI.BunifuDragControl(this.components);
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridControl1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).BeginInit();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.gridControl1);
            this.panel1.Controls.Add(this.gunaLabel1);
            this.panel1.Controls.Add(this.panel2);
            this.panel1.Controls.Add(this.txt_nati);
            this.panel1.Controls.Add(this.simpleButton2);
            this.panel1.Controls.Add(this.simpleButton1);
            this.panel1.Controls.Add(this.btn_login);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(529, 385);
            this.panel1.TabIndex = 0;
            // 
            // gridControl1
            // 
            this.gridControl1.DataSource = typeof(Sys_School.Nationalitie);
            this.gridControl1.Location = new System.Drawing.Point(3, 85);
            this.gridControl1.MainView = this.gridView1;
            this.gridControl1.Name = "gridControl1";
            this.gridControl1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.gridControl1.Size = new System.Drawing.Size(523, 251);
            this.gridControl1.TabIndex = 12;
            this.gridControl1.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gridView1});
            this.gridControl1.DoubleClick += new System.EventHandler(this.gridControl1_DoubleClick);
            // 
            // gridView1
            // 
            this.gridView1.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colNationalityID,
            this.colNationalityName});
            this.gridView1.GridControl = this.gridControl1;
            this.gridView1.Name = "gridView1";
            // 
            // colNationalityID
            // 
            this.colNationalityID.AppearanceCell.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.colNationalityID.AppearanceCell.Options.UseFont = true;
            this.colNationalityID.AppearanceHeader.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.colNationalityID.AppearanceHeader.Options.UseFont = true;
            this.colNationalityID.Caption = "رقم الجنسية";
            this.colNationalityID.FieldName = "NationalityID";
            this.colNationalityID.Name = "colNationalityID";
            this.colNationalityID.OptionsColumn.AllowEdit = false;
            this.colNationalityID.OptionsColumn.AllowFocus = false;
            this.colNationalityID.OptionsFilter.AllowAutoFilter = false;
            this.colNationalityID.OptionsFilter.AllowFilter = false;
            this.colNationalityID.Visible = true;
            this.colNationalityID.VisibleIndex = 0;
            this.colNationalityID.Width = 106;
            // 
            // colNationalityName
            // 
            this.colNationalityName.AppearanceCell.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.colNationalityName.AppearanceCell.Options.UseFont = true;
            this.colNationalityName.AppearanceHeader.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.colNationalityName.AppearanceHeader.Options.UseFont = true;
            this.colNationalityName.Caption = "الجنسية";
            this.colNationalityName.FieldName = "NationalityName";
            this.colNationalityName.Name = "colNationalityName";
            this.colNationalityName.OptionsColumn.AllowEdit = false;
            this.colNationalityName.OptionsColumn.AllowFocus = false;
            this.colNationalityName.OptionsFilter.AllowAutoFilter = false;
            this.colNationalityName.OptionsFilter.AllowFilter = false;
            this.colNationalityName.Visible = true;
            this.colNationalityName.VisibleIndex = 1;
            this.colNationalityName.Width = 579;
            // 
            // gunaLabel1
            // 
            this.gunaLabel1.AutoSize = true;
            this.gunaLabel1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.gunaLabel1.Location = new System.Drawing.Point(385, 61);
            this.gunaLabel1.Name = "gunaLabel1";
            this.gunaLabel1.Size = new System.Drawing.Size(48, 20);
            this.gunaLabel1.TabIndex = 11;
            this.gunaLabel1.Text = "الجنسية";
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.panel2.Controls.Add(this.label1);
            this.panel2.Controls.Add(this.btn_out);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel2.Location = new System.Drawing.Point(0, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(529, 41);
            this.panel2.TabIndex = 10;
            // 
            // label1
            // 
            this.label1.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.label1.Location = new System.Drawing.Point(196, 5);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(112, 25);
            this.label1.TabIndex = 9;
            this.label1.Text = "اضافة الجنسية";
            // 
            // btn_out
            // 
            this.btn_out.Appearance.BackColor = DevExpress.LookAndFeel.DXSkinColors.FillColors.Danger;
            this.btn_out.Appearance.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_out.Appearance.Options.UseBackColor = true;
            this.btn_out.Appearance.Options.UseFont = true;
            this.btn_out.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btn_out.ImageOptions.Image")));
            this.btn_out.Location = new System.Drawing.Point(3, 0);
            this.btn_out.Name = "btn_out";
            this.btn_out.PaintStyle = DevExpress.XtraEditors.Controls.PaintStyles.Light;
            this.btn_out.Size = new System.Drawing.Size(37, 40);
            this.btn_out.TabIndex = 6;
            this.btn_out.Click += new System.EventHandler(this.btn_out_Click);
            // 
            // txt_nati
            // 
            this.txt_nati.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.None;
            this.txt_nati.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.None;
            this.txt_nati.characterCasing = System.Windows.Forms.CharacterCasing.Normal;
            this.txt_nati.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt_nati.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.749999F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_nati.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.txt_nati.HintForeColor = System.Drawing.Color.Empty;
            this.txt_nati.HintText = "";
            this.txt_nati.isPassword = false;
            this.txt_nati.LineFocusedColor = System.Drawing.Color.Teal;
            this.txt_nati.LineIdleColor = System.Drawing.Color.Gray;
            this.txt_nati.LineMouseHoverColor = System.Drawing.Color.Teal;
            this.txt_nati.LineThickness = 3;
            this.txt_nati.Location = new System.Drawing.Point(39, 48);
            this.txt_nati.Margin = new System.Windows.Forms.Padding(4);
            this.txt_nati.MaxLength = 32767;
            this.txt_nati.Name = "txt_nati";
            this.txt_nati.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txt_nati.Size = new System.Drawing.Size(339, 30);
            this.txt_nati.TabIndex = 8;
            this.txt_nati.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            // 
            // simpleButton2
            // 
            this.simpleButton2.Appearance.BackColor = DevExpress.LookAndFeel.DXSkinColors.FillColors.Danger;
            this.simpleButton2.Appearance.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.simpleButton2.Appearance.Options.UseBackColor = true;
            this.simpleButton2.Appearance.Options.UseFont = true;
            this.simpleButton2.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("simpleButton2.ImageOptions.Image")));
            this.simpleButton2.Location = new System.Drawing.Point(214, 342);
            this.simpleButton2.Name = "simpleButton2";
            this.simpleButton2.Size = new System.Drawing.Size(97, 40);
            this.simpleButton2.TabIndex = 6;
            this.simpleButton2.Text = "حذف";
            this.simpleButton2.Click += new System.EventHandler(this.simpleButton2_Click);
            // 
            // simpleButton1
            // 
            this.simpleButton1.Appearance.BackColor = DevExpress.LookAndFeel.DXSkinColors.FillColors.Warning;
            this.simpleButton1.Appearance.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.simpleButton1.Appearance.Options.UseBackColor = true;
            this.simpleButton1.Appearance.Options.UseFont = true;
            this.simpleButton1.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("simpleButton1.ImageOptions.Image")));
            this.simpleButton1.Location = new System.Drawing.Point(317, 342);
            this.simpleButton1.Name = "simpleButton1";
            this.simpleButton1.Size = new System.Drawing.Size(97, 40);
            this.simpleButton1.TabIndex = 7;
            this.simpleButton1.Text = "تعديل";
            this.simpleButton1.Click += new System.EventHandler(this.simpleButton1_Click);
            // 
            // btn_login
            // 
            this.btn_login.Appearance.BackColor = DevExpress.LookAndFeel.DXSkinColors.FillColors.Success;
            this.btn_login.Appearance.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_login.Appearance.Options.UseBackColor = true;
            this.btn_login.Appearance.Options.UseFont = true;
            this.btn_login.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btn_login.ImageOptions.Image")));
            this.btn_login.Location = new System.Drawing.Point(420, 342);
            this.btn_login.Name = "btn_login";
            this.btn_login.Size = new System.Drawing.Size(97, 40);
            this.btn_login.TabIndex = 7;
            this.btn_login.Text = "إضافة";
            this.btn_login.Click += new System.EventHandler(this.btn_login_Click);
            // 
            // bunifuDragControl1
            // 
            this.bunifuDragControl1.Fixed = true;
            this.bunifuDragControl1.Horizontal = true;
            this.bunifuDragControl1.TargetControl = this.panel2;
            this.bunifuDragControl1.Vertical = true;
            // 
            // FRM___Gender_ADD
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(529, 385);
            this.Controls.Add(this.panel1);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "FRM___Gender_ADD";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FRM___Gender_ADD";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridControl1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label label1;
        private Bunifu.Framework.UI.BunifuMaterialTextbox txt_nati;
        private DevExpress.XtraEditors.SimpleButton btn_out;
        private DevExpress.XtraEditors.SimpleButton btn_login;
        private Bunifu.Framework.UI.BunifuDragControl bunifuDragControl1;
        private Guna.UI.WinForms.GunaLabel gunaLabel1;
        private DevExpress.XtraGrid.GridControl gridControl1;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView1;
        private DevExpress.XtraEditors.SimpleButton simpleButton2;
        private DevExpress.XtraEditors.SimpleButton simpleButton1;
        private DevExpress.XtraGrid.Columns.GridColumn colNationalityID;
        private DevExpress.XtraGrid.Columns.GridColumn colNationalityName;
    }
}