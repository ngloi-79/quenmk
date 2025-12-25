using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace quenmk
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void txtTtk_TextChanged(object sender, EventArgs e)
        {
            string tenTaiKhoan = txtTtk.Text.Trim();
            if (string.IsNullOrEmpty(txtTtk.Text.Trim()))
            {
                MessageBox.Show("Vui lòng nhập tên tài khoản!",
                                "Thông báo",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }

        }

        private void btnDmk_Click(object sender, EventArgs e)
        {
            string tenTaiKhoan = txtTtk.Text.Trim();
            string matKhauCu = txtMkc.Text;
            string matKhauMoi = txtMkm.Text;
            string nhapLaiMatKhau = txtNlmk.Text;

            // Kiểm tra dữ liệu rỗng
            if (tenTaiKhoan == "")
            {
                MessageBox.Show("Vui lòng nhập tên tài khoản!");
                txtTtk.Focus();
                return;
            }

            if (matKhauCu == "")
            {
                MessageBox.Show("Vui lòng nhập mật khẩu cũ!");
                txtMkc.Focus();
                return;
            }

            if (matKhauMoi == "")
            {
                MessageBox.Show("Vui lòng nhập mật khẩu mới!");
                txtMkm.Focus();
                return;
            }

            if (nhapLaiMatKhau == "")
            {
                MessageBox.Show("Vui lòng nhập lại mật khẩu!");
                txtNlmk.Focus();
                return;
            }

            // Kiểm tra khớp mật khẩu mới
            if (matKhauMoi != nhapLaiMatKhau)
            {
                MessageBox.Show("Mật khẩu nhập lại không khớp!");
                txtNlmk.Focus();
                return;
            }

            // Kiểm tra mật khẩu mới không trùng mật khẩu cũ
            if (matKhauMoi == matKhauCu)
            {
                MessageBox.Show("Mật khẩu mới không được giống mật khẩu cũ!");
                txtMkm.Focus();
                return;
            }


            // ======= MẬT KHẨU HỢP LỆ – TIẾN HÀNH ĐỔI =======
            // (Ở đây bạn tự xử lý SQL UPDATE mật khẩu)

            // Hiện thông báo thành công
            MessageBox.Show("Đổi mật khẩu thành công!", "Thông báo");

            // Xóa sạch tất cả ô nhập sau khi đổi mật khẩu
            foreach (var tb in new[] { txtTtk, txtMkc, txtMkm, txtNlmk })
                tb.Clear();
        }


        private void txtMkc_TextChanged(object sender, EventArgs e)
        {
            string matKhauCu = txtMkc.Text;
            if (string.IsNullOrEmpty(txtMkc.Text))
            {
                MessageBox.Show("Vui lòng nhập mật khẩu cũ!",
                                "Thông báo",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }
            txtMkc.UseSystemPasswordChar = true;

        }

        private void txtMkm_TextChanged(object sender, EventArgs e)
        {
            string matKhauMoi = txtMkm.Text;
            if (string.IsNullOrEmpty(txtMkm.Text))
            {
                MessageBox.Show("Vui lòng nhập mật khẩu mới!",
                                "Thông báo",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }
            txtMkm.UseSystemPasswordChar = true;

        }

        private void txtNlmk_TextChanged(object sender, EventArgs e)
        {
            string nhapLaiMatKhau = txtNlmk.Text;
            if (string.IsNullOrEmpty(txtNlmk.Text))
            {
                MessageBox.Show("Vui lòng nhập lại mật khẩu!",
                                "Thông báo",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }
            txtNlmk.UseSystemPasswordChar = true;
            /*if (txtMkm.Text != txtNlmk.Text)
            {
                MessageBox.Show("Mật khẩu nhập lại không khớp!",
                                "Lỗi",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
                return;
            }*/
            if (txtNlmk.Text.Length == txtMkm.Text.Length)
            {
                if (txtNlmk.Text != txtMkm.Text)
                {
                    MessageBox.Show("Mật khẩu nhập lại không khớp!");
                }
            }


        }

        private void btnQl_Click(object sender, EventArgs e)
        {
            this.Close();// Đóng form đổi mật khẩu
            /*
             Nếu bạn muốn quay lại form trước (ví dụ Form Đăng nhập)
            FrmDangNhap frm = new FrmDangNhap();
            frm.Show();
            this.Close();*/
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
