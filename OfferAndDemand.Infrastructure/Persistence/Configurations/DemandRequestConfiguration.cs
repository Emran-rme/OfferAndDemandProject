using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OfferAndDemand.Domain.Entities;

namespace OfferAndDemand.Infrastructure.Persistence.Configurations;

public class DemandRequestConfiguration : IEntityTypeConfiguration<DemandRequest>
{
    public void Configure(EntityTypeBuilder<DemandRequest> builder)
    {
        builder.ToTable("DemandRequests");

        builder.HasKey(x => x.DemandRequestId);

        builder.Property(x => x.Quantity)
            .IsRequired();

        builder.Property(x => x.Description)
            .HasMaxLength(1000);

        builder.Property(x => x.Status)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(x => x.CreatedUser)
            .HasMaxLength(100);

        builder.Property(x => x.UpdatedUser)
            .HasMaxLength(100);

        builder.HasOne(x => x.User)
            .WithMany(x => x.DemandRequests)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Product)
            .WithMany()
            .HasForeignKey(x => x.ProductId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}