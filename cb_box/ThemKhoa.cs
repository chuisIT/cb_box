using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace cb_box
{
    public partial class ThemKhoa : Form //khai báo ThemKhoa kế thừa Form
    {
        private readonly string connectionString; //tạo biến lưu chuỗi kết nối, readonly: chỉ gán 1 lần trong constructor
        public ThemKhoa(string conStr)
        {
            InitializeComponent();
            connectionString = conStr; //gán chuỗi kết nối truyền từ for, khác vào biến connectionString
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void ThemKhoa_Load(object sender, EventArgs e)
        {

        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            string makh = txtMaKhoa.Text.Trim();
            string tenkh = txtTenKhoa.Text.Trim(); //Trim(): xóa khoảng trắng đầu và cuối
            //lấy gtri ng dùng nhập vào textbox

            if (string.IsNullOrEmpty(makh) || string.IsNullOrEmpty(tenkh)) //ktra ng dùng có nhập đầy đủ ko
            {
                MessageBox.Show("Vui lòng nhập đầy đủ mã khoa và tên khoa!", //nếu bỏ trống 1 trong 2 báo lỗi
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return; //để không chạy tiếp xuống phần dữ liệu
            }
            try //thử
            {
                using (SqlConnection conn = new SqlConnection(connectionString)) //tạo kết nối sql
                {
                    string query = "INSERT INTO khoa (makh, tenkh)" +
                                            "VALUES (@makh,@tenkh)"; //viết câu lệnh INSERT để thêm vào bảng khoa
                    SqlCommand cmd = new SqlCommand(query, conn); //gán gtri vào tham số , đảm bảo an toàn dữ liệu
                    cmd.Parameters.AddWithValue("@makh", makh);
                    cmd.Parameters.AddWithValue("@tenkh", tenkh);
                    conn.Open(); //mở kết nối
                    cmd.ExecuteNonQuery();//thực thi câu lệnh ko trả về dl (INSERT, UPDATE, DELETE)
                }
                DialogResult = DialogResult.OK;//báo cho from biết lưu thành công
                Close(); //tự động đóng from
            }
            catch (SqlException ex)
            {   //nếu chung makh(trùng khóa chính) thì báo lỗi
                MessageBox.Show("Mã khoa đã tồn tại!", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel; //không lưu gì cả
            Close();//đóng from
        }
    }
}
