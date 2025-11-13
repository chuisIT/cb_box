namespace cb_box
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            label1 = new Label();
            cboKhoa = new ComboBox();
            btnThemKhoa = new Button();
            dgSinhVien = new DataGridView();
            menuStrip1 = new MenuStrip();
            mnChucnang = new ToolStripMenuItem();
            mnChucNang_ThemKhoa = new ToolStripMenuItem();
            mnChucNang_Thoat = new ToolStripMenuItem();
            mnLienHe = new ToolStripMenuItem();
            mnLienHe_VeToi = new ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)dgSinhVien).BeginInit();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.OliveDrab;
            label1.Location = new Point(52, 60);
            label1.Name = "label1";
            label1.Size = new Size(176, 36);
            label1.TabIndex = 0;
            label1.Text = "Chọn khoa:";
            // 
            // cboKhoa
            // 
            cboKhoa.FormattingEnabled = true;
            cboKhoa.Location = new Point(272, 56);
            cboKhoa.Name = "cboKhoa";
            cboKhoa.Size = new Size(242, 40);
            cboKhoa.TabIndex = 1;
            cboKhoa.SelectedIndexChanged += cboKhoa_SelectedIndexChanged;
            // 
            // btnThemKhoa
            // 
            btnThemKhoa.BackColor = Color.LightPink;
            btnThemKhoa.Font = new Font("Verdana", 10.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnThemKhoa.ForeColor = Color.White;
            btnThemKhoa.Location = new Point(598, 50);
            btnThemKhoa.Name = "btnThemKhoa";
            btnThemKhoa.Size = new Size(190, 46);
            btnThemKhoa.TabIndex = 2;
            btnThemKhoa.Text = "Thêm Khoa";
            btnThemKhoa.UseVisualStyleBackColor = false;
            btnThemKhoa.Click += btnThemKhoa_Click;
            // 
            // dgSinhVien
            // 
            dgSinhVien.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgSinhVien.Location = new Point(12, 131);
            dgSinhVien.Name = "dgSinhVien";
            dgSinhVien.RowHeadersWidth = 82;
            dgSinhVien.Size = new Size(1302, 565);
            dgSinhVien.TabIndex = 3;
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(32, 32);
            menuStrip1.Items.AddRange(new ToolStripItem[] { mnChucnang, mnLienHe });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(1326, 40);
            menuStrip1.TabIndex = 4;
            menuStrip1.Text = "menuStrip1";
            // 
            // mnChucnang
            // 
            mnChucnang.DropDownItems.AddRange(new ToolStripItem[] { mnChucNang_ThemKhoa, mnChucNang_Thoat });
            mnChucnang.Image = Resource1.setting;
            mnChucnang.Name = "mnChucnang";
            mnChucnang.Size = new Size(181, 36);
            mnChucnang.Text = "Chức năng";
            // 
            // mnChucNang_ThemKhoa
            // 
            mnChucNang_ThemKhoa.Image = Resource1.plus;
            mnChucNang_ThemKhoa.Name = "mnChucNang_ThemKhoa";
            mnChucNang_ThemKhoa.Size = new Size(267, 44);
            mnChucNang_ThemKhoa.Text = "Thêm khoa";
            mnChucNang_ThemKhoa.Click += mnChucNang_ThemKhoa_Click;
            // 
            // mnChucNang_Thoat
            // 
            mnChucNang_Thoat.Image = Resource1.close;
            mnChucNang_Thoat.Name = "mnChucNang_Thoat";
            mnChucNang_Thoat.Size = new Size(267, 44);
            mnChucNang_Thoat.Text = "Thoát";
            mnChucNang_Thoat.Click += mnChucNang_Thoat_Click;
            // 
            // mnLienHe
            // 
            mnLienHe.DropDownItems.AddRange(new ToolStripItem[] { mnLienHe_VeToi });
            mnLienHe.Image = Resource1.phone_chat;
            mnLienHe.Name = "mnLienHe";
            mnLienHe.Size = new Size(144, 36);
            mnLienHe.Text = "Liên hệ";
            // 
            // mnLienHe_VeToi
            // 
            mnLienHe_VeToi.Image = Resource1.personal_data;
            mnLienHe_VeToi.Name = "mnLienHe_VeToi";
            mnLienHe_VeToi.Size = new Size(210, 44);
            mnLienHe_VeToi.Text = "Về tui";
            mnLienHe_VeToi.Click += mnLienHe_VeToi_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1326, 708);
            Controls.Add(dgSinhVien);
            Controls.Add(btnThemKhoa);
            Controls.Add(cboKhoa);
            Controls.Add(label1);
            Controls.Add(menuStrip1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MainMenuStrip = menuStrip1;
            Name = "Form1";
            Text = "Form1";
            FormClosing += Form1_FormClosing;
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dgSinhVien).EndInit();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private ComboBox cboKhoa;
        private Button btnThemKhoa;
        private DataGridView dgSinhVien;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem mnChucnang;
        private ToolStripMenuItem mnChucNang_ThemKhoa;
        private ToolStripMenuItem mnChucNang_Thoat;
        private ToolStripMenuItem mnLienHe;
        private ToolStripMenuItem mnLienHe_VeToi;
    }
}
