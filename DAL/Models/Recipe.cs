using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Models
{
    public class Recipe
    {
        public int Id { get; set; }
        [Required, MaxLength(120)]
        public string Title { get; set; }
        [MaxLength(1200)]
        public string Description { get; set; } 
        public int PrepTime { get; set; }
        public int CookTime { get; set; }

        [ForeignKey("Author")]
        public int AuthorId { get; set; }

        public virtual User Author { get; set; }

        public virtual ICollection<Ingredient> Ingredients { get; set; }

        public Recipe() {
            Ingredients = new List<Ingredient>();
        }
    }
}
