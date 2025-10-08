namespace Entities
{
    public class UserModel
    {
        public string Login { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public UserModel(string login, string email, string password)
        {
            Login = login;
            Email = email;
            Password = password;
        }
    }
}
