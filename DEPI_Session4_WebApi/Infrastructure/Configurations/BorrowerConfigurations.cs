using DEPI_Session4_WebApi.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DEPI_Session4_WebApi.Infrastructure.Configurations
{
    public class BorrowerConfigurations : IEntityTypeConfiguration<Borrower>
    {
        public void Configure(EntityTypeBuilder<Borrower> builder)
        {
            builder.Property(b => b.Name)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(b => b.MembershipDate)
                .HasColumnType("date");

            builder.HasQueryFilter(b => !b.IsDeleted);
        }
    }
}
