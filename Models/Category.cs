using System.Collections;

namespace Game_zone.Models
{
    public class Category:BaseEntity   
    {
        public ICollection<Game> Games { get; set; } = new List<Game>(); // 1 of catergory have many games
    }
}
