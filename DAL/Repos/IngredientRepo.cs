using DAL.Interfaces;
using DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repos
{
    internal class IngredientRepo : repo, IRepo<Ingredient, int, Ingredient>
    {
        public Ingredient Create(Ingredient obj)
        {
            context.Ingredients.Add(obj);
            if (context.SaveChanges() > 0) return obj;
            return null;
        }

        public bool Delete(int id)
        {
            var ex = Read(id);
            if (ex == null) return false;

            context.Ingredients.Remove(ex);
            return context.SaveChanges() > 0;
        }

        public List<Ingredient> Read()
        {
            return context.Ingredients.ToList();
        }

        public Ingredient Read(int id)
        {
            return context.Ingredients.Find(id);
        }

        public Ingredient Update(Ingredient obj)
        {
            var ex = Read(obj.Id);
            if (ex == null) return null; ;
            context.Entry(ex).CurrentValues.SetValues(obj);

            if (context.SaveChanges() > 0) return ex;            
            return null;
        }

      
    }
}
