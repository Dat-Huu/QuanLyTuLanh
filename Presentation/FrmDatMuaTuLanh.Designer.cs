namespace Presentation
{
    partial class FrmDatMuaTuLanh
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
            dgvDanhSachTu = new System.Windows.Forms.DataGridView();
            btnTimKiem = new System.Windows.Forms.Button();
            txtTimKiem = new System.Windows.Forms.TextBox();
            btnMua = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)dgvDanhSachTu).BeginInit();
            SuspendLayout();
            // 
            // dgvDanhSachTu
            // 
            dgvDanhSachTu.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDanhSachTu.Location = new System.Drawing.Point(43, 104);
            dgvDanhSachTu.Name = "dgvDanhSachTu";
            dgvDanhSachTu.RowHeadersWidth = 51;
            dgvDanhSachTu.Size = new System.Drawing.Size(801, 392);
            dgvDanhSachTu.TabIndex = 5;
            dgvDanhSachTu.CellContentClick += dvgDanhSachTu_CellContentClick;
            // 
            // btnTimKiem
            // 
            btnTimKiem.Location = new System.Drawing.Point(534, 41);
            btnTimKiem.Name = "btnTimKiem";
            btnTimKiem.Size = new System.Drawing.Size(150, 29);
            btnTimKiem.TabIndex = 4;
            btnTimKiem.Text = "Tìm kiếm";
            btnTimKiem.UseVisualStyleBackColor = true;
            btnTimKiem.Click += btnTimKiem_Click;
            // 
            // txtTimKiem
            // 
            txtTimKiem.Location = new System.Drawing.Point(130, 41);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.Size = new System.Drawing.Size(369, 27);
            txtTimKiem.TabIndex = 3;
            txtTimKiem.Text = "Nhập tủ lạnh cần tìm...";
            // 
            // btnMua
            // 
            btnMua.Location = new System.Drawing.Point(380, 516);
            btnMua.Name = "btnMua";
            btnMua.Size = new System.Drawing.Size(94, 29);
            btnMua.TabIndex = 6;
            btnMua.Text = "Mua ngay";
            btnMua.UseVisualStyleBackColor = true;
            btnMua.Click += btnMua_Click;
            // 
            // FrmDatMuaTuLanh
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(908, 557);
            Controls.Add(btnMua);
            Controls.Add(dgvDanhSachTu);
            Controls.Add(btnTimKiem);
            Controls.Add(txtTimKiem);
            Name = "FrmDatMuaTuLanh";
            Text = "FrmDatMuaTuLanh";
            Load += FrmDatMuaTuLanh_Load;
            ((System.ComponentModel.ISupportInitialize)dgvDanhSachTu).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.DataGridView dgvDanhSachTu;
        private System.Windows.Forms.Button btnTimKiem;
        private System.Windows.Forms.TextBox txtTimKiem;
        private System.Windows.Forms.Button btnMua;
    }
}