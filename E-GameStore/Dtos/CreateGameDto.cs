namespace E_GameStore.Dtos
{
    public class CreateGameDto // This class is used to store the details of the games that are being created. It contains the gameName and price properties.
    {
        public string gameName { get; set; }
        public double price { get; set; }
        public int? userId { get; set; }
        public int categoryId { get; set; }

    }
}
