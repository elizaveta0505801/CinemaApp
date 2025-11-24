namespace CinemaApp.Models
{
    namespace CinemaApp.Models
    {
        public class User
        {
            public string Username { get; set; } = string.Empty;
            public string Role { get; set; } = string.Empty; // "Admin" или "Client"

            public User() { }

            public User(string username, string role)
            {
                Username = username;
                Role = role;
            }
        }
    }
}
