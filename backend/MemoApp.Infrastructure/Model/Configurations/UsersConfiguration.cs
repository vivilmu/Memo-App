using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MemoApp.Domain.Entity;
namespace MemoApp.Infrastructure.Model.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("users", "public");

        builder.HasKey(x => x.Id);

        builder.HasIndex(x => x.Username)
            .IsUnique();

        builder.Property(x => x.Id).HasColumnName("id").ValueGeneratedOnAdd();

        builder.Property(x => x.Username)
            .HasColumnName("username")
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(x => x.Name)
        .HasColumnName("user_name")
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(x => x.Password)
        .HasColumnName("user_password")
            .IsRequired();

        builder.Property(x => x.UserRole)
        .HasColumnName("user_role")
            .IsRequired();
        
        builder.Property(x => x.CreatedAt)
        .HasColumnName("created_at")
            .IsRequired();

        builder.Property(x => x.UpdatedAt)
        .HasColumnName("updated_at")
            .IsRequired();
    }
}