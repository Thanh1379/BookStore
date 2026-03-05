using BookStore.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace BookStore.Data.Configurations
{
    public class OrderConfiguration : IEntityTypeConfiguration<Order>
    {
        public void Configure(EntityTypeBuilder<Order> builder)
        {
            builder.HasKey(o => o.Id);
            builder.Property(o => o.Name)
                .IsRequired()
                .HasMaxLength(255);
            builder.Property(o => o.Email)
                .HasMaxLength(255);
            builder.OwnsOne(o => o.Address, a =>
            {

                a.Property(ad => ad.Street)
                    .IsRequired()
                    .HasMaxLength(255);
                a.Property(ad => ad.Ward)
                    .IsRequired()
                    .HasMaxLength(100);
                a.Property(ad => ad.District)
                    .IsRequired()
                    .HasMaxLength(100);
                a.Property(ad => ad.Province)
                    .IsRequired()
                    .HasMaxLength(100);
                a.Property(ad => ad.Zipcode)
                    .HasMaxLength(20);
            });
            builder.Property(o => o.Phone)
                .IsRequired()
                .HasMaxLength(20);
            builder.Property(o => o.TotalPrice)
                .IsRequired()
                .HasColumnType("decimal(18,4)");
            builder.HasOne(o => o.User)
                .WithMany(u => u.Orders)
                .HasForeignKey(o => o.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
