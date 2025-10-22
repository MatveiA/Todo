using System.Reflection;

namespace Entities
{
    public class UserModel
    {
        public string Login { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public byte[] Image { get; set; }
        public UserModel(string login, string email, string password, byte[] image)
        {
            Login = login;
            Email = email;
            Password = password;
            Image = image;
        }
    }
}
