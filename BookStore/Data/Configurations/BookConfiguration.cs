using BookStore.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace BookStore.Data.Configurations
{
    public class BookConfiguration : IEntityTypeConfiguration<Book>
    {
        public void Configure(EntityTypeBuilder<Book> builder)
        {
            builder.HasKey(b => b.Id);
            builder.Property(b => b.Title)
                .IsRequired()
                .HasMaxLength(255);
            builder.Property(b => b.Description)
                .IsRequired();
            builder.Property(b => b.Category)
                .IsRequired()
                .HasMaxLength(255);
            builder.Property(b => b.CoverImage)
                .IsRequired();
            builder.Property(b => b.OldPrice)
                .IsRequired()
                .HasColumnType("decimal(18,4)");
            builder.Property(b => b.NewPrice)
                .IsRequired()
                .HasColumnType("decimal(18,4)");
            builder.Property(b => b.CreatedAt)
                .IsRequired();
            builder.Property(b => b.UpdatedAt)
                .IsRequired();
        }
    }
}
