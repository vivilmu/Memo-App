using Microsoft.EntityFrameworkCore;
using MemoApp.Infrastructure.Model;
using System.Configuration;
using MemoApp.Domain.Entity;
using MemoApp.Infrastructure.Model.Configurations;
namespace MemoApp.Infrastructure.Model
{
    public class MemoAppDbContext : DbContext
    {
        public MemoAppDbContext(DbContextOptions<MemoAppDbContext> options) : base(options)
        {
            AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfiguration(new UserConfiguration());
            modelBuilder.ApplyConfiguration(new MemoConfiguration());
        }

        // protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        // {
        //     if (!optionsBuilder.IsConfigured)
        //     {
        //         optionsBuilder.UseNpgsql("Host=localhost;Database=MemoAppDb;");
        //     }
        // }

        public virtual DbSet<User> User { get; set;}
        public virtual DbSet<MemoList> MemoList { get; set;}
        // public virtual DbSet<MemoType> MemoType { get; set;}
    }
    
}