using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Mvc_3.entites;

namespace Mvc_3.confiqueration
{
    public class planconfigration : IEntityTypeConfiguration<plan>
    {
        public void Configure(EntityTypeBuilder<plan> builder)
        {
            builder.Property(x => x.createdate)
                   .HasDefaultValueSql("GETDATE()");

            builder.Property(x => x.price)
                   .HasPrecision(10, 2);

            builder.ToTable(t =>
                t.HasCheckConstraint("plandurationdays", "durationdays between 1 and 365"));
        }
    }
}
