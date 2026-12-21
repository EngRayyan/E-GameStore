namespace E_GameStore.Models
{
    public class User // This class is used to store the details of the users. It contains the Id, username, email, hashPassword, and isAdmin properties.
    {
        public int Id { get; set; }
        public string username { get; set; }    
        public string email { get; set; }
        public string hashedpassword { get; set; }
        public bool isAdmin { get; set; }
    }
}
