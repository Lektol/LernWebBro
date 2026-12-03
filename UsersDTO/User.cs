using System.ComponentModel.DataAnnotations;

namespace LernWebBro.UsersDTO
{
    public class User
    {
        public User(string name, int age, string email, string password, string id)
        {
            Name = name;
            Age = age;
            Email = email;
            Password = password;
            Id = id;
        }
        public string Name { get; set; } = string.Empty;
        public int Age { get; set; }
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string Id { get; set; } = string.Empty;
    }
}
