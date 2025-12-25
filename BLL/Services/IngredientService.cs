using AutoMapper;
using BLL.DTOs;
using DAL.Models;
using DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Services
{
    public class IngredientService
    {
        public static IMapper mapper;
     

        static IngredientService()
        {
            var cfg = new MapperConfiguration(c => c.AddProfile<Mapping>());
            mapper = cfg.CreateMapper();
        }


        public static List<IngredientDetailDTO> Get()
        {
            var data = DataAccess.Ingredientdata().Read();
            return mapper.Map<List<IngredientDetailDTO>>(data);
        }

        public static IngredientDetailDTO GetById(int id)
        {
            var data = DataAccess.Ingredientdata().Read(id);
            return data == null ? null : mapper.Map<IngredientDetailDTO>(data);
        }

        public static List<IngredientDetailDTO> GetByRecipe(int recipeId)
        {
            
            var all = DataAccess.Ingredientdata().Read();
            var filtered = all.Where(i => i.RecipeId == recipeId).ToList();
            return mapper.Map<List<IngredientDetailDTO>>(filtered);
        }

        public static IngredientDetailDTO Create(int recipeId, IngredientCreateDTO dto)
        {
            
            if (DataAccess.Recipedata().Read(recipeId) == null) return null;

            var entity = mapper.Map<Ingredient>(dto);
            entity.RecipeId = recipeId;

            var created = DataAccess.Ingredientdata().Create(entity);
            return created == null ? null : mapper.Map<IngredientDetailDTO>(created);
        }

        public static IngredientDetailDTO Update(int id, IngredientCreateDTO dto)
        {
            var repo = DataAccess.Ingredientdata();
            var ex = repo.Read(id);
            if (ex == null) return null;

            mapper.Map(dto, ex); 
            var updated = repo.Update(ex);
            return updated == null ? null : mapper.Map<IngredientDetailDTO>(updated);
        }

        public static bool Delete(int id)
        {

            return DataAccess.Ingredientdata().Delete(id);
        }
    }
}
