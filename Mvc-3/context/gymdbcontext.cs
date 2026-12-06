using Microsoft.EntityFrameworkCore;
using System.Reflection;
using Mvc_3.entites;

namespace Mvc_3.context
{
    public class gymdbcontext: DbContext
    {
        public gymdbcontext(DbContextOptions<gymdbcontext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }

        #region dbsets
        public DbSet<member> members { get; set; }
        public DbSet<trainer> trainers { get; set; }
        public DbSet<session> sessions { get; set; }
        public DbSet<plan> plans { get; set; }
        public DbSet<membership> memberships { get; set; }
        #endregion
    }
}
