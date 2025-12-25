using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.DTOs
{
    public class IngredientDetailDTO : IngredientDTO
    {
        public int Id { get; set; }
        public int RecipeId { get; set; }
    }
}
