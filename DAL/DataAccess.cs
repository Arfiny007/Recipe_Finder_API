using DAL.Interfaces;
using DAL.Models;
using DAL.Repos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class DataAccess
    {
        public static IRepo<User, int, User> Userdata()
        {
            return new UserRepo();
        }

        public static IRepo<Recipe, int, Recipe> Recipedata()
        {
            return new RecipeRepo();

        }

        public static IRepo<Ingredient, int, Ingredient> Ingredientdata()
        {
            return new IngredientRepo();
        }
    }
}
