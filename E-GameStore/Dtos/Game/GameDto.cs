using E_GameStore.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace E_GameStore.Dtos
{
    public class GameDto
    {
        public long QRCode { get; set; }
        public string? gameName { get; set; }
        public double price { get; set; }
       
        public string? username { get; set; } 

        public string? category { get; set; }
       
    }
}
