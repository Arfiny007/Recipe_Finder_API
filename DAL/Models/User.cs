using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Models
{
    public class User
    {
        public int Id { get; set; }

        [Required, MaxLength(50)]
        public string Username { get; set; } 

        [Required, MaxLength(100)]
        public string Password { get; set; }

        [Required]
        public string Role { get; set; } = "User";

        [EmailAddress]
        public string Email { get; set; }

        public ICollection<Recipe> RecipesAuthored { get; set; } = new List<Recipe>();
    }
}
