namespace Service.Models
{
    public class Guest : User
    {
        public Guest(string name = "Guest") : base(name = "Guest") { }

        // Перегляд списку послуг
        public bool ViewServices()
        {
            return true;
        }

        // Пошук послуг за назвою
        public bool SearchServices(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
                return false;
            
            return true;
        }

        // Реєстрація нового користувача
        public ClientUser Register(string name, string login, string password)
        {
            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
                return null; 

            var clientUser = new ClientUser(name)
            {
                Login = login,
                Password = password
            };

            return clientUser;
        }
    }
}