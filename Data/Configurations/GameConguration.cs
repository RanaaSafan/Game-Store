using Game_zone.Models;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Game_zone.Data.Configurations
{
    public class GameConguration : IEntityTypeConfiguration<Game>
    {
        public void Configure(EntityTypeBuilder<Game> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(g => g.Name)
                .HasMaxLength(250);

            builder.Property(g => g.Description)
              .HasMaxLength(2550);

            builder.Property(g => g.Cover)
              .HasMaxLength(250);

            builder.HasOne(C => C.category) // one(category) to many (Game) --> ( Id ) of Game put in as (fk) in Category
                   .WithMany(G => G.Games)
                   .HasForeignKey(G => G.CategoryId);

            builder.HasMany(g => g.gameDevices)      // Game 1 → Many GameDevices    // Device 1 → Many GameDevices
                .WithOne(gd => gd.Game)
                .HasForeignKey(d => d.GameId);

        }
    }
}
