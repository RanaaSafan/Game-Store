namespace Game_zone.Models
{
    public class Device:BaseEntity
    {
        public string Icon { get; set; } = null!;

        public ICollection<GameDevice> GameDevices { get; set; } = new List<GameDevice>();

    }
}
