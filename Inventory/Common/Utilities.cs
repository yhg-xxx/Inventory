using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inventory.Common
{
    /// <summary>
    /// 通用工具类，提供系统常用功能
    /// </summary>
    public static class Utilities
    {
        /// <summary>
        /// 显示消息框
        /// </summary>
        /// <param name="message">消息内容</param>
        /// <param name="title">消息标题</param>
        /// <param name="icon">消息图标</param>
        public static void ShowMessage(string message, string title = "提示", System.Windows.Forms.MessageBoxIcon icon = System.Windows.Forms.MessageBoxIcon.Information)
        {
            System.Windows.Forms.MessageBox.Show(message, title, System.Windows.Forms.MessageBoxButtons.OK, icon);
        }

        /// <summary>
        /// 显示确认对话框
        /// </summary>
        /// <param name="message">确认消息</param>
        /// <param name="title">标题</param>
        /// <returns>是否确认</returns>
        public static bool ShowConfirmation(string message, string title = "确认")
        {
            return System.Windows.Forms.MessageBox.Show(message, title, System.Windows.Forms.MessageBoxButtons.YesNo, System.Windows.Forms.MessageBoxIcon.Question) == System.Windows.Forms.DialogResult.Yes;
        }

        /// <summary>
        /// 格式化日期时间
        /// </summary>
        /// <param name="dateTime">日期时间</param>
        /// <returns>格式化后的字符串</returns>
        public static string FormatDateTime(DateTime dateTime)
        {
            return dateTime.ToString("yyyy-MM-dd HH:mm:ss");
        }

        /// <summary>
        /// 格式化日期
        /// </summary>
        /// <param name="dateTime">日期时间</param>
        /// <returns>格式化后的字符串</returns>
        public static string FormatDate(DateTime dateTime)
        {
            return dateTime.ToString("yyyy-MM-dd");
        }

        /// <summary>
        /// 验证输入是否为空
        /// </summary>
        /// <param name="input">输入值</param>
        /// <returns>是否为空</returns>
        public static bool IsEmpty(string input)
        {
            return string.IsNullOrWhiteSpace(input);
        }

        /// <summary>
        /// 生成唯一ID
        /// </summary>
        /// <returns>唯一ID字符串</returns>
        public static string GenerateUniqueId()
        {
            return Guid.NewGuid().ToString("N");
        }
    }
}