using QuanLyCafe.Models;
using QuanLyCafe.Service;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyCafe.View
{
    public partial class frmAdmin : Form
    {
        private readonly IAccountService _accountService;
        public frmAdmin(IAccountService accountService)
        {
            InitializeComponent();
            _accountService = accountService;
        }

        private void frmAdmin_Load(object sender, EventArgs e)
        {
            btnSuaTK.Enabled = false;
            btnXoaTK.Enabled = false;
            LoadAccountList();
        }
        private void LoadAccountList()
        {
            var accounts = _accountService.GetAllAccounts();
            dgvTaiKhoan.DataSource = accounts;
        }

        private void btnThemTK_Click(object sender, EventArgs e)
        {
            if (txtTenDangNhap.Text.Trim() == "")
            {
                txtTenDangNhap.Focus();
                MessageBox.Show("Vui lòng nhập tên đăng nhập!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (txtMatKhau.Text.Trim() == "")
            {
                txtMatKhau.Focus();
                MessageBox.Show("Vui lòng nhập mật khẩu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if( txtTenHienThi.Text.Trim() == "")
            {
                txtTenHienThi.Focus();
                MessageBox.Show("Vui lòng nhập tên hiển thị!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if(cbLoaiTaiKhoan.Text.Trim() == "")
            {
                MessageBox.Show("Vui lòng chọn loại tài khoản!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var existingAccount = _accountService.GetAccountByUsername(txtTenDangNhap.Text);
            if (existingAccount != null)
            {
                txtTenDangNhap.Focus();
                MessageBox.Show("Tên đăng nhập đã tồn tại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            Account account = new Account
            {
                UserName = txtTenDangNhap.Text,
                PassWord = txtMatKhau.Text,
                DisplayName = txtTenHienThi.Text,
                AccountType = cbLoaiTaiKhoan.SelectedItem.ToString() == "Admin" ? 1 : 0
            };
            bool isCreated = _accountService.CreateAccount(account);
            if (isCreated)
            {
                LoadAccountList();
                MessageBox.Show("Thêm tài khoản thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ResetInputFields();
            }
            else
            {
                MessageBox.Show("Thêm tài khoản thất bại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            
        }

        private void dgvTaiKhoan_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            txtTenDangNhap.Text = dgvTaiKhoan.CurrentRow.Cells["UserName"].Value.ToString();
            txtMatKhau.Text = dgvTaiKhoan.CurrentRow.Cells["PassWord"].Value.ToString();
            txtTenHienThi.Text = dgvTaiKhoan.CurrentRow.Cells["DisplayName"].Value.ToString();
            cbLoaiTaiKhoan.Text = dgvTaiKhoan.CurrentRow.Cells["AccountType"].Value.ToString() == "1" ? "Admin" : "User";
            btnSuaTK.Enabled = true;
            btnXoaTK.Enabled = true;
        }

        private void btnSuaTK_Click(object sender, EventArgs e)
        {
            Account accountUpdate = new Account
            {
                UserName = txtTenDangNhap.Text.Trim(),
                PassWord = txtMatKhau.Text.Trim(),
                DisplayName = txtTenHienThi.Text.Trim(),
                AccountType = cbLoaiTaiKhoan.SelectedItem.ToString() == "Admin" ? 1 : 0
            };
            if(MessageBox.Show("Bạn có chắc chắn muốn sửa tài khoản này?", caption: "Xác nhận", buttons: MessageBoxButtons.YesNo, icon: MessageBoxIcon.Question) == DialogResult.Yes)
            {
                bool isUpdated = _accountService.UpdateAccount(accountUpdate);
                if (isUpdated)
                {
                    LoadAccountList();
                    MessageBox.Show("Cập nhật tài khoản thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    btnSuaTK.Enabled = false;
                    btnXoaTK.Enabled = false;
                    ResetInputFields();
                }
                else
                {
                    MessageBox.Show("Cập nhật tài khoản thất bại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnXoaTK_Click(object sender, EventArgs e)
        {
            if(MessageBox.Show("Bạn có chắc chắn muốn xóa tài khoản này?", caption: "Xác nhận", buttons: MessageBoxButtons.YesNo, icon: MessageBoxIcon.Question) == DialogResult.Yes)
            {
                bool isDeleted = _accountService.DeleteAccount(txtTenDangNhap.Text.Trim());
                if (isDeleted)
                {
                    LoadAccountList();
                    MessageBox.Show("Xóa tài khoản thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    btnSuaTK.Enabled = false;
                    btnXoaTK.Enabled = false;
                    ResetInputFields();
                }
                else
                {
                    MessageBox.Show("Xóa tài khoản thất bại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        private void ResetInputFields()
        {
            txtTenDangNhap.Clear();
            txtMatKhau.Clear();
            txtTenHienThi.Clear();
            cbLoaiTaiKhoan.SelectedIndex = -1;
        }
    }
}
