using QuanLySinhVien.BLL;
using QuanLySinhVien.DAL.Entities;


namespace QuanLySinhVien.UI
{
    public partial class Form1 : Form
    {
        private readonly StudentService _service = new();

        public Form1()
        {
            InitializeComponent();
        }

        private async void Form1_Load(object sender, EventArgs e)
        {
            lblTrangThai.Text = "Sẵn sàng. Hãy chạy Migration trước khi dùng (xem README.md).";
            await TaiDanhSach();
        }
        // ===== READ =====
        private async Task TaiDanhSach()
        {
            try
            {
                List<Student> danhSach = await _service.GetAllAsync();
                dgvSinhVien.DataSource = null;
                dgvSinhVien.DataSource = danhSach;
                lblTrangThai.Text = $"Đã tải {danhSach.Count} sinh viên.";
                lblTrangThai.ForeColor = System.Drawing.Color.DarkGreen;
            }
            catch (Exception ex)
            {
                lblTrangThai.Text = "Lỗi: " + ex.Message;
                lblTrangThai.ForeColor = System.Drawing.Color.Red;
}
        }
        private async void btnTaiLai_Click(object sender, EventArgs e)
        {
            await TaiDanhSach();
        }
        // ===== Chọn dòng -> hiển thị lên ô nhập liệu =====
        private void dgvSinhVien_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvSinhVien.CurrentRow?.DataBoundItem is Student sv)
            {
                txtHoTen.Text = sv.FullName;
                txtDiem.Text = sv.Grade.ToString();
            }
        }
        private async void btnThem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtHoTen.Text))
            {
                MessageBox.Show("Vui lòng nhập họ tên!");
                return;
            }
            if (!double.TryParse(txtDiem.Text, out double diem))
            {
                MessageBox.Show("Điểm không hợp lệ!");
                return;
            }
            try
            {
                await _service.AddAsync(txtHoTen.Text, diem);
                lblTrangThai.Text = "Đã thêm sinh viên mới!";
                lblTrangThai.ForeColor = System.Drawing.Color.DarkGreen;
                txtHoTen.Clear();
                txtDiem.Clear();
                await TaiDanhSach();
            }
            catch (Exception ex)
            {
                lblTrangThai.Text = "Lỗi: " + ex.Message;
                lblTrangThai.ForeColor = System.Drawing.Color.Red;
            }
        }
        // ===== UPDATE =====
        private async void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvSinhVien.CurrentRow?.DataBoundItem is not Student svDangChon)
            {
                MessageBox.Show("Vui lòng chọn một dòng để sửa!");
                return;
            }
            if (string.IsNullOrWhiteSpace(txtHoTen.Text))
            {

                MessageBox.Show("Vui lòng nhập họ tên!");
                return;
            }
            if (!double.TryParse(txtDiem.Text, out double diemMoi))
            {
                MessageBox.Show("Điểm không hợp lệ!");
                return;
            }
            try
            {
                await _service.UpdateAsync(svDangChon.Id, txtHoTen.Text, diemMoi);
                lblTrangThai.Text = "Đã cập nhật thông tin!";
                lblTrangThai.ForeColor = System.Drawing.Color.DarkGreen;
                await TaiDanhSach();
            }
            catch (Exception ex)
            {
                lblTrangThai.Text = "Lỗi: " + ex.Message;
                lblTrangThai.ForeColor = System.Drawing.Color.Red;
            }
        }
        // ===== DELETE =====
        private async void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvSinhVien.CurrentRow?.DataBoundItem is not Student svDangChon)
            {
                MessageBox.Show("Vui lòng chọn một dòng để xóa!");
                return;
            }
            DialogResult ketQua = MessageBox.Show(
            $"Bạn có chắc muốn xóa \"{svDangChon.FullName}\"?",
            "Xác nhận xóa",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question
            );
            if (ketQua != DialogResult.Yes) return;
            try
            {
                await _service.DeleteAsync(svDangChon.Id);
                lblTrangThai.Text = "Đã xóa sinh viên!";

                lblTrangThai.ForeColor = System.Drawing.Color.DarkGreen;
                txtHoTen.Clear();
                txtDiem.Clear();
                await TaiDanhSach();
            }
            catch (Exception ex)
            {
                lblTrangThai.Text = "Lỗi: " + ex.Message;
                lblTrangThai.ForeColor = System.Drawing.Color.Red;
            }
        }
        private async void btnLocDat_Click(object sender, EventArgs e)
        {
            try
            {
                List<Student> ketQua = await _service.GetPassedAsync();
                dgvSinhVien.DataSource = null;
                dgvSinhVien.DataSource = ketQua;
                lblTrangThai.Text = $"Tìm thấy {ketQua.Count} sinh viên đạt (>=5).";
                lblTrangThai.ForeColor = System.Drawing.Color.DarkGreen;
            }
            catch (Exception ex)
            {
                lblTrangThai.Text = "Lỗi: " + ex.Message;
                lblTrangThai.ForeColor = System.Drawing.Color.Red;
            }
        }
    }
}