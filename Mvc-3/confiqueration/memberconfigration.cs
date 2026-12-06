using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Mvc_3.entites;

namespace Mvc_3.confiqueration
{
    public class memberconfigration : gymuserconfigration<member>, IEntityTypeConfiguration<member>
    {
        public new void Configure(EntityTypeBuilder<member> builder)
        {
        
            builder.Property(x => x.createdate)
                   .HasColumnName("joindate")
                   .HasDefaultValueSql("GETDATE()");

            base.Configure(builder);   
        }
    }
}
