namespace Game_zone.Models
{
    public class GameDevice//Immediate table that represent many to many relationship
                           // Game 1 → Many GameDevices
                           // Device 1 → Many GameDevices
    {
        public int GameId { get; set; }

        public Game Game { get; set; } = default!;


        public int DeviceId { get; set; }

        public Device device { get; set; } = default!;


    } 
}
