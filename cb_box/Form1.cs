using System.Data;
using Microsoft.Data.SqlClient;  // hoặc System.Data.SqlClient nếu bạn dùng bản cũ


namespace cb_box
{
    public partial class Form1 : Form
    {
        string str = "Data Source=chuisitCode;Initial Catalog=combobox;Integrated Security=True;Encrypt=False";
        //chuỗi kết nối
        public Form1()
        {
            InitializeComponent();
        }
        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            DialogResult kq = MessageBox.Show("bạn có chắc muốn đóng ứng dụng hong" , 
                "Thông báo",
                MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
            if (kq != DialogResult.OK) 
                e.Cancel = true;
            else
                e.Cancel = false;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

            LoadKhoa();
            //là lệnh gọi hàm bên dưới để nạp dữ liệu vào ComboBox
        }
        private void LoadKhoa()
        {   //kết nối
            using (SqlConnection conn = new SqlConnection(str))
            //using(..): đảm bảo khi dùng xong sẽ tự động đóng lại
            {
                conn.Open(); //mở kết nối đến SQl
                string query = "SELECT makh, tenkh FROM khoa";
                //lấy dl từ bảng khoa => sẽ lấy được 2 cột makh, tenkh
                SqlCommand cmd = new SqlCommand(query, conn);
                //SqlCommand là ng đưa lệnh sql đi thực thi, nó cầm lệnh sql và chạy nó trên kết nối conn
                //Gửi lệnh SQL này đến server thông qua kết nối conn
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                //SqlDataAdapter: giúp lấy dữ liệu từ SQL và đưa vào một bảng trong bộ nhớ
                //Trung gian giữa SQL và DataTable. Nó giúp lấy dữ liệu từ SQL và đổ vào DataTable.
                DataTable dt = new DataTable();
                //DataTable dt: tạo bảng tạm trong RAM
                da.Fill(dt);
                //da.Fill(dt): chạy lệnh SQL và đổ toàn bộ dữ liệu từ bảng khoa vào dt

                cboKhoa.DataSource = dt;         // Gán nguồn dl cho comboBox(bảng vừa lấy từ trong sql)
                cboKhoa.DisplayMember = "tenkh"; // Hiển thị cột TenKhoa
                cboKhoa.ValueMember = "makh";    // Giá trị ẩn là MaKhoa
            }
        }
        private void LoadSinhVien(string makh) //nhận makh làm tham số
                                               //nạp danh sách sinh vien của 1 khoa
        {
            using (SqlConnection conn = new SqlConnection(str))
            {
                string query = "SELECT masv, holot, ten, ngaysinh, gioitinh, noisinh FROM sinhvien WHERE makh = @makh";
                //@makh: Là tham số truy vấn để tránh lỗi SQL Injection
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@makh", makh);
                //gán giá trị thực tế cho tham số @makh
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt); //chạy lệnh sql và đổ kết quả vào dt
                dgSinhVien.DataSource = dt; //gán dl cho dataGV để hiển thị
            }
        }//Khi bạn chọn 1 khoa → truyền makh → truy vấn danh sách sinh viên trong khoa đó
        private void cboKhoa_SelectedIndexChanged(object sender, EventArgs e)
        {   //SelectedIndexChanged : Sự kiện xảy ra khi người dùng chọn mục khác trong ComboBox
            if (cboKhoa.SelectedValue != null)
            // Kiểm tra để tránh lỗi khi ComboBox đang load dữ liệu lần đầu
            {
                string makh = cboKhoa.SelectedValue.ToString();
                //Lấy giá trị ẩn (mã khoa) của mục đang chọn
                LoadSinhVien(makh);
                //Gọi hàm tải danh sách sinh viên của khoa đó
            }
        }

        private void btnThemKhoa_Click(object sender, EventArgs e)
        {
            using (var f = new ThemKhoa(str)) //tạo 1 from themkhoa mới để nhập dữ liệu khoa
                                              //using: đảm bảo khi from đóng -> giải phóng bộ nhớ tự động
                                              //str: chuỗi kết nối database truyền cho from đó
            {
                if (f.ShowDialog() == DialogResult.OK) //ShowDialog() hiển thị form theo kiểu Modal
                                                       //ng dùng phải đóng from thêm khoa trc khi quay lại from chính
                {
                    LoadKhoa(); //gọi lại hàm nạp dl khoa
                    MessageBox.Show("Đã thêm khoa thành công!"); //hiện tb cho ng dùng biết
                }
            }
        }

        private void mnChucNang_ThemKhoa_Click(object sender, EventArgs e)
        {
            using (var f = new ThemKhoa(str)) //tạo 1 from themkhoa mới để nhập dữ liệu khoa
                                              //using: đảm bảo khi from đóng -> giải phóng bộ nhớ tự động
                                              //str: chuỗi kết nối database truyền cho from đó
            {
                if (f.ShowDialog() == DialogResult.OK) //ShowDialog() hiển thị form theo kiểu Modal
                                                       //ng dùng phải đóng from thêm khoa trc khi quay lại from chính
                {
                    LoadKhoa(); //gọi lại hàm nạp dl khoa
                    MessageBox.Show("Đã thêm khoa thành công!"); //hiện tb cho ng dùng biết
                }
            }
        }

        private void mnLienHe_VeToi_Click(object sender, EventArgs e)
        {
            using (var l = new LienHe())
                l.ShowDialog();
        }

        private void mnChucNang_Thoat_Click(object sender, EventArgs e)
        {
           
            Close();
        }
    }
}
//TÓM TẮT
//1. Khi mở Form → gọi LoadKhoa() → ComboBox hiển thị danh sách tên khoa.
//2. Khi chọn một khoa trong ComboBox → gọi LoadSinhVien(makh) → hiển thị sinh viên trong DataGridView
//3. Dữ liệu được nạp tự động từ SQL Server qua SqlDataAdapter và DataTable