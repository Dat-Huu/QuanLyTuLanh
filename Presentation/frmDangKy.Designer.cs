namespace Presentation
{
    partial class frmDangKy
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
            label1 = new System.Windows.Forms.Label();
            label2 = new System.Windows.Forms.Label();
            label3 = new System.Windows.Forms.Label();
            label4 = new System.Windows.Forms.Label();
            label5 = new System.Windows.Forms.Label();
            txtTenDN = new System.Windows.Forms.TextBox();
            txtHoVaTen = new System.Windows.Forms.TextBox();
            txtSDT = new System.Windows.Forms.TextBox();
            txtDiaChi = new System.Windows.Forms.TextBox();
            txtMK = new System.Windows.Forms.TextBox();
            btnDK = new System.Windows.Forms.Button();
            label6 = new System.Windows.Forms.Label();
            linkLabel1 = new System.Windows.Forms.LinkLabel();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new System.Drawing.Point(28, 40);
            label1.Name = "label1";
            label1.Size = new System.Drawing.Size(107, 20);
            label1.TabIndex = 0;
            label1.Text = "Tên đăng nhập";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new System.Drawing.Point(28, 102);
            label2.Name = "label2";
            label2.Size = new System.Drawing.Size(73, 20);
            label2.TabIndex = 1;
            label2.Text = "Họ và tên";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new System.Drawing.Point(28, 166);
            label3.Name = "label3";
            label3.Size = new System.Drawing.Size(97, 20);
            label3.TabIndex = 2;
            label3.Text = "Số điện thoại";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new System.Drawing.Point(28, 236);
            label4.Name = "label4";
            label4.Size = new System.Drawing.Size(55, 20);
            label4.TabIndex = 3;
            label4.Text = "Địa chỉ";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new System.Drawing.Point(28, 306);
            label5.Name = "label5";
            label5.Size = new System.Drawing.Size(70, 20);
            label5.TabIndex = 4;
            label5.Text = "Mật khẩu";
            // 
            // txtTenDN
            // 
            txtTenDN.Location = new System.Drawing.Point(155, 37);
            txtTenDN.Name = "txtTenDN";
            txtTenDN.Size = new System.Drawing.Size(528, 27);
            txtTenDN.TabIndex = 5;
            // 
            // txtHoVaTen
            // 
            txtHoVaTen.Location = new System.Drawing.Point(155, 102);
            txtHoVaTen.Name = "txtHoVaTen";
            txtHoVaTen.Size = new System.Drawing.Size(528, 27);
            txtHoVaTen.TabIndex = 6;
            // 
            // txtSDT
            // 
            txtSDT.Location = new System.Drawing.Point(155, 166);
            txtSDT.Name = "txtSDT";
            txtSDT.Size = new System.Drawing.Size(528, 27);
            txtSDT.TabIndex = 7;
            // 
            // txtDiaChi
            // 
            txtDiaChi.Location = new System.Drawing.Point(155, 236);
            txtDiaChi.Name = "txtDiaChi";
            txtDiaChi.Size = new System.Drawing.Size(528, 27);
            txtDiaChi.TabIndex = 8;
            // 
            // txtMK
            // 
            txtMK.Location = new System.Drawing.Point(155, 303);
            txtMK.Name = "txtMK";
            txtMK.PasswordChar = '*';
            txtMK.Size = new System.Drawing.Size(528, 27);
            txtMK.TabIndex = 9;
            // 
            // btnDK
            // 
            btnDK.Location = new System.Drawing.Point(314, 369);
            btnDK.Name = "btnDK";
            btnDK.Size = new System.Drawing.Size(157, 29);
            btnDK.TabIndex = 10;
            btnDK.Text = "Đăng ký tài khoản";
            btnDK.UseVisualStyleBackColor = true;
            btnDK.Click += btnDK_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new System.Drawing.Point(269, 412);
            label6.Name = "label6";
            label6.Size = new System.Drawing.Size(120, 20);
            label6.TabIndex = 11;
            label6.Text = "Đã có tài khoản?";
            // 
            // linkLabel1
            // 
            linkLabel1.AutoSize = true;
            linkLabel1.Location = new System.Drawing.Point(398, 412);
            linkLabel1.Name = "linkLabel1";
            linkLabel1.Size = new System.Drawing.Size(177, 20);
            linkLabel1.TabIndex = 12;
            linkLabel1.TabStop = true;
            linkLabel1.Text = "Quay lại trang đăng nhập";
            linkLabel1.LinkClicked += linkLabel1_LinkClicked;
            // 
            // frmDangKy
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(800, 450);
            Controls.Add(linkLabel1);
            Controls.Add(label6);
            Controls.Add(btnDK);
            Controls.Add(txtMK);
            Controls.Add(txtDiaChi);
            Controls.Add(txtSDT);
            Controls.Add(txtHoVaTen);
            Controls.Add(txtTenDN);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "frmDangKy";
            Text = "frmDangKy";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtTenDN;
        private System.Windows.Forms.TextBox txtHoVaTen;
        private System.Windows.Forms.TextBox txtSDT;
        private System.Windows.Forms.TextBox txtDiaChi;
        private System.Windows.Forms.TextBox txtMK;
        private System.Windows.Forms.Button btnDK;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.LinkLabel linkLabel1;
    }
}