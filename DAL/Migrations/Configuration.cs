namespace DAL.Migrations
{
    using DAL.Models;
    using System;
    using System.Data.Entity;
    using System.Data.Entity.Migrations;
    using System.Linq;

    internal sealed class Configuration : DbMigrationsConfiguration<DAL.Models.RecipeContextt>
    {
        public Configuration()
        {
            AutomaticMigrationsEnabled = false;
        }

        protected override void Seed(DAL.Models.RecipeContextt context)
        {
            //  This method will be called after migrating to the latest version.

            //  You can use the DbSet<T>.AddOrUpdate() helper extension method
            //  to avoid creating duplicate seed data.

            context.Users.AddOrUpdate(
            u => u.Username,
            new User { Username = "admin", Password = "1234", Role = "Admin", Email = "admin@recipe.com" },
            new User { Username = "Arfin", Password = "arfin123", Role = "User", Email = "Arfin@recipe.com" }
        );
            context.SaveChanges();

            var admin = context.Users.FirstOrDefault(u => u.Username == "admin");
            if (admin == null) return;

            context.Recipes.AddOrUpdate(
            r => r.Title,
            new Recipe
            {
                Title = "Pancakes",
                Description = "Fluffy pancakes with milk and eggs",
                PrepTime = 10,
                CookTime = 10,
                AuthorId = admin.Id
            },
            new Recipe
            {
                Title = "Omelette",
                Description = "Simple egg omelette with butter",
                PrepTime = 5,
                CookTime = 5,
                AuthorId = admin.Id
            }
        );
            context.SaveChanges();

            var pancakes = context.Recipes.SingleOrDefault(r => r.Title == "Pancakes");
            var omelette = context.Recipes.SingleOrDefault(r => r.Title == "Omelette");

            if (pancakes != null)
            {
                context.Ingredients.AddOrUpdate(
                    i => new { i.Name, i.RecipeId },
                    new Ingredient { Name = "Flour", Quantity = 100, RecipeId = pancakes.Id },
                    new Ingredient { Name = "Egg", Quantity = 2, RecipeId = pancakes.Id },
                    new Ingredient { Name = "Milk", Quantity = 200, RecipeId = pancakes.Id }
                );
            }

            if (omelette != null)
            {
                context.Ingredients.AddOrUpdate(
                    i => new { i.Name, i.RecipeId },
                    new Ingredient { Name = "Egg", Quantity = 2, RecipeId = omelette.Id },
                    new Ingredient { Name = "Butter", Quantity = 10, RecipeId = omelette.Id }
                );
            }

            context.SaveChanges();

        }  

    }
}
