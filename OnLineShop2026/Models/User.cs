namespace OnLineShop2026.Models
{
    public class User
    {
        public Guid UserId { get; set; }
        public string Name { get; set; }
        public string Surname { get; set; }
        public string Email { get; set; }
        public string UserIcon { get; set; }

        public User(string name, string surname, string email, string userIcon = "/images/snorlax.png")
        {
            UserId = Guid.NewGuid();
            Name = name;
            Surname = surname;
            Email = email;
            UserIcon = userIcon;
        }

    }
}
