using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Mvc_3.entites;

namespace Mvc_3.confiqueration
{
    public class trainerconfigration : gymuserconfigration<trainer>, IEntityTypeConfiguration<trainer>
    {
        public new void Configure(EntityTypeBuilder<trainer> builder)
        {
            builder.Property(x => x.hiredate)
                   .HasDefaultValueSql("GETDATE()");

            builder.Property(x => x.createdate)
                   .HasDefaultValueSql("GETDATE()");

            base.Configure(builder);
        }
    }
}
