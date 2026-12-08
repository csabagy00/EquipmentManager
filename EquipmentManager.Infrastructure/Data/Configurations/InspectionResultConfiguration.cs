using EquipmentManager.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EquipmentManager.Infrastructure.Data.Configurations;

public class InspectionResultConfiguration : IEntityTypeConfiguration<InspectionResult>
{
    public void Configure(EntityTypeBuilder<InspectionResult> builder)
    {
        builder.HasKey(ir => ir.Id);

        builder.HasOne(ir => ir.Inspection)
            .WithOne(i => i.InspectionResult)
            .HasForeignKey<InspectionResult>(ir => ir.InspectionId)
            .OnDelete(DeleteBehavior.NoAction);
    }
}
