namespace E_GameStore.Dtos
{
    public class RegisterDto // This class is used to store the details of the users that are registering. It contains the username, email, and password properties.
    {
        public string ?username { get; set; }
        public string ?email { get; set; }
        public string ?password { get; set; }

    }
}
