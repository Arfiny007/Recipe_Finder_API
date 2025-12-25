using BLL.DTOs;
using DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;

namespace BLL
{
    public class Mapping : Profile
    {
        public Mapping() 
        {
            
                
                CreateMap<User, UserDTO>();
                CreateMap<User, UserDetailDTO>()
                    .ForMember(dest => dest.RecipesAuthored, opt => opt.MapFrom(src => src.RecipesAuthored));
                CreateMap<UserRegisterDTO, User>();

                
                CreateMap<Recipe, RecipeDTO>();
                CreateMap<Recipe, RecipeDetailDTO>()
                    .ForMember(dest => dest.AuthorName, opt => opt.MapFrom(src => src.Author.Username))
                    .ForMember(dest => dest.Ingredients, opt => opt.MapFrom(src => src.Ingredients));
                CreateMap<RecipeCreateDTO, Recipe>()
                    .ForMember(dest => dest.Ingredients, opt => opt.MapFrom(src => src.Ingredients));

                
                CreateMap<Ingredient, IngredientDTO>();
                CreateMap<Ingredient, IngredientDetailDTO>();
                CreateMap<IngredientCreateDTO, Ingredient>();
            
        }
    }
}
