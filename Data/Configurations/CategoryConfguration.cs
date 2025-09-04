

namespace Game_zone.Data.Configurations
{
    public class CategoryConfguration : IEntityTypeConfiguration<Category>
    {
        public void Configure(EntityTypeBuilder<Category> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Name)
                .HasMaxLength(256);

            
         
        }
    }
}
