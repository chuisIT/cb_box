namespace cb_box
{
    partial class ThemKhoa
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
            label1 = new Label();
            label2 = new Label();
            txtMaKhoa = new TextBox();
            txtTenKhoa = new TextBox();
            btnLuu = new Button();
            btnHuy = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(48, 41);
            label1.Name = "label1";
            label1.Size = new Size(128, 40);
            label1.TabIndex = 0;
            label1.Text = "Mã khoa";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(48, 131);
            label2.Name = "label2";
            label2.Size = new Size(130, 40);
            label2.TabIndex = 1;
            label2.Text = "Tên khoa";
            // 
            // txtMaKhoa
            // 
            txtMaKhoa.Location = new Point(285, 44);
            txtMaKhoa.Name = "txtMaKhoa";
            txtMaKhoa.Size = new Size(316, 39);
            txtMaKhoa.TabIndex = 2;
            txtMaKhoa.TextChanged += textBox1_TextChanged;
            // 
            // txtTenKhoa
            // 
            txtTenKhoa.Location = new Point(285, 131);
            txtTenKhoa.Name = "txtTenKhoa";
            txtTenKhoa.Size = new Size(316, 39);
            txtTenKhoa.TabIndex = 3;
            // 
            // btnLuu
            // 
            btnLuu.Font = new Font("Segoe UI", 10.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnLuu.Location = new Point(97, 223);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(150, 57);
            btnLuu.TabIndex = 4;
            btnLuu.Text = "Lưu";
            btnLuu.UseVisualStyleBackColor = true;
            btnLuu.Click += btnLuu_Click;
            // 
            // btnHuy
            // 
            btnHuy.Font = new Font("Segoe UI", 10.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnHuy.Location = new Point(403, 223);
            btnHuy.Name = "btnHuy";
            btnHuy.Size = new Size(150, 57);
            btnHuy.TabIndex = 5;
            btnHuy.Text = "Hủy";
            btnHuy.UseVisualStyleBackColor = true;
            btnHuy.Click += btnHuy_Click;
            // 
            // ThemKhoa
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(664, 342);
            Controls.Add(btnHuy);
            Controls.Add(btnLuu);
            Controls.Add(txtTenKhoa);
            Controls.Add(txtMaKhoa);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "ThemKhoa";
            Text = "ThemKhoa";
            Load += ThemKhoa_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox txtMaKhoa;
        private TextBox txtTenKhoa;
        private Button btnLuu;
        private Button btnHuy;
    }
}