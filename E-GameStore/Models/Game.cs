using System.ComponentModel.DataAnnotations.Schema;

namespace E_GameStore.Models
{
    public class Game // This class is used to store the details of the games. It contains the QRCode, gameName, price, userId, categoryId, and their respective navigation properties.
    {
        public long QRCode { get; set; }
        public string? gameName { get; set; }
        public double price { get; set; }
        [ForeignKey("Users")]
        public int? userId { get; set; } // it is nullable because not all games have a user, then the userId will be set after the user buys the game.
        public User? user { get; set; }
        [ForeignKey("Categories")]
        public int? categoryId { get; set; }
        public LookUp? category { get; set; }
    }
}
