using DAL.Interfaces;
using DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices.ComTypes;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repos
{
    internal class RecipeRepo : repo, IRepo<Recipe, int, Recipe>
    {
        public Recipe Create(Recipe obj)
        {
            context.Recipes.Add(obj);
            if (context.SaveChanges() > 0) return obj;
            return null;
        }

        public bool Delete(int id)
        {
            var ex=Read(id);
            if (ex == null) return false;

            context.Recipes.Remove(ex);
            return context.SaveChanges() > 0;
        }

        public List<Recipe> Read()
        {
            return context.Recipes.ToList();
        }

        public Recipe Read(int id)
        {
            return context.Recipes.Find(id);
        }

        public Recipe Update(Recipe obj)
        {
            var ex = Read(obj.Id);
            if (ex == null) return null; ;
            context.Entry(ex).CurrentValues.SetValues(obj);

            if (context.SaveChanges() > 0) return ex;
            return null;
        }

        public List<Recipe> Search(string keyword)
        {
            return context.Recipes
                          .Where(r => r.Title.Contains(keyword) || r.Description.Contains(keyword))
                          .ToList();
        }
    }
}
