namespace Service.Models
{
    // Абстрактний базовий клас для всіх типів користувачів
    public abstract class User
    {
        // Id користувача
        public int Id { get; set; }

        private static int _nextId = 1;

        // Ім'я користувача
        public string Name { get; set; }

        // Логін користувача
        public string Login { get; set; }

        // Пароль користувача
        public string Password { get; set; }

        // Ознака блокування користувача адміністратором
        public bool IsBlocked { get; set; }

        public User(string name)
        {
            Id = _nextId++;
            Name = name;
            IsBlocked = false;
        }
    }

    
    
}