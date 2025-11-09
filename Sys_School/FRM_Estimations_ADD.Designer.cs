
namespace Sys_School
{
    partial class FRM_Estimations_ADD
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FRM_Estimations_ADD));
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.txt_munic = new Bunifu.Framework.UI.BunifuMaterialTextbox();
            this.btn_out = new DevExpress.XtraEditors.SimpleButton();
            this.btn_login = new DevExpress.XtraEditors.SimpleButton();
            this.bunifuDragControl1 = new Bunifu.Framework.UI.BunifuDragControl(this.components);
            this.gunaLabel1 = new Guna.UI.WinForms.GunaLabel();
            this.simpleButton2 = new DevExpress.XtraEditors.SimpleButton();
            this.simpleButton1 = new DevExpress.XtraEditors.SimpleButton();
            this.gridControl1 = new DevExpress.XtraGrid.GridControl();
            this.gridView1 = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colMunicipalityID = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colMunicipalityName = new DevExpress.XtraGrid.Columns.GridColumn();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridControl1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.gridControl1);
            this.panel1.Controls.Add(this.simpleButton2);
            this.panel1.Controls.Add(this.simpleButton1);
            this.panel1.Controls.Add(this.gunaLabel1);
            this.panel1.Controls.Add(this.panel2);
            this.panel1.Controls.Add(this.txt_munic);
            this.panel1.Controls.Add(this.btn_login);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(554, 405);
            this.panel1.TabIndex = 1;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.panel2.Controls.Add(this.label1);
            this.panel2.Controls.Add(this.btn_out);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel2.Location = new System.Drawing.Point(0, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(554, 41);
            this.panel2.TabIndex = 10;
            // 
            // label1
            // 
            this.label1.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("LBC", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.label1.Location = new System.Drawing.Point(195, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(123, 27);
            this.label1.TabIndex = 9;
            this.label1.Text = "إضافة البلدية";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // txt_munic
            // 
            this.txt_munic.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.None;
            this.txt_munic.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.None;
            this.txt_munic.characterCasing = System.Windows.Forms.CharacterCasing.Normal;
            this.txt_munic.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt_munic.Font = new System.Drawing.Font("LBC", 9.749999F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_munic.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.txt_munic.HintForeColor = System.Drawing.Color.Empty;
            this.txt_munic.HintText = "";
            this.txt_munic.isPassword = false;
            this.txt_munic.LineFocusedColor = System.Drawing.Color.Teal;
            this.txt_munic.LineIdleColor = System.Drawing.Color.Gray;
            this.txt_munic.LineMouseHoverColor = System.Drawing.Color.Teal;
            this.txt_munic.LineThickness = 3;
            this.txt_munic.Location = new System.Drawing.Point(31, 48);
            this.txt_munic.Margin = new System.Windows.Forms.Padding(4);
            this.txt_munic.MaxLength = 32767;
            this.txt_munic.Name = "txt_munic";
            this.txt_munic.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txt_munic.Size = new System.Drawing.Size(336, 38);
            this.txt_munic.TabIndex = 8;
            this.txt_munic.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            // 
            // btn_out
            // 
            this.btn_out.Appearance.BackColor = DevExpress.LookAndFeel.DXSkinColors.FillColors.Danger;
            this.btn_out.Appearance.Font = new System.Drawing.Font("LBC", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_out.Appearance.Options.UseBackColor = true;
            this.btn_out.Appearance.Options.UseFont = true;
            this.btn_out.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btn_out.ImageOptions.Image")));
            this.btn_out.Location = new System.Drawing.Point(3, 1);
            this.btn_out.Name = "btn_out";
            this.btn_out.PaintStyle = DevExpress.XtraEditors.Controls.PaintStyles.Light;
            this.btn_out.Size = new System.Drawing.Size(40, 40);
            this.btn_out.TabIndex = 6;
            this.btn_out.Click += new System.EventHandler(this.btn_out_Click);
            // 
            // btn_login
            // 
            this.btn_login.Appearance.BackColor = DevExpress.LookAndFeel.DXSkinColors.FillColors.Success;
            this.btn_login.Appearance.Font = new System.Drawing.Font("LBC", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_login.Appearance.Options.UseBackColor = true;
            this.btn_login.Appearance.Options.UseFont = true;
            this.btn_login.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btn_login.ImageOptions.Image")));
            this.btn_login.Location = new System.Drawing.Point(445, 353);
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
            // gunaLabel1
            // 
            this.gunaLabel1.AutoSize = true;
            this.gunaLabel1.Font = new System.Drawing.Font("LBC", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gunaLabel1.Location = new System.Drawing.Point(387, 65);
            this.gunaLabel1.Name = "gunaLabel1";
            this.gunaLabel1.Size = new System.Drawing.Size(50, 21);
            this.gunaLabel1.TabIndex = 12;
            this.gunaLabel1.Text = "البلدية";
            // 
            // simpleButton2
            // 
            this.simpleButton2.Appearance.BackColor = DevExpress.LookAndFeel.DXSkinColors.FillColors.Danger;
            this.simpleButton2.Appearance.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.simpleButton2.Appearance.Options.UseBackColor = true;
            this.simpleButton2.Appearance.Options.UseFont = true;
            this.simpleButton2.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("simpleButton2.ImageOptions.Image")));
            this.simpleButton2.Location = new System.Drawing.Point(237, 353);
            this.simpleButton2.Name = "simpleButton2";
            this.simpleButton2.Size = new System.Drawing.Size(97, 40);
            this.simpleButton2.TabIndex = 13;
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
            this.simpleButton1.Location = new System.Drawing.Point(340, 353);
            this.simpleButton1.Name = "simpleButton1";
            this.simpleButton1.Size = new System.Drawing.Size(97, 40);
            this.simpleButton1.TabIndex = 14;
            this.simpleButton1.Text = "تعديل";
            this.simpleButton1.Click += new System.EventHandler(this.simpleButton1_Click);
            // 
            // gridControl1
            // 
            this.gridControl1.DataSource = typeof(Sys_School.Municipalitie);
            this.gridControl1.Location = new System.Drawing.Point(3, 96);
            this.gridControl1.MainView = this.gridView1;
            this.gridControl1.Name = "gridControl1";
            this.gridControl1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.gridControl1.Size = new System.Drawing.Size(548, 251);
            this.gridControl1.TabIndex = 15;
            this.gridControl1.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gridView1});
            this.gridControl1.DoubleClick += new System.EventHandler(this.gridControl1_DoubleClick);
            // 
            // gridView1
            // 
            this.gridView1.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colMunicipalityID,
            this.colMunicipalityName});
            this.gridView1.GridControl = this.gridControl1;
            this.gridView1.Name = "gridView1";
            // 
            // colMunicipalityID
            // 
            this.colMunicipalityID.AppearanceCell.Font = new System.Drawing.Font("LBC", 9F);
            this.colMunicipalityID.AppearanceCell.Options.UseFont = true;
            this.colMunicipalityID.Caption = "رقم البلدية";
            this.colMunicipalityID.FieldName = "MunicipalityID";
            this.colMunicipalityID.Name = "colMunicipalityID";
            this.colMunicipalityID.OptionsColumn.AllowEdit = false;
            this.colMunicipalityID.OptionsColumn.AllowFocus = false;
            this.colMunicipalityID.OptionsFilter.AllowAutoFilter = false;
            this.colMunicipalityID.OptionsFilter.AllowFilter = false;
            this.colMunicipalityID.Visible = true;
            this.colMunicipalityID.VisibleIndex = 0;
            this.colMunicipalityID.Width = 112;
            // 
            // colMunicipalityName
            // 
            this.colMunicipalityName.AppearanceCell.Font = new System.Drawing.Font("LBC", 9F);
            this.colMunicipalityName.AppearanceCell.Options.UseFont = true;
            this.colMunicipalityName.AppearanceHeader.Font = new System.Drawing.Font("LBC", 9F);
            this.colMunicipalityName.AppearanceHeader.Options.UseFont = true;
            this.colMunicipalityName.Caption = "اسم البلدية";
            this.colMunicipalityName.FieldName = "MunicipalityName";
            this.colMunicipalityName.Name = "colMunicipalityName";
            this.colMunicipalityName.OptionsColumn.AllowEdit = false;
            this.colMunicipalityName.OptionsColumn.AllowFocus = false;
            this.colMunicipalityName.OptionsFilter.AllowAutoFilter = false;
            this.colMunicipalityName.OptionsFilter.AllowFilter = false;
            this.colMunicipalityName.Visible = true;
            this.colMunicipalityName.VisibleIndex = 1;
            this.colMunicipalityName.Width = 1503;
            // 
            // FRM_Estimations_ADD
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(554, 405);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FRM_Estimations_ADD";
            this.Text = "FRM_Estimations_ADD";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridControl1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label label1;
        private Bunifu.Framework.UI.BunifuMaterialTextbox txt_munic;
        private DevExpress.XtraEditors.SimpleButton btn_out;
        private DevExpress.XtraEditors.SimpleButton btn_login;
        private Bunifu.Framework.UI.BunifuDragControl bunifuDragControl1;
        private Guna.UI.WinForms.GunaLabel gunaLabel1;
        private DevExpress.XtraEditors.SimpleButton simpleButton2;
        private DevExpress.XtraEditors.SimpleButton simpleButton1;
        private DevExpress.XtraGrid.GridControl gridControl1;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView1;
        private DevExpress.XtraGrid.Columns.GridColumn colMunicipalityID;
        private DevExpress.XtraGrid.Columns.GridColumn colMunicipalityName;
    }
}