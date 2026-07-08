// using Microsoft.EntityFrameworkCore;
// using Microsoft.EntityFrameworkCore.Metadata.Builders;
// using MemoApp.Domain.Entity;
// namespace MemoApp.Infrastructure.Model.Configurations;

// public class MemoConfiguration : IEntityTypeConfiguration<MemoList>
// {
//     public void Configure(EntityTypeBuilder<MemoList> builder)
//     {
//         builder.ToTable("memo_list", "public");

//         builder.HasKey(x => x.Id);


//         builder.Property(x => x.Seq).HasColumnName("id").ValueGeneratedOnAdd();

//         builder.Property(x => x.Seq)
//             .HasColumnName("seq")
//             .HasMaxLength(50)
//             .IsRequired();

//         builder.Property(x => x.Name)
//         .HasColumnName("name")
//             .HasMaxLength(100)
//             .IsRequired();

//         builder.Property(x => x.Type)
//         .HasColumnName("type")
//             .IsRequired();

//         builder.Property(x => x.Status)
//         .HasColumnName("status")
//             .IsRequired();
        
//         builder.Property(x => x.StartDate)
//         .HasColumnName("start_date")
//             .IsRequired();

//         builder.Property(x => x.DueDate)
//         .HasColumnName("due_date")
//             .IsRequired();
//     }
// }