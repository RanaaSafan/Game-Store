
using Microsoft.EntityFrameworkCore;

namespace Game_zone.Data.SeedData
{
    public class SeedDevice : IEntityTypeConfiguration<Device>
    {
        public void Configure(EntityTypeBuilder<Device> builder)
        {


            builder.HasData([

                   new Device { Id = 1, Name = "PlayStation", Icon = "bi bi-playstation" },
                   new Device { Id = 2, Name = "xbox", Icon = "bi bi-xbox" },
                   new Device { Id = 3, Name = "Nintendo Switch", Icon = "bi bi-nintendo-switch" },
                   new Device { Id = 4, Name = "PC", Icon = "bi bi-pc-display" }
             ]);
        }
    }
}
