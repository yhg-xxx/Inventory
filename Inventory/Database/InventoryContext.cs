using Microsoft.EntityFrameworkCore;
using Inventory.Models;

namespace Inventory.Database
{
    /// <summary>
    /// EF Core 数据上下文类，用于ORM数据访问
    /// </summary>
    public class InventoryContext : DbContext
    {
        // 用户表映射
        public DbSet<User> Users { get; set; }
        
        // 配置数据库连接
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // 使用与DatabaseHelper相同的连接字符串
            optionsBuilder.UseMySql("server=localhost;database=furniture_management;user=root;password=123456;port=3306;charset=utf8mb4;",
                new MySqlServerVersion(new Version(8, 0, 21)));
        }
        
        // 配置实体映射
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // 配置用户表
            modelBuilder.Entity<User>()
                .ToTable("user")
                .HasKey(u => u.UserId);
            
            // 配置列名映射（如果表列名与属性名不同）
            modelBuilder.Entity<User>()
                .Property(u => u.UserId).HasColumnName("user_id");
            modelBuilder.Entity<User>()
                .Property(u => u.Username).HasColumnName("username");
            modelBuilder.Entity<User>()
                .Property(u => u.Password).HasColumnName("password");
            modelBuilder.Entity<User>()
                .Property(u => u.RealName).HasColumnName("real_name");
            modelBuilder.Entity<User>()
                .Property(u => u.Role).HasColumnName("role");
            modelBuilder.Entity<User>()
                .Property(u => u.Phone).HasColumnName("phone");
            modelBuilder.Entity<User>()
                .Property(u => u.Email).HasColumnName("email");
            modelBuilder.Entity<User>()
                .Property(u => u.Status).HasColumnName("status");
            modelBuilder.Entity<User>()
                .Property(u => u.LastLogin).HasColumnName("last_login");
            modelBuilder.Entity<User>()
                .Property(u => u.CreatedAt).HasColumnName("created_at");
            modelBuilder.Entity<User>()
                .Property(u => u.UpdatedAt).HasColumnName("updated_at");
        }
    }
}