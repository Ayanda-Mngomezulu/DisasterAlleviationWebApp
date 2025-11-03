using Daf.Api.Models;


namespace Daf.Api.Data
    {
        public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
        {
            public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

            public DbSet<Donation> Donations { get; set; }
            public DbSet<Project> Projects { get; set; }
            public DbSet<VolunteerAssignment> VolunteerAssignments { get; set; }
            public DbSet<Report> Reports { get; set; }

        internal async Task SaveChangesAsync()
        {
            throw new NotImplementedException();
        }
    }

    public class IdentityDbContext<T>
    {
    }

    public class DbSet<T>
    {
        internal object Select(Func<object, object> value)
        {
            throw new NotImplementedException();
        }

        internal object Where(Func<object, object> value)
        {
            throw new NotImplementedException();
        }
    }
}


