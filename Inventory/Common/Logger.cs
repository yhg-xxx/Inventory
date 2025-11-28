using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inventory.Common
{
    /// <summary>
    /// 日志记录器类，负责记录系统日志
    /// </summary>
    public static class Logger
    {
        private static readonly string _logDirectory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Logs");
        
        static Logger()
        {
            // 确保日志目录存在
            if (!Directory.Exists(_logDirectory))
            {
                Directory.CreateDirectory(_logDirectory);
            }
        }
        
        /// <summary>
        /// 记录信息日志
        /// </summary>
        /// <param name="message">日志消息</param>
        public static void Info(string message)
        {
            WriteLog("INFO", message);
        }
        
        /// <summary>
        /// 记录警告日志
        /// </summary>
        /// <param name="message">日志消息</param>
        public static void Warning(string message)
        {
            WriteLog("WARNING", message);
        }
        
        /// <summary>
        /// 记录错误日志
        /// </summary>
        /// <param name="message">日志消息</param>
        public static void Error(string message)
        {
            WriteLog("ERROR", message);
        }
        
        /// <summary>
        /// 记录异常日志
        /// </summary>
        /// <param name="ex">异常对象</param>
        public static void Exception(Exception ex)
        {
            WriteLog("EXCEPTION", $"{ex.Message}\n{ex.StackTrace}");
        }
        
        /// <summary>
        /// 记录操作日志
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <param name="username">用户名</param>
        /// <param name="operation">操作描述</param>
        public static void Operation(string userId, string username, string operation)
        {
            WriteLog("OPERATION", $"用户[{userId}:{username}] - {operation}");
        }
        
        /// <summary>
        /// 写入日志到文件
        /// </summary>
        /// <param name="level">日志级别</param>
        /// <param name="message">日志消息</param>
        private static void WriteLog(string level, string message)
        {
            try
            {
                string logFileName = Path.Combine(_logDirectory, $"log_{DateTime.Now:yyyyMMdd}.txt");
                string logEntry = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff}] [{level}] {message}";
                
                lock (_logDirectory) // 简单的线程安全处理
                {
                    File.AppendAllText(logFileName, logEntry + Environment.NewLine);
                }
            }
            catch (Exception)
            {
                // 日志写入失败，忽略异常
            }
        }
    }
}