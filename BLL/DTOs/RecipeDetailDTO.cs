using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.DTOs
{
    
        public class RecipeDetailDTO : RecipeDTO
        {
            public int Id { get; set; }
            public string AuthorName { get; set; }
            public List<IngredientDetailDTO> Ingredients { get; set; }
        }
    
}
