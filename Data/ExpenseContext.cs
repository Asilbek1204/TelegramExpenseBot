using Microsoft.EntityFrameworkCore;
using TelegramExpenseBot.Models;

namespace TelegramExpenseBot.Data
{
    public class ExpenseContext : DbContext
    {
        public DbSet<Expense> Expenses { get; set; } = null!; // null warning'ni oldini olish

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // PostgreSQL Connection String
            optionsBuilder.UseNpgsql("Host=localhost;Port=5432;Database=expensebotdb;Username=postgres;Password=123");
        }
        //Host=localhost;Port=5432;Database=EcommerceDb;Username=postgres;Password=123
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // PostgreSQL uchun model konfiguratsiyasi
            modelBuilder.Entity<Expense>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Amount).HasColumnType("decimal(18,2)");
                entity.Property(e => e.Category).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Description).HasMaxLength(255);
                entity.Property(e => e.CreatedDate).HasDefaultValueSql("NOW()");
            });
        }
    }
}