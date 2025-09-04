using System.ComponentModel.DataAnnotations;

namespace Game_zone.Models
{
    public class Game : BaseEntity
    {
        public string Description { get; set; } = null!;

        public string Cover { get; set; } = null!;

        public int CategoryId { get; set; } // FK from Category
        public Category category { get; set; } = default!;  // relation many (Game ) to one (Category)

        public ICollection<GameDevice> gameDevices { get; set; } = new List<GameDevice>(); // many to many relationship from device to game and table Game Device is immediate for this two class
   
    }
}
