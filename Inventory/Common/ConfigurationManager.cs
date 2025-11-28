using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inventory.Common
{
    /// <summary>
    /// 配置管理类，负责管理系统配置
    /// </summary>
    public class ConfigurationManager
    {
        private static readonly ConfigurationManager _instance = new ConfigurationManager();
        private static readonly string _configFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "config.json");
        
        /// <summary>
        /// 单例实例
        /// </summary>
        public static ConfigurationManager Instance => _instance;
        
        /// <summary>
        /// 数据库连接字符串
        /// </summary>
        public string ConnectionString => "server=localhost;user=root;password=123456;database=furniture_inventory";
        
        /// <summary>
        /// 系统名称
        /// </summary>
        public string SystemName => "家具城进销存系统";
        
        /// <summary>
        /// 系统版本
        /// </summary>
        public string SystemVersion => "1.0.0";
        
        /// <summary>
        /// 公司名称
        /// </summary>
        public string CompanyName => "家具城";
        
        /// <summary>
        /// 是否记住密码
        /// </summary>
        public bool RememberPassword { get; set; }
        
        /// <summary>
        /// 上次登录用户名
        /// </summary>
        public string LastLoginUsername { get; set; }
        
        /// <summary>
        /// 上次登录密码（加密存储）
        /// </summary>
        public string LastLoginPassword { get; set; }
        
        /// <summary>
        /// 构造函数
        /// </summary>
        private ConfigurationManager()
        {
            LoadConfiguration();
        }
        
        /// <summary>
        /// 加载配置
        /// </summary>
        private void LoadConfiguration()
        {
            // 初始化默认值
            RememberPassword = false;
            LastLoginUsername = string.Empty;
            LastLoginPassword = string.Empty;
            
            // 从配置文件加载配置
            try
            {
                if (File.Exists(_configFilePath))
                {
                    string jsonContent = File.ReadAllText(_configFilePath);
                    // 简单的JSON解析（实际项目中应使用Newtonsoft.Json或System.Text.Json）
                    if (jsonContent.Contains("RememberPassword"))
                    {
                        // 这里只是简化处理，实际项目中应该使用JSON解析器
                        if (jsonContent.Contains("RememberPassword") && jsonContent.Contains(":true"))
                        {
                            RememberPassword = true;
                        }
                    }
                    if (jsonContent.Contains("LastLoginUsername"))
                    {
                        int startIndex = jsonContent.IndexOf("LastLoginUsername") + 19;
                        int endIndex = jsonContent.IndexOf("\"", startIndex);
                        if (startIndex > 19 && endIndex > startIndex)
                        {
                            LastLoginUsername = jsonContent.Substring(startIndex, endIndex - startIndex);
                        }
                    }
                    if (jsonContent.Contains("LastLoginPassword"))
                    {
                        int startIndex = jsonContent.IndexOf("LastLoginPassword") + 19;
                        int endIndex = jsonContent.IndexOf("\"", startIndex);
                        if (startIndex > 19 && endIndex > startIndex)
                        {
                            LastLoginPassword = jsonContent.Substring(startIndex, endIndex - startIndex);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Error("加载配置失败: " + ex.Message);
            }
        }
        
        /// <summary>
        /// 保存配置
        /// </summary>
        public void SaveConfiguration()
        {
            try
            {
                // 简单的JSON格式化（实际项目中应使用Newtonsoft.Json或System.Text.Json）
                string jsonContent = $@"{{
    ""RememberPassword"": {RememberPassword.ToString().ToLower()},
    ""LastLoginUsername"": ""{LastLoginUsername}"" ,
    ""LastLoginPassword"": ""{LastLoginPassword}""
}}";
                
                File.WriteAllText(_configFilePath, jsonContent);
            }
            catch (Exception ex)
            {
                Logger.Error("保存配置失败: " + ex.Message);
            }
        }
    }
}