
namespace Game_zone.Data.Configurations
{
    public class DeviceConfguration : IEntityTypeConfiguration<Device>
    {
        public void Configure(EntityTypeBuilder<Device> builder)
        {
           builder.HasKey(x => x.Id);

            builder.Property(x => x.Name)
                .HasMaxLength(250);

 
        }
    }
}
