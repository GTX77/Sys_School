
namespace Sys_School
{
    partial class Setting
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
            this.pan_cl = new System.Windows.Forms.Panel();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label1 = new System.Windows.Forms.Label();
            this.btn_restore = new Guna.UI.WinForms.GunaGradientButton();
            this.btn_backup = new Guna.UI.WinForms.GunaGradientButton();
            this.pn_progress = new DevExpress.XtraWaitForm.ProgressPanel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.label6 = new System.Windows.Forms.Label();
            this.txt_db = new System.Windows.Forms.TextBox();
            this.btn_edit_DB = new Guna.UI.WinForms.GunaGradientButton();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btn_add = new Guna.UI.WinForms.GunaGradientButton();
            this.pan_cl.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // pan_cl
            // 
            this.pan_cl.Controls.Add(this.groupBox1);
            this.pan_cl.Controls.Add(this.pn_progress);
            this.pan_cl.Controls.Add(this.panel2);
            this.pan_cl.Controls.Add(this.panel1);
            this.pan_cl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pan_cl.Location = new System.Drawing.Point(0, 0);
            this.pan_cl.Name = "pan_cl";
            this.pan_cl.Size = new System.Drawing.Size(800, 450);
            this.pan_cl.TabIndex = 0;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.btn_restore);
            this.groupBox1.Controls.Add(this.btn_backup);
            this.groupBox1.Font = new System.Drawing.Font("LBC", 9.749999F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(386, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.groupBox1.Size = new System.Drawing.Size(402, 146);
            this.groupBox1.TabIndex = 6;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "قاعدة البينات";
            // 
            // label1
            // 
            this.label1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("LBC", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Red;
            this.label1.Location = new System.Drawing.Point(105, 21);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(194, 21);
            this.label1.TabIndex = 1;
            this.label1.Text = "يجب تشغيل البرنامج كمسؤول";
            // 
            // btn_restore
            // 
            this.btn_restore.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btn_restore.AnimationHoverSpeed = 0.07F;
            this.btn_restore.AnimationSpeed = 0.03F;
            this.btn_restore.BackColor = System.Drawing.SystemColors.ControlDark;
            this.btn_restore.BaseColor1 = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btn_restore.BaseColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btn_restore.BorderColor = System.Drawing.Color.Transparent;
            this.btn_restore.DialogResult = System.Windows.Forms.DialogResult.None;
            this.btn_restore.FocusedColor = System.Drawing.Color.Empty;
            this.btn_restore.Font = new System.Drawing.Font("LBC", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_restore.ForeColor = System.Drawing.Color.Black;
            this.btn_restore.Image = null;
            this.btn_restore.ImageSize = new System.Drawing.Size(20, 20);
            this.btn_restore.Location = new System.Drawing.Point(17, 62);
            this.btn_restore.Name = "btn_restore";
            this.btn_restore.OnHoverBaseColor1 = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btn_restore.OnHoverBaseColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btn_restore.OnHoverBorderColor = System.Drawing.Color.Black;
            this.btn_restore.OnHoverForeColor = System.Drawing.Color.White;
            this.btn_restore.OnHoverImage = null;
            this.btn_restore.OnPressedColor = System.Drawing.Color.Black;
            this.btn_restore.Size = new System.Drawing.Size(162, 42);
            this.btn_restore.TabIndex = 1;
            this.btn_restore.Text = "إستعادة نسخة احتياطية";
            this.btn_restore.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.btn_restore.Click += new System.EventHandler(this.btn_restore_Click);
            // 
            // btn_backup
            // 
            this.btn_backup.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btn_backup.AnimationHoverSpeed = 0.07F;
            this.btn_backup.AnimationSpeed = 0.03F;
            this.btn_backup.BackColor = System.Drawing.SystemColors.ControlDark;
            this.btn_backup.BaseColor1 = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btn_backup.BaseColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btn_backup.BorderColor = System.Drawing.Color.Transparent;
            this.btn_backup.DialogResult = System.Windows.Forms.DialogResult.None;
            this.btn_backup.FocusedColor = System.Drawing.Color.Empty;
            this.btn_backup.Font = new System.Drawing.Font("LBC", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_backup.ForeColor = System.Drawing.Color.Black;
            this.btn_backup.Image = null;
            this.btn_backup.ImageSize = new System.Drawing.Size(20, 20);
            this.btn_backup.Location = new System.Drawing.Point(234, 62);
            this.btn_backup.Name = "btn_backup";
            this.btn_backup.OnHoverBaseColor1 = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btn_backup.OnHoverBaseColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btn_backup.OnHoverBorderColor = System.Drawing.Color.Black;
            this.btn_backup.OnHoverForeColor = System.Drawing.Color.White;
            this.btn_backup.OnHoverImage = null;
            this.btn_backup.OnPressedColor = System.Drawing.Color.Black;
            this.btn_backup.Size = new System.Drawing.Size(162, 42);
            this.btn_backup.TabIndex = 1;
            this.btn_backup.Text = "إنشاء نسخة احتياطية";
            this.btn_backup.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.btn_backup.Click += new System.EventHandler(this.gunaGradientButton2_Click);
            // 
            // pn_progress
            // 
            this.pn_progress.Appearance.BackColor = System.Drawing.Color.White;
            this.pn_progress.Appearance.Options.UseBackColor = true;
            this.pn_progress.Caption = "الرجاء الانتظار";
            this.pn_progress.Description = "نحتاج بعض الوقت لاتمام عملية النسخ الاحتياطي";
            this.pn_progress.Location = new System.Drawing.Point(278, 164);
            this.pn_progress.Name = "pn_progress";
            this.pn_progress.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.pn_progress.Size = new System.Drawing.Size(264, 66);
            this.pn_progress.TabIndex = 2;
            this.pn_progress.Visible = false;
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.label6);
            this.panel2.Controls.Add(this.txt_db);
            this.panel2.Controls.Add(this.btn_edit_DB);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel2.Location = new System.Drawing.Point(0, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(380, 388);
            this.panel2.TabIndex = 5;
            // 
            // label6
            // 
            this.label6.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("LBC", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(12, 25);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(352, 31);
            this.label6.TabIndex = 1;
            this.label6.Text = "تعديل سيرفر الاتصال بقاعدة البيانات";
            // 
            // txt_db
            // 
            this.txt_db.Font = new System.Drawing.Font("LBC", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_db.ForeColor = System.Drawing.SystemColors.ButtonShadow;
            this.txt_db.Location = new System.Drawing.Point(86, 136);
            this.txt_db.Multiline = true;
            this.txt_db.Name = "txt_db";
            this.txt_db.Size = new System.Drawing.Size(261, 43);
            this.txt_db.TabIndex = 0;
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
            this.btn_edit_DB.Location = new System.Drawing.Point(93, 217);
            this.btn_edit_DB.Name = "btn_edit_DB";
            this.btn_edit_DB.OnHoverBaseColor1 = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btn_edit_DB.OnHoverBaseColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btn_edit_DB.OnHoverBorderColor = System.Drawing.Color.Black;
            this.btn_edit_DB.OnHoverForeColor = System.Drawing.Color.White;
            this.btn_edit_DB.OnHoverImage = null;
            this.btn_edit_DB.OnPressedColor = System.Drawing.Color.Black;
            this.btn_edit_DB.Size = new System.Drawing.Size(231, 59);
            this.btn_edit_DB.TabIndex = 1;
            this.btn_edit_DB.Text = "تعديل سيرفر الاتصال";
            this.btn_edit_DB.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.btn_edit_DB.Click += new System.EventHandler(this.btn_edit_DB_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Bisque;
            this.panel1.Controls.Add(this.btn_add);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel1.Location = new System.Drawing.Point(0, 388);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(800, 62);
            this.panel1.TabIndex = 4;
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
            this.btn_add.Location = new System.Drawing.Point(581, 6);
            this.btn_add.Name = "btn_add";
            this.btn_add.OnHoverBaseColor1 = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.btn_add.OnHoverBaseColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.btn_add.OnHoverBorderColor = System.Drawing.Color.Black;
            this.btn_add.OnHoverForeColor = System.Drawing.Color.White;
            this.btn_add.OnHoverImage = null;
            this.btn_add.OnPressedColor = System.Drawing.Color.Black;
            this.btn_add.Size = new System.Drawing.Size(207, 42);
            this.btn_add.TabIndex = 1;
            this.btn_add.Text = "إضافة بيانات المدرسة";
            this.btn_add.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.btn_add.Click += new System.EventHandler(this.btn_add_Click);
            // 
            // Setting
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.pan_cl);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Setting";
            this.Text = "Setting";
            this.pan_cl.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Panel panel1;
        private Guna.UI.WinForms.GunaGradientButton btn_edit_DB;
        private Guna.UI.WinForms.GunaGradientButton btn_add;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.TextBox txt_db;
        private Guna.UI.WinForms.GunaGradientButton btn_backup;
        private System.Windows.Forms.Label label6;
        public System.Windows.Forms.Panel pan_cl;
        private DevExpress.XtraWaitForm.ProgressPanel pn_progress;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label1;
        private Guna.UI.WinForms.GunaGradientButton btn_restore;
    }
}