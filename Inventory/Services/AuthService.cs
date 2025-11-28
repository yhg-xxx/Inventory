using Inventory.Database;
using Inventory.Models;
using System.Security.Cryptography;
using System.Text;


namespace Inventory.Services
{
    /// <summary>
    /// 用户认证服务类，处理用户登录、验证等功能
    /// </summary>
    public class AuthService
    {
        /// <summary>
        /// 用户登录验证
        /// </summary>
        /// <param name="username">用户名</param>
        /// <param name="password">密码</param>
        /// <returns>登录成功返回用户对象，失败返回null</returns>
        public User Login(string username, string password)
        {
            // 密码哈希处理 - 使用MD5加密
            string hashedPassword = HashPassword(password);
            
            try
            {
                // 使用单例DbContextManager获取数据库上下文
                var dbManager = DbContextManager.Instance;
                
                // 查询用户信息，使用LINQ替代SQL
                var user = dbManager.Context.Users
                    .FirstOrDefault(u => u.Username == username && u.Status == "active");
                
                if (user != null)
                {
                    // 验证密码 - 使用MD5进行验证
                    bool passwordValid = VerifyPassword(password, user.Password);
                    
                    if (passwordValid)
                    {
                        // 更新最后登录时间
                        UpdateLastLogin(user.UserId);
                        
                        // 刷新实体确保返回最新数据
                        dbManager.RefreshEntity(user);
                        return user;
                    }
                }
                return null;
            }
            catch (Exception ex)
            {
                // 记录错误日志
                Console.WriteLine("登录验证失败: " + ex.Message);
                return null;
            }
        }
        
        /// <summary>
        /// 更新用户最后登录时间
        /// </summary>
        /// <param name="userId">用户ID</param>
        private void UpdateLastLogin(int userId)
        {
            try
            {
                // 使用单例DbContextManager获取数据库上下文
                var dbManager = DbContextManager.Instance;
                
                var user = dbManager.Context.Users.Find(userId);
                if (user != null)
                {
                    user.LastLogin = DateTime.Now;
                    dbManager.Context.SaveChanges();
                    
                    // 更新后刷新实体，确保缓存中的数据是最新的
                    dbManager.RefreshEntity(user);
                }
            }
            catch (Exception ex)
            {
                // 记录错误日志
                Console.WriteLine("更新最后登录时间失败: " + ex.Message);
            }
        }
        
        /// <summary>
        /// 密码哈希处理 - 使用MD5加密
        /// </summary>
        /// <param name="password">原始密码</param>
        /// <returns>哈希后的密码</returns>
        private string HashPassword(string password)
        {
            using (MD5 md5 = MD5.Create())
            {
                byte[] inputBytes = Encoding.UTF8.GetBytes(password);
                byte[] hashBytes = md5.ComputeHash(inputBytes);
                
                StringBuilder sb = new StringBuilder();
                for (int i = 0; i < hashBytes.Length; i++)
                {
                    sb.Append(hashBytes[i].ToString("x2"));
                }
                return sb.ToString();
            }
        }
        
        /// <summary>
        /// 密码验证 - 使用MD5进行验证
        /// </summary>
        /// <param name="inputPassword">输入的密码</param>
        /// <param name="storedHash">存储的哈希密码</param>
        /// <returns>密码是否匹配</returns>
        private bool VerifyPassword(string inputPassword, string storedHash)
        {
            // 对输入的密码进行MD5哈希，然后与存储的哈希值比较
            string inputHash = HashPassword(inputPassword);
            
            // 安全比较两个哈希值，防止时序攻击
            return SlowEquals(inputHash, storedHash);
        }
        
        /// <summary>
        /// 安全比较两个字符串，防止时序攻击
        /// </summary>
        /// <param name="a">第一个字符串</param>
        /// <param name="b">第二个字符串</param>
        /// <returns>是否相等</returns>
        private bool SlowEquals(string a, string b)
        {
            if (a.Length != b.Length)
                return false;
            
            int diff = 0;
            for (int i = 0; i < a.Length; i++)
            {
                diff |= a[i] ^ b[i];
            }
            return diff == 0;
        }
        
        /// <summary>
        /// 根据用户ID获取用户信息
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <returns>用户对象</returns>
        public User GetUserById(int userId)
        {
            try
            {
                // 使用单例DbContextManager获取数据库上下文
                var dbManager = DbContextManager.Instance;
                var user = dbManager.Context.Users.Find(userId);
                
                // 刷新实体确保返回最新数据
                if (user != null)
                {
                    dbManager.RefreshEntity(user);
                }
                
                return user;
            }
            catch (Exception ex)
            {
                Console.WriteLine("获取用户信息失败: " + ex.Message);
                return null;
            }
        }
    }
}