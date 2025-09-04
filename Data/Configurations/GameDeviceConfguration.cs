
namespace Game_zone.Data.Configurations
{
    public class GameDeviceConfguration : IEntityTypeConfiguration<GameDevice>
    {
        public void Configure(EntityTypeBuilder<GameDevice> builder)
        {
          builder.HasKey(x=> new {x.GameId,x.DeviceId});


            builder.HasOne(c => c.Game)  // many GameDevice to one Game relationship i put rel. in class is many
                 .WithMany(d => d.gameDevices)
                 .HasForeignKey(d => d.GameId);
            
            builder.HasOne(gd=>gd.device)  // many GameDevice to one device relationship i put rel. in class is many
                .WithMany()
                .HasForeignKey(d => d.DeviceId);
        }
    }
}
