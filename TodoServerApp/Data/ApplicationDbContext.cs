using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace TodoServerApp.Data
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext<ApplicationUser>(options)
    {
        public virtual DbSet<TaskItem> TaskItems { get; set; }
        public virtual DbSet<FinancialTransaction> FinancialTransactions { get; set; }
        public virtual DbSet<Category> Categories { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            builder.Entity<FinancialTransaction>().Property(x => x.Amount).HasPrecision(18, 2);
            builder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Зарплата", Color = "#16a34a" },
                new Category { Id = 2, Name = "Продукты", Color = "#f59e0b" },
                new Category { Id = 3, Name = "Транспорт", Color = "#3b82f6" },
                new Category { Id = 4, Name = "Развлечения", Color = "#ec4899" },
                new Category { Id = 5, Name = "Другое", Color = "#8b5cf6" });
            builder.Entity<FinancialTransaction>().HasData(
                new FinancialTransaction { Id = 1, Title = "Зарплата", Amount = 65000, Type = "Доход", Category = "Зарплата", Date = new DateTime(2025, 1, 1) },
                new FinancialTransaction { Id = 2, Title = "Покупка продуктов", Amount = 3500, Type = "Расход", Category = "Продукты", Date = new DateTime(2025, 1, 2) },
                new FinancialTransaction { Id = 3, Title = "Проезд", Amount = 800, Type = "Расход", Category = "Транспорт", Date = new DateTime(2025, 1, 3) });
            builder.Entity<TaskItem>().HasData([
                new() { Id = 1, Title = "Задача 1", Description = "Описание задачи 1", CreatedDate = DateTime.Now },
                new() { Id = 2, Title = "Задача 2", Description = "Описание задачи 2", CreatedDate = DateTime.Now },
                new() { Id = 3, Title = "Задача 3", Description = "Описание задачи 3", CreatedDate = DateTime.Now },
                new() { Id = 4, Title = "Задача 4", Description = "Описание задачи 4", CreatedDate = DateTime.Now },
        
            ]);
        }
    }
}
