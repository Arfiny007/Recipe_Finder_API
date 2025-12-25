using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.DTOs
{
    public class IngredientCreateDTO : IngredientDTO
    {
        
        public int? RecipeId { get; set; }
    }
}
