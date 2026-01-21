using GradeX.Domain.Entities.Leaves;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class LeaveConfiguration : IEntityTypeConfiguration<Leave>
{
    public void Configure(EntityTypeBuilder<Leave> builder)
    {
        builder.ToTable("Leaves");

        builder.HasKey(l => l.Id);

        builder.Property(l => l.ReasonAr)
            .HasMaxLength(500);
        builder.Property(l => l.ReasonEN)
        .HasMaxLength(500);

        builder.Property(l => l.FileName)
            .HasMaxLength(255);

        builder.Property(l => l.FilePath)
            .HasMaxLength(500);

    
    }
}
