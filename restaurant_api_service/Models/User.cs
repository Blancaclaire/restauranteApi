using System.ComponentModel.DataAnnotations;

namespace RestauranteAPI.Models; 

public class User
    {
        public int UserId { get; set; }
        public string UserName { get; set; }
        public string Email { get; set; }
        public string Password { get; set; } //SHA256 hashed_password
        public string Role { get; set; }
}

