using Inventory.Services;
using Inventory.Models;
using System.Windows.Forms;
using System.IO;
using System;

namespace Inventory
{
    public partial class Form1 : Form
    {
        private readonly AuthService _authService;
        
        public Form1()
        {
            InitializeComponent();
            _authService = new AuthService();
            LoadSavedCredentials();
        }
        
        /// <summary>
        /// 登录按钮点击事件处理程序
        /// </summary>
        private void btnLogin_Click(object sender, System.EventArgs e)
        {
            // 获取用户名和密码
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();
            
            // 验证输入
            if (string.IsNullOrEmpty(username))
            {
                ShowMessage("请输入用户名");
                txtUsername.Focus();
                return;
            }
            
            if (string.IsNullOrEmpty(password))
            {
                ShowMessage("请输入密码");
                txtPassword.Focus();
                return;
            }
            
            try
            {
                // 尝试登录
                User user = _authService.Login(username, password);
                
                if (user != null)
                {
                    // 登录成功
                    if (chkRemember.Checked)
                    {
                        SaveCredentials(username, password);
                    }
                    else
                    {
                        ClearSavedCredentials();
                    }
                    
                    // 隐藏登录界面，显示主界面
                    this.Hide();
                    MainForm mainForm = new MainForm(user);
                    mainForm.FormClosed += (s, args) => this.Close();
                    mainForm.Show();
                }
                else
                {
                    // 登录失败
                    ShowMessage("用户名或密码错误");
                }
            }
            catch (Exception ex)
            {
                ShowMessage("登录失败: " + ex.Message);
            }
        }
        
        /// <summary>
        /// 显示消息
        /// </summary>
        /// <param name="message">消息内容</param>
        private void ShowMessage(string message)
        {
            lblMessage.Text = message;
            // 3秒后自动清除消息 - 使用更简单的实现方式
            var timer = new System.Windows.Forms.Timer();
            timer.Interval = 3000;
            timer.Tick += (s, args) =>
            {
                lblMessage.Text = "";
                timer.Dispose();
            };
            timer.Start();
        }
        
        /// <summary>
        /// 保存用户凭据到本地文件
        /// </summary>
        /// <param name="username">用户名</param>
        /// <param name="password">密码</param>
        private void SaveCredentials(string username, string password)
        {
            try
            {
                string filePath = Path.Combine(Application.StartupPath, "credentials.txt");
                using (StreamWriter writer = new StreamWriter(filePath))
                {
                    writer.WriteLine(username);
                    writer.WriteLine(password);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("保存凭据失败: " + ex.Message);
            }
        }
        
        /// <summary>
        /// 加载保存的凭据
        /// </summary>
        private void LoadSavedCredentials()
        {
            try
            {
                string filePath = Path.Combine(Application.StartupPath, "credentials.txt");
                if (File.Exists(filePath))
                {
                    using (StreamReader reader = new StreamReader(filePath))
                    {
                        txtUsername.Text = reader.ReadLine() ?? "";
                        txtPassword.Text = reader.ReadLine() ?? "";
                        chkRemember.Checked = !string.IsNullOrEmpty(txtUsername.Text);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("加载凭据失败: " + ex.Message);
            }
        }
        
        /// <summary>
        /// 清除保存的凭据
        /// </summary>
        private void ClearSavedCredentials()
        {
            try
            {
                string filePath = Path.Combine(Application.StartupPath, "credentials.txt");
                if (File.Exists(filePath))
                {
                    File.Delete(filePath);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("清除凭据失败: " + ex.Message);
            }
        }
        
        /// <summary>
        /// 处理键盘事件，按Enter键自动登录
        /// </summary>
        private void txtPassword_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                btnLogin_Click(sender, e);
            }
        }
    }
}
