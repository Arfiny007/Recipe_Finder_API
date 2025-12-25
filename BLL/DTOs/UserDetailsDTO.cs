using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.DTOs
{
    public class UserDetailDTO : UserDTO
    {
        public int Id { get; set; }
        public List<RecipeDetailDTO> RecipesAuthored { get; set; }
    }
}
