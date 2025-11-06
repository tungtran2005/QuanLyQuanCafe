using Microsoft.Extensions.DependencyInjection;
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
    public partial class frmLogin : Form
    {
        private readonly IAccountService _accountService;
        private readonly IServiceProvider _provider;
        public frmLogin(IAccountService accountService, IServiceProvider provider)
        {
            InitializeComponent();
            _accountService = accountService;
            _provider = provider;
        }
        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtTaiKhoan.Text.Trim() == "")
                {
                    MessageBox.Show("Vui lòng nhập tài khoản!");
                    txtTaiKhoan.Focus();
                    return;
                }
                if (txtMatKhau.Text.Trim() == "")
                {
                    MessageBox.Show("Vui lòng nhập mật khẩu!");
                    txtMatKhau.Focus();
                    return;
                }
                bool isAuthenticated = _accountService.Login(txtTaiKhoan.Text.Trim(), txtMatKhau.Text.Trim());
                if (isAuthenticated)
                {
                    var account = _accountService.GetAccountByUsername(txtTaiKhoan.Text.Trim());
                    Common.CurrentSession.SetCurrentUser(account);
                    this.Hide();
                    var mainForm = _provider.GetRequiredService<frmMain>();
                    mainForm.FormClosed += (s, args) => this.Close();
                    mainForm.Show();
                    
                }
                else
                {
                    MessageBox.Show("Tài khoản hoặc mật khẩu không đúng!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Đã có lỗi xảy ra: " + ex.Message);
            }
        }
    }
}
