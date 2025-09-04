
using System.Reflection;

namespace Game_zone.Data.Contexts
{
    public class ApplicationsDbContexts:DbContext // عشان يربطنا بالداتا بيز 
    {
        public ApplicationsDbContexts(DbContextOptions<ApplicationsDbContexts> options): base(options) 
        { }

        public DbSet<Game> Games { get; set; }

        public DbSet<Category> Categories { get; set; }

        public DbSet<Device> Devices { get; set; }

        public DbSet<GameDevice> GameDevices { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
          


            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationsDbContexts).Assembly);
        }

    }
}
