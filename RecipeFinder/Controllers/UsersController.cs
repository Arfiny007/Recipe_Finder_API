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
    
    public class UsersController : ApiController
    {
        
        [HttpGet]
        [Route("api/users")]
        public HttpResponseMessage GetAll()
        {
            try
            {
                var data = UserService.GetAll();
                return Request.CreateResponse(HttpStatusCode.OK, data);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

     
        [HttpGet]
        [Route("api/users/{id}")]
        public HttpResponseMessage GetById(int id)
        {
            try
            {
                var data = UserService.GetById(id);
                if (data == null) return Request.CreateResponse(HttpStatusCode.NotFound, "User not found");
                return Request.CreateResponse(HttpStatusCode.OK, data);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        
        [HttpPost]
        [Route("api/users/register")]
        public HttpResponseMessage Register([FromBody] UserRegisterDTO dto)
        {
            try
            {
                if (dto == null) return Request.CreateResponse(HttpStatusCode.BadRequest, "Invalid data");

                var created = UserService.Register(dto);
                if (created == null) return Request.CreateResponse(HttpStatusCode.BadRequest, "Registration failed or username exists");

                return Request.CreateResponse(HttpStatusCode.Created, created);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        
        [HttpPost]
        [Route("api/users/login")]
        public HttpResponseMessage Login([FromBody] UserLoginDTO dto)
        {
            try
            {
                if (dto == null) return Request.CreateResponse(HttpStatusCode.BadRequest, "Invalid credentials");

                var user = UserService.Login(dto);
                if (user == null) return Request.CreateResponse(HttpStatusCode.Unauthorized, "Invalid username or password");

                return Request.CreateResponse(HttpStatusCode.OK, user);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        
        [HttpPut]
        [Route("api/users/{id}")]
        public HttpResponseMessage Update(int id, [FromBody] UserDTO dto)
        {
            try
            {
                if (dto == null) return Request.CreateResponse(HttpStatusCode.BadRequest, "Invalid data");

                var updated = UserService.Update(id, dto);
                if (updated == null) return Request.CreateResponse(HttpStatusCode.NotFound, "User not found");

                return Request.CreateResponse(HttpStatusCode.OK, updated);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        
        [HttpDelete]
        [Route("api/users/{id}")]
        public HttpResponseMessage Delete(int id)
        {
            try
            {
                var ok = UserService.Delete(id);
                if (!ok) return Request.CreateResponse(HttpStatusCode.NotFound, "User not found");

                return Request.CreateResponse(HttpStatusCode.OK, "User deleted successfully");
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        
        

        
    }
}
