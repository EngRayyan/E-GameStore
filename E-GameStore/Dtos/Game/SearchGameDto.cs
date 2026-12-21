namespace E_GameStore.Dtos
{
    public class SearchGameDto // This class is used to store the details of the games that are being searched. It contains the QRCode, gameName, price, and categoryId properties.
    {
        public long QRCode { get; set; }
        public string? gameName { get; set; }
        public double price { get; set; }
        public int? categoryId { get; set; }
    }
}
