namespace CustomOTP
{
    partial class Form1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.label1 = new System.Windows.Forms.Label();
            this.lbl_OTP = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.btn_Spoofinfo = new System.Windows.Forms.Button();
            this.txt_CustomOTP = new System.Windows.Forms.TextBox();
            this.txt_OTPpass = new System.Windows.Forms.TextBox();
            this.chk_CustomOTP = new System.Windows.Forms.CheckBox();
            this.label3 = new System.Windows.Forms.Label();
            this.tmr_Main = new System.Windows.Forms.Timer(this.components);
            this.btn_StartStop = new System.Windows.Forms.Button();
            this.btn_CopyOTP = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.ForeColor = System.Drawing.SystemColors.ControlText;
            this.label1.Location = new System.Drawing.Point(9, 32);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(66, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "OTP Kodu  :";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // lbl_OTP
            // 
            this.lbl_OTP.AutoSize = true;
            this.lbl_OTP.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lbl_OTP.ForeColor = System.Drawing.Color.Red;
            this.lbl_OTP.Location = new System.Drawing.Point(76, 30);
            this.lbl_OTP.Name = "lbl_OTP";
            this.lbl_OTP.Size = new System.Drawing.Size(62, 18);
            this.lbl_OTP.TabIndex = 0;
            this.lbl_OTP.Text = "000000";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(10, 8);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(61, 13);
            this.label2.TabIndex = 0;
            this.label2.Text = "OTP Pass :";
            this.label2.Click += new System.EventHandler(this.label1_Click);
            // 
            // btn_Spoofinfo
            // 
            this.btn_Spoofinfo.BackColor = System.Drawing.Color.Firebrick;
            this.btn_Spoofinfo.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn_Spoofinfo.Font = new System.Drawing.Font("Palatino Linotype", 8.25F);
            this.btn_Spoofinfo.Location = new System.Drawing.Point(11, 67);
            this.btn_Spoofinfo.Name = "btn_Spoofinfo";
            this.btn_Spoofinfo.Size = new System.Drawing.Size(125, 21);
            this.btn_Spoofinfo.TabIndex = 1;
            this.btn_Spoofinfo.Text = "Spoofinfo.txt Seç";
            this.btn_Spoofinfo.UseVisualStyleBackColor = false;
            this.btn_Spoofinfo.Click += new System.EventHandler(this.button1_Click);
            // 
            // txt_CustomOTP
            // 
            this.txt_CustomOTP.BackColor = System.Drawing.Color.DarkGray;
            this.txt_CustomOTP.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txt_CustomOTP.ForeColor = System.Drawing.Color.Yellow;
            this.txt_CustomOTP.Location = new System.Drawing.Point(6, 131);
            this.txt_CustomOTP.Name = "txt_CustomOTP";
            this.txt_CustomOTP.ReadOnly = true;
            this.txt_CustomOTP.Size = new System.Drawing.Size(102, 13);
            this.txt_CustomOTP.TabIndex = 2;
            // 
            // txt_OTPpass
            // 
            this.txt_OTPpass.BackColor = System.Drawing.Color.DimGray;
            this.txt_OTPpass.ForeColor = System.Drawing.Color.Gold;
            this.txt_OTPpass.Location = new System.Drawing.Point(77, 6);
            this.txt_OTPpass.Name = "txt_OTPpass";
            this.txt_OTPpass.Size = new System.Drawing.Size(65, 20);
            this.txt_OTPpass.TabIndex = 2;
            this.txt_OTPpass.TextChanged += new System.EventHandler(this.txt_OTPpass_TextChanged);
            // 
            // chk_CustomOTP
            // 
            this.chk_CustomOTP.AutoSize = true;
            this.chk_CustomOTP.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.chk_CustomOTP.Location = new System.Drawing.Point(12, 50);
            this.chk_CustomOTP.Name = "chk_CustomOTP";
            this.chk_CustomOTP.Size = new System.Drawing.Size(114, 17);
            this.chk_CustomOTP.TabIndex = 3;
            this.chk_CustomOTP.Text = "Custon OTP Kullan";
            this.chk_CustomOTP.UseVisualStyleBackColor = true;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Palatino Linotype", 6F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label3.ForeColor = System.Drawing.Color.Blue;
            this.label3.Location = new System.Drawing.Point(10, 88);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(89, 11);
            this.label3.TabIndex = 4;
            this.label3.Text = "Powered by DarkLooN";
            // 
            // tmr_Main
            // 
            this.tmr_Main.Interval = 1000;
            this.tmr_Main.Tick += new System.EventHandler(this.tmr_Main_Tick);
            // 
            // btn_StartStop
            // 
            this.btn_StartStop.BackColor = System.Drawing.Color.DodgerBlue;
            this.btn_StartStop.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn_StartStop.Font = new System.Drawing.Font("Palatino Linotype", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btn_StartStop.Location = new System.Drawing.Point(144, 3);
            this.btn_StartStop.Name = "btn_StartStop";
            this.btn_StartStop.Size = new System.Drawing.Size(62, 22);
            this.btn_StartStop.TabIndex = 5;
            this.btn_StartStop.Text = "OTP Getir";
            this.btn_StartStop.UseVisualStyleBackColor = false;
            this.btn_StartStop.Click += new System.EventHandler(this.btn_StartStop_Click);
            // 
            // btn_CopyOTP
            // 
            this.btn_CopyOTP.BackColor = System.Drawing.Color.Firebrick;
            this.btn_CopyOTP.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn_CopyOTP.Font = new System.Drawing.Font("Palatino Linotype", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btn_CopyOTP.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btn_CopyOTP.Location = new System.Drawing.Point(144, 31);
            this.btn_CopyOTP.Name = "btn_CopyOTP";
            this.btn_CopyOTP.Size = new System.Drawing.Size(62, 18);
            this.btn_CopyOTP.TabIndex = 57;
            this.btn_CopyOTP.Text = "KOPYALA";
            this.btn_CopyOTP.UseVisualStyleBackColor = false;
            this.btn_CopyOTP.Click += new System.EventHandler(this.btn_CopyOTP_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.DimGray;
            this.ClientSize = new System.Drawing.Size(208, 102);
            this.Controls.Add(this.btn_CopyOTP);
            this.Controls.Add(this.btn_StartStop);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.chk_CustomOTP);
            this.Controls.Add(this.txt_OTPpass);
            this.Controls.Add(this.txt_CustomOTP);
            this.Controls.Add(this.btn_Spoofinfo);
            this.Controls.Add(this.lbl_OTP);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Custom OTP";
            this.TopMost = true;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form1_FormClosing);
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.Form1_FormClosed);
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lbl_OTP;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btn_Spoofinfo;
        private System.Windows.Forms.TextBox txt_CustomOTP;
        private System.Windows.Forms.TextBox txt_OTPpass;
        private System.Windows.Forms.CheckBox chk_CustomOTP;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Timer tmr_Main;
        private System.Windows.Forms.Button btn_StartStop;
        private System.Windows.Forms.Button btn_CopyOTP;
    }
}

