using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Mvc_3.entites;

namespace Mvc_3.confiqueration
{
    public class sessionconfigration : IEntityTypeConfiguration<session>
    {
        public void Configure(EntityTypeBuilder<session> builder)
        {
            builder.Property(x => x.createdate)
                   .HasDefaultValueSql("GETDATE()");

            builder.ToTable(t =>
            {
                t.HasCheckConstraint("sessioncapacity", "capacity between 1 and 25");
                t.HasCheckConstraint("sessionenddate", "enddate > startdate");
            });

            
            builder.HasOne(x => x.onetrainer)
                   .WithMany(x => x.manysession)
                   .HasForeignKey(x => x.trainerid)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
