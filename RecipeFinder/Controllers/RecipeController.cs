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
    public class RecipeController : ApiController
    {
        [HttpGet]
        [Route("api/Recipes")]

        public HttpResponseMessage Recipes()
        {
            try
            {
                var data = RecipeService.GetAll();
                return Request.CreateResponse(HttpStatusCode.OK, data);
            }
            catch(Exception ex)
            { 
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message); 
            }
        }

        [HttpGet]
        [Route("api/Recipes/{id}")]

        public HttpResponseMessage Recipes(int id)
        {
            try
            {
                var data = RecipeService.GetById(id);
                return Request.CreateResponse(HttpStatusCode.OK, data);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [HttpPost]
        [Route("api/Recipes")]
        public HttpResponseMessage Create([FromBody] RecipeCreateDTO recipe)
        {
            try
            {
                if (recipe == null)
                    return Request.CreateResponse(HttpStatusCode.BadRequest, "Invalid recipe data");

                var created = RecipeService.Create(recipe);
                if (created == null)
                    return Request.CreateResponse(HttpStatusCode.BadRequest, "Failed to create recipe");

                return Request.CreateResponse(HttpStatusCode.Created, created);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [HttpPut]
        [Route("api/Recipes/{id}")]
        public HttpResponseMessage Update(int id, [FromBody] RecipeCreateDTO recipe)
        {
            try
            {
                if (recipe == null)
                    return Request.CreateResponse(HttpStatusCode.BadRequest, "Invalid recipe data");

                var updated = RecipeService.Update(id, recipe);
                if (updated == null)
                    return Request.CreateResponse(HttpStatusCode.NotFound, "Recipe not found");

                return Request.CreateResponse(HttpStatusCode.OK, updated);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

      
        [HttpDelete]
        [Route("api/Recipes/{id}")]
        public HttpResponseMessage Delete(int id)
        {
            try
            {
                var success = RecipeService.Delete(id);
                if (!success)
                    return Request.CreateResponse(HttpStatusCode.NotFound, "Recipe not found");

                return Request.CreateResponse(HttpStatusCode.OK, "Recipe deleted successfully");
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [HttpGet]
        [Route("api/recipes/search/{keyword}")]
        public HttpResponseMessage Search(string keyword)
        {
            try
            {
                var data = RecipeService.Search(keyword);
                if (data.Count == 0)
                    return Request.CreateResponse(HttpStatusCode.NotFound, "No recipes found for your search");

                return Request.CreateResponse(HttpStatusCode.OK, data);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }

        }

        [HttpGet]
        [Route("api/recipes/filter/preptime/{maxTime}")]
        public HttpResponseMessage GetByPrepTime(int maxTime)
        {
            try
            {
                var data = RecipeService.GetByPrepTime(maxTime);
                if (data.Count == 0)
                    return Request.CreateResponse(HttpStatusCode.NotFound, "No recipes found under that time");

                return Request.CreateResponse(HttpStatusCode.OK, data);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

    }
}
