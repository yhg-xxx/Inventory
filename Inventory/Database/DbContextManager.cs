using Microsoft.EntityFrameworkCore;
using System;

namespace Inventory.Database
{
    /// <summary>
    /// 数据库上下文管理器，实现单例模式，确保应用中使用同一个DbContext实例
    /// 解决EF Core缓存导致的数据同步问题
    /// </summary>
    public class DbContextManager : IDisposable
    {
        // 使用Lazy初始化确保线程安全的单例实例化
        private static readonly Lazy<DbContextManager> _instance = 
            new Lazy<DbContextManager>(() => new DbContextManager());
        
        // 数据库上下文实例，声明为可空类型
        private InventoryContext? _context = null;
        
        // 线程同步锁对象
        private readonly object _lockObject = new object();
        
        /// <summary>
        /// 获取单例实例
        /// </summary>
        public static DbContextManager Instance => _instance.Value;
        
        /// <summary>
        /// 获取数据库上下文实例，惰性初始化
        /// </summary>
        public InventoryContext Context 
        {
            get
            {
                if (_context == null)
                {
                    lock (_lockObject)
                    {
                        if (_context == null)
                        {
                            _context = new InventoryContext();
                        }
                    }
                }
                return _context!; // 非空断言，因为我们已经确保了_context不为null
            }
        }
        
        /// <summary>
        /// 私有构造函数，防止外部实例化
        /// </summary>
        private DbContextManager() { }
        
        /// <summary>
        /// 刷新上下文，释放旧实例并创建新实例
        /// 用于强制从数据库重新加载数据
        /// </summary>
        public void RefreshContext()
        {
            lock (_lockObject)
            {
                _context?.Dispose();
                _context = new InventoryContext();
            }
        }
        
        /// <summary>
        /// 显式刷新特定实体
        /// </summary>
        /// <typeparam name="T">实体类型</typeparam>
        /// <param name="entity">需要刷新的实体</param>
        public void RefreshEntity<T>(T entity) where T : class
        {
            if (_context != null && entity != null)
            {
                _context.Entry(entity).Reload();
            }
        }
        
        /// <summary>
        /// 释放资源
        /// </summary>
        public void Dispose()
        {
            _context?.Dispose();
        }
    }
}