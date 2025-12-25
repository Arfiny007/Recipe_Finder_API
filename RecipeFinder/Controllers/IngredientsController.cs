using BLL.DTOs;
using BLL.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace RecipeFinder.Controllers
{
    public class IngredientsController : ApiController
    {

        [HttpGet]
        [Route("api/ingredients")]
        public HttpResponseMessage GetAll()
        {
            try
            {
                var data = IngredientService.Get();
                return Request.CreateResponse(HttpStatusCode.OK, data);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        
        [HttpGet]
        [Route("api/ingredients/{id}")]
        public HttpResponseMessage GetById(int id)
        {
            try
            {
                var data = IngredientService.GetById(id);
                if (data == null)
                    return Request.CreateResponse(HttpStatusCode.NotFound, "Ingredient not found");

                return Request.CreateResponse(HttpStatusCode.OK, data);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }


        [HttpGet]
        [Route("recipeIngredients/{recipeId:int}")]
        public HttpResponseMessage GetByRecipe(int recipeId)
        {
            try
            {
                var data = IngredientService.GetByRecipe(recipeId);
                if (data == null || data.Count == 0)
                    return Request.CreateResponse(HttpStatusCode.NotFound, "No ingredients found for this recipe");

                return Request.CreateResponse(HttpStatusCode.OK, data);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }


        [HttpPost]
        [Route("recipeIngredients/{recipeId:int}")]
        public HttpResponseMessage Create(int recipeId, [FromBody] IngredientCreateDTO dto)
        {
            try
            {
                if (dto == null)
                    return Request.CreateResponse(HttpStatusCode.BadRequest, "Invalid data");

                var created = IngredientService.Create(recipeId, dto);
                if (created == null)
                    return Request.CreateResponse(HttpStatusCode.BadRequest, "Failed to create ingredient (recipe might not exist)");

                return Request.CreateResponse(HttpStatusCode.Created, created);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }


        [HttpPut]
        [Route("api/ingredients/{id}")]
        public HttpResponseMessage Update(int id, [FromBody] IngredientCreateDTO dto)
        {
            try
            {
                if (dto == null)
                    return Request.CreateResponse(HttpStatusCode.BadRequest, "Invalid data");

                var updated = IngredientService.Update(id, dto);
                if (updated == null)
                    return Request.CreateResponse(HttpStatusCode.NotFound, "Ingredient not found");

                return Request.CreateResponse(HttpStatusCode.OK, updated);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        
        [HttpDelete]
        [Route("api/ingredients/{id}")]
        public HttpResponseMessage Delete(int id)
        {
            try
            {
                var success = IngredientService.Delete(id);
                if (!success)
                    return Request.CreateResponse(HttpStatusCode.NotFound, "Ingredient not found");

                return Request.CreateResponse(HttpStatusCode.OK, "Ingredient deleted successfully");
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }
    }
}
