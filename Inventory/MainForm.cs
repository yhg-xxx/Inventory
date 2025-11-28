using Inventory.Models;
using System.Windows.Forms;

namespace Inventory
{
    public partial class MainForm : Form
    {
        private readonly User _currentUser;
        
        /// <summary>
        /// 主界面构造函数
        /// </summary>
        /// <param name="user">当前登录用户</param>
        public MainForm(User user)
        {
            InitializeComponent();
            _currentUser = user;
            InitializeMainForm();
        }
        
        /// <summary>
        /// 初始化主界面
        /// </summary>
        private void InitializeMainForm()
        {
            // 设置欢迎信息
            lblWelcome.Text = $"欢迎回来，{_currentUser.RealName}！您的角色是：{_currentUser.Role}";
            
            // 根据用户角色设置界面权限
            SetUserPermissions();
        }
        
        /// <summary>
        /// 根据用户角色设置界面权限
        /// </summary>
        private void SetUserPermissions()
        {
            // 根据用户角色启用或禁用相应功能
            // 这里可以根据实际需求进行扩展
            switch (_currentUser.Role.ToLower())
            {
                case "admin":
                    // 管理员拥有所有权限
                    break;
                case "manager":
                    // 经理权限
                    break;
                case "sales":
                    // 销售人员权限
                    break;
                case "purchase":
                    // 采购人员权限
                    break;
                default:
                    // 默认权限
                    break;
            }
        }
        
        /// <summary>
        /// 退出登录按钮点击事件
        /// </summary>
        private void btnLogout_Click(object sender, System.EventArgs e)
        {
            DialogResult result = MessageBox.Show("确定要退出登录吗？", "确认退出", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                this.Close();
            }
        }
    }
}