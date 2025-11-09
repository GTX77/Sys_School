
namespace Sys_School
{
    partial class FRM_Login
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FRM_Login));
            this.pan_cl = new System.Windows.Forms.Panel();
            this.panel3 = new System.Windows.Forms.Panel();
            this.label6 = new System.Windows.Forms.Label();
            this.txt_db = new System.Windows.Forms.TextBox();
            this.btn_edit_DB = new Guna.UI.WinForms.GunaGradientButton();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.userBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.schoolSystemDataSet13 = new Sys_School.SchoolSystemDataSet13();
            this.pictureEdit1 = new DevExpress.XtraEditors.PictureEdit();
            this.panel2 = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.btn_out = new DevExpress.XtraEditors.SimpleButton();
            this.btn_login = new DevExpress.XtraEditors.SimpleButton();
            this.panel1 = new System.Windows.Forms.Panel();
            this.labelControl2 = new DevExpress.XtraEditors.LabelControl();
            this.label3 = new System.Windows.Forms.Label();
            this.txt_pass = new Bunifu.Framework.UI.BunifuMetroTextbox();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.userTableAdapter = new Sys_School.SchoolSystemDataSet13TableAdapters.UserTableAdapter();
            this.pan_cl.SuspendLayout();
            this.panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.userBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.schoolSystemDataSet13)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureEdit1.Properties)).BeginInit();
            this.panel2.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // pan_cl
            // 
            this.pan_cl.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.pan_cl.Controls.Add(this.panel3);
            this.pan_cl.Controls.Add(this.comboBox1);
            this.pan_cl.Controls.Add(this.pictureEdit1);
            this.pan_cl.Controls.Add(this.panel2);
            this.pan_cl.Controls.Add(this.label5);
            this.pan_cl.Controls.Add(this.label4);
            this.pan_cl.Controls.Add(this.btn_out);
            this.pan_cl.Controls.Add(this.btn_login);
            this.pan_cl.Controls.Add(this.panel1);
            this.pan_cl.Controls.Add(this.txt_pass);
            this.pan_cl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pan_cl.Location = new System.Drawing.Point(0, 0);
            this.pan_cl.Margin = new System.Windows.Forms.Padding(6);
            this.pan_cl.Name = "pan_cl";
            this.pan_cl.Size = new System.Drawing.Size(487, 443);
            this.pan_cl.TabIndex = 0;
            this.pan_cl.Paint += new System.Windows.Forms.PaintEventHandler(this.pan_cl_Paint);
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.label6);
            this.panel3.Controls.Add(this.txt_db);
            this.panel3.Controls.Add(this.btn_edit_DB);
            this.panel3.Location = new System.Drawing.Point(490, 32);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(384, 367);
            this.panel3.TabIndex = 11;
            // 
            // label6
            // 
            this.label6.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("LBC", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(18, 61);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(352, 31);
            this.label6.TabIndex = 3;
            this.label6.Text = "تعديل سيرفر الاتصال بقاعدة البيانات";
            // 
            // txt_db
            // 
            this.txt_db.Font = new System.Drawing.Font("LBC", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_db.ForeColor = System.Drawing.SystemColors.ButtonShadow;
            this.txt_db.Location = new System.Drawing.Point(65, 121);
            this.txt_db.Multiline = true;
            this.txt_db.Name = "txt_db";
            this.txt_db.Size = new System.Drawing.Size(261, 43);
            this.txt_db.TabIndex = 2;
            this.txt_db.Text = ".\\SQLEXPRESS";
            // 
            // btn_edit_DB
            // 
            this.btn_edit_DB.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btn_edit_DB.AnimationHoverSpeed = 0.07F;
            this.btn_edit_DB.AnimationSpeed = 0.03F;
            this.btn_edit_DB.BaseColor1 = System.Drawing.Color.Moccasin;
            this.btn_edit_DB.BaseColor2 = System.Drawing.Color.LimeGreen;
            this.btn_edit_DB.BorderColor = System.Drawing.Color.Transparent;
            this.btn_edit_DB.DialogResult = System.Windows.Forms.DialogResult.None;
            this.btn_edit_DB.FocusedColor = System.Drawing.Color.Empty;
            this.btn_edit_DB.Font = new System.Drawing.Font("LBC", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_edit_DB.ForeColor = System.Drawing.Color.Black;
            this.btn_edit_DB.Image = null;
            this.btn_edit_DB.ImageSize = new System.Drawing.Size(20, 20);
            this.btn_edit_DB.Location = new System.Drawing.Point(85, 211);
            this.btn_edit_DB.Name = "btn_edit_DB";
            this.btn_edit_DB.OnHoverBaseColor1 = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btn_edit_DB.OnHoverBaseColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btn_edit_DB.OnHoverBorderColor = System.Drawing.Color.Black;
            this.btn_edit_DB.OnHoverForeColor = System.Drawing.Color.White;
            this.btn_edit_DB.OnHoverImage = null;
            this.btn_edit_DB.OnPressedColor = System.Drawing.Color.Black;
            this.btn_edit_DB.Size = new System.Drawing.Size(231, 59);
            this.btn_edit_DB.TabIndex = 4;
            this.btn_edit_DB.Text = "تعديل سيرفر الاتصال";
            this.btn_edit_DB.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // comboBox1
            // 
            this.comboBox1.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.comboBox1.DataSource = this.userBindingSource;
            this.comboBox1.DisplayMember = "Username";
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Location = new System.Drawing.Point(58, 235);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.comboBox1.Size = new System.Drawing.Size(296, 33);
            this.comboBox1.TabIndex = 9;
            this.comboBox1.ValueMember = "UserID";
            // 
            // userBindingSource
            // 
            this.userBindingSource.DataMember = "User";
            this.userBindingSource.DataSource = this.schoolSystemDataSet13;
            // 
            // schoolSystemDataSet13
            // 
            this.schoolSystemDataSet13.DataSetName = "SchoolSystemDataSet13";
            this.schoolSystemDataSet13.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // pictureEdit1
            // 
            this.pictureEdit1.EditValue = ((object)(resources.GetObject("pictureEdit1.EditValue")));
            this.pictureEdit1.Location = new System.Drawing.Point(91, 38);
            this.pictureEdit1.Name = "pictureEdit1";
            this.pictureEdit1.Properties.Appearance.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.pictureEdit1.Properties.Appearance.Options.UseBackColor = true;
            this.pictureEdit1.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.pictureEdit1.Properties.ShowCameraMenuItem = DevExpress.XtraEditors.Controls.CameraMenuItemVisibility.Auto;
            this.pictureEdit1.Properties.SizeMode = DevExpress.XtraEditors.Controls.PictureSizeMode.Zoom;
            this.pictureEdit1.Size = new System.Drawing.Size(294, 188);
            this.pictureEdit1.TabIndex = 8;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.SystemColors.GrayText;
            this.panel2.Controls.Add(this.label2);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel2.Location = new System.Drawing.Point(0, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(487, 32);
            this.panel2.TabIndex = 7;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("LBC", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.label2.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label2.Location = new System.Drawing.Point(179, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(173, 27);
            this.label2.TabIndex = 5;
            this.label2.Text = "الدخول الي النظام";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(360, 283);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(95, 25);
            this.label5.TabIndex = 4;
            this.label5.Text = "كلمة المرور";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(360, 234);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(124, 25);
            this.label4.TabIndex = 4;
            this.label4.Text = "اسم المستخدم";
            // 
            // btn_out
            // 
            this.btn_out.Appearance.BackColor = DevExpress.LookAndFeel.DXSkinColors.FillColors.Danger;
            this.btn_out.Appearance.Font = new System.Drawing.Font("LBC", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_out.Appearance.Options.UseBackColor = true;
            this.btn_out.Appearance.Options.UseFont = true;
            this.btn_out.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btn_out.ImageOptions.Image")));
            this.btn_out.Location = new System.Drawing.Point(89, 353);
            this.btn_out.Name = "btn_out";
            this.btn_out.Size = new System.Drawing.Size(118, 40);
            this.btn_out.TabIndex = 5;
            this.btn_out.Text = "خروج";
            this.btn_out.Click += new System.EventHandler(this.btn_out_Click);
            // 
            // btn_login
            // 
            this.btn_login.Appearance.BackColor = DevExpress.LookAndFeel.DXSkinColors.FillColors.Success;
            this.btn_login.Appearance.Font = new System.Drawing.Font("LBC", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_login.Appearance.Options.UseBackColor = true;
            this.btn_login.Appearance.Options.UseFont = true;
            this.btn_login.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btn_login.ImageOptions.Image")));
            this.btn_login.Location = new System.Drawing.Point(269, 353);
            this.btn_login.Name = "btn_login";
            this.btn_login.Size = new System.Drawing.Size(116, 40);
            this.btn_login.TabIndex = 5;
            this.btn_login.Text = "دخول";
            this.btn_login.Click += new System.EventHandler(this.btn_login_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.panel1.Controls.Add(this.labelControl2);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel1.Location = new System.Drawing.Point(0, 405);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(487, 38);
            this.panel1.TabIndex = 2;
            // 
            // labelControl2
            // 
            this.labelControl2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.labelControl2.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.labelControl2.ImageOptions.SvgImage = ((DevExpress.Utils.Svg.SvgImage)(resources.GetObject("labelControl2.ImageOptions.SvgImage")));
            this.labelControl2.LineLocation = DevExpress.XtraEditors.LineLocation.Center;
            this.labelControl2.LineVisible = true;
            this.labelControl2.Location = new System.Drawing.Point(-9, 3);
            this.labelControl2.Name = "labelControl2";
            this.labelControl2.Size = new System.Drawing.Size(48, 33);
            this.labelControl2.TabIndex = 5;
            // 
            // label3
            // 
            this.label3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.label3.AutoSize = true;
            this.label3.ForeColor = System.Drawing.SystemColors.AppWorkspace;
            this.label3.Location = new System.Drawing.Point(45, 7);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(78, 25);
            this.label3.TabIndex = 4;
            this.label3.Text = "000000";
            // 
            // txt_pass
            // 
            this.txt_pass.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.txt_pass.BorderColorFocused = System.Drawing.Color.OliveDrab;
            this.txt_pass.BorderColorIdle = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.txt_pass.BorderColorMouseHover = System.Drawing.Color.Green;
            this.txt_pass.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_pass.BorderThickness = 3;
            this.txt_pass.characterCasing = System.Windows.Forms.CharacterCasing.Normal;
            this.txt_pass.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt_pass.Font = new System.Drawing.Font("LBC", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_pass.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.txt_pass.isPassword = true;
            this.txt_pass.Location = new System.Drawing.Point(58, 279);
            this.txt_pass.Margin = new System.Windows.Forms.Padding(5, 5, 5, 5);
            this.txt_pass.MaxLength = 32767;
            this.txt_pass.Name = "txt_pass";
            this.txt_pass.Size = new System.Drawing.Size(294, 38);
            this.txt_pass.TabIndex = 1;
            this.txt_pass.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // timer1
            // 
            this.timer1.Enabled = true;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // userTableAdapter
            // 
            this.userTableAdapter.ClearBeforeFill = true;
            // 
            // FRM_Login
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(487, 443);
            this.Controls.Add(this.pan_cl);
            this.Font = new System.Drawing.Font("LBC", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(6);
            this.Name = "FRM_Login";
            this.Text = "FRM_Login";
            this.Load += new System.EventHandler(this.FRM_Login_Load);
            this.pan_cl.ResumeLayout(false);
            this.pan_cl.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.userBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.schoolSystemDataSet13)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureEdit1.Properties)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private DevExpress.XtraEditors.SimpleButton btn_out;
        private DevExpress.XtraEditors.SimpleButton btn_login;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label3;
        private Bunifu.Framework.UI.BunifuMetroTextbox txt_pass;
        private System.Windows.Forms.Timer timer1;
        private DevExpress.XtraEditors.LabelControl labelControl2;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label label2;
        private DevExpress.XtraEditors.PictureEdit pictureEdit1;
        public System.Windows.Forms.Panel pan_cl;
        public System.Windows.Forms.ComboBox comboBox1;
        private SchoolSystemDataSet13 schoolSystemDataSet13;
        private System.Windows.Forms.BindingSource userBindingSource;
        private SchoolSystemDataSet13TableAdapters.UserTableAdapter userTableAdapter;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txt_db;
        private Guna.UI.WinForms.GunaGradientButton btn_edit_DB;
    }
}