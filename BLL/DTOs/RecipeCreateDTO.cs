using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.DTOs
{
    public class RecipeCreateDTO : RecipeDTO
    {
        public int AuthorId { get; set; }
        public List<IngredientCreateDTO> Ingredients { get; set; }
    }
}
