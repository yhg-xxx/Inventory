using System;
using System.Windows.Forms;
using Inventory.Common;

namespace Inventory
{
    internal static class Program
    {
        /// <summary>
        /// 应用程序的主入口点
        /// </summary>
        [STAThread]
        static void Main()
        {
            // 设置全局异常处理
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += Application_ThreadException;
            AppDomain.CurrentDomain.UnhandledException += CurrentDomain_UnhandledException;

            // 初始化应用程序配置
            ApplicationConfiguration.Initialize();
            
            // 设置应用程序样式
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            
            try
            {
                // 记录应用程序启动日志
                Logger.Info("应用程序启动");
                
                // 启动登录界面
                Application.Run(new Form1());
            }
            catch (Exception ex)
            {
                Logger.Exception(ex);
                MessageBox.Show("应用程序启动失败: " + ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// 处理线程异常
        /// </summary>
        private static void Application_ThreadException(object sender, System.Threading.ThreadExceptionEventArgs e)
        {
            Logger.Exception(e.Exception);
            MessageBox.Show("应用程序发生异常: " + e.Exception.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        /// <summary>
        /// 处理非UI线程异常
        /// </summary>
        private static void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            if (e.ExceptionObject is Exception ex)
            {
                Logger.Exception(ex);
                MessageBox.Show("应用程序发生严重异常: " + ex.Message, "严重错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}