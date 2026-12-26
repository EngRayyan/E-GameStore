namespace E_GameStore.Dtos
{
    public class LoginDto // This class is used to store the details of the users that are logging in. It contains the email, password, and username properties.
    {
        public string? email { get; set; }
        public string? password { get; set; }
        public string? username { get; set; }
    }
}
