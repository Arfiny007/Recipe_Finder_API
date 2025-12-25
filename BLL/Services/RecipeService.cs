using AutoMapper;
using BLL.DTOs;
using DAL;
using DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Services
{
    public class RecipeService
    {

        private static IMapper mapper;

        static RecipeService()
        {
            var cfg = new MapperConfiguration(c => c.AddProfile<Mapping>());
            mapper = cfg.CreateMapper();
        }

        public static List<RecipeDTO> GetAll()
        {
            var repo = DataAccess.Recipedata();
            var data = repo.Read();
            return mapper.Map<List<RecipeDTO>>(data);
        }

        public static RecipeDTO GetById(int id)
        {
            var repo = DataAccess.Recipedata();
            var data = repo.Read(id);
            return data == null ? null : mapper.Map<RecipeDTO>(data);
        }

        public static RecipeDTO Create(RecipeCreateDTO dto)
        {
            var entity = mapper.Map<Recipe>(dto); 
            var created = DataAccess.Recipedata().Create(entity);
            return created == null ? null : mapper.Map<RecipeDTO>(created);
        }
        public static RecipeDTO Update(int id, RecipeCreateDTO dto)
        {
            var repo = DataAccess.Recipedata();
            var ex = repo.Read(id);
            if (ex == null) return null;

            
            mapper.Map(dto, ex);

            
            if (dto.Ingredients != null)
            {
                ex.Ingredients.Clear();
                var newIngs = mapper.Map<List<Ingredient>>(dto.Ingredients);
                foreach (var ing in newIngs)
                {
                    ing.RecipeId = ex.Id;
                    ex.Ingredients.Add(ing);
                }
            }

            var updated = repo.Update(ex);
            return updated == null ? null : mapper.Map<RecipeDTO>(updated);
        }

        public static bool Delete(int id)
        {
            
            return DataAccess.Recipedata().Delete(id);
        }


        public static List<RecipeDTO> Search(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword)) return new List<RecipeDTO>();

            var all = DataAccess.Recipedata().Read();
            var filtered = all.Where(r =>
                r.Title.ToLower().Contains(keyword.ToLower()) ||
                r.Description.ToLower().Contains(keyword.ToLower())
            ).ToList();

            return mapper.Map<List<RecipeDTO>>(filtered);
        }

        public static List<RecipeDTO> GetByPrepTime(int maxPrepTime)
        {
            var all = DataAccess.Recipedata().Read();
            var filtered = all.Where(r => r.PrepTime <= maxPrepTime).ToList();
            return mapper.Map<List<RecipeDTO>>(filtered);
        }

    }
}
