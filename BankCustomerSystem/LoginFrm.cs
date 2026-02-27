using BankCustomerSystem.Helpers;
using BLL;
using SQLServerDAL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BankCustomerSystem
{
    public partial class LoginFrm : Form
    {
        private UserInfoBLL userInfoBLL = new UserInfoBLL();
        public LoginFrm()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (!userInfoBLL.Login(txtAccount.Text, txtPassword.Text, out int userId))
            {
                MessageBox.Show("账号或密码有误，请重新输入！\n或账号被禁用，请联系管理员！", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            };

            LoginInfoHelper.CurrentUserInfo = userInfoBLL.GetModel(userId);
            DialogResult = DialogResult.OK;
        }

        private void LoginFrm_Load(object sender, EventArgs e)
        {

        }
    }
}
