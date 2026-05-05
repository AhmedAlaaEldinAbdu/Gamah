using GradeX.Domain.Entities.Parents;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GradeX.Infrastructure.Persistence.Configurations.Parents
{
    public class ParentContractConfiguration : IEntityTypeConfiguration<ParentContract>
    {
        public void Configure(EntityTypeBuilder<ParentContract> builder)
        {
            builder.ToTable("ParentContracts");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.IsSigned)
                .IsRequired()
                .HasDefaultValue(false);

            builder.Property(x => x.SignedAt)
                .IsRequired(false);

            builder.Property(x => x.ContractPdfUrl)
                .IsRequired(false)
                .HasMaxLength(500);

            builder.Property(x => x.ContractNumber)
                .IsRequired(false)
                .HasMaxLength(100);


            builder.HasOne(x => x.Parent)
                .WithMany(p => p.ParentContracts)
                .HasForeignKey(x => x.ParentId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Student)
                .WithMany(s => s.ParentContracts)
                .HasForeignKey(x => x.StudentId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(x => x.ParentId);
            builder.HasIndex(x => x.StudentId);
            builder.HasIndex(x => x.ContractNumber).IsUnique();
        }
    }
}