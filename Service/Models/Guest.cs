using Service.Models;

namespace Service.Models
{
    public class Guest : User
    {
        public Guest(string name = "Guest") : base(name) { }

        public bool ViewServices()
        {
            return true;
        }

        public bool SearchServices(string keyword)
        {
            return !string.IsNullOrWhiteSpace(keyword);
        }

        public ClientUser Register(string name, string login, string password)
        {
            if (string.IsNullOrWhiteSpace(name) ||
                string.IsNullOrWhiteSpace(login) ||
                string.IsNullOrWhiteSpace(password))
                return null;

            return new ClientUser(name)
            {
                Login = login,
                Password = password
            };
        }
    }
}