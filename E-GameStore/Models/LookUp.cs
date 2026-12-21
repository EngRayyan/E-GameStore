namespace E_GameStore.Models
{
    public class LookUp // This class is used to store the lookup values for the major and minor categories of the games. It contains the Id, majorId, minorId, and name properties.
    {
        public int Id { get; set; }
        public int majorId { get; set; }
        public int minorId { get; set; }
        public string name { get; set; }
    }
}
