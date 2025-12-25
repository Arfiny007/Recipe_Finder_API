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
    public class UserService
    {
        private static IMapper mapper;

        static UserService()
        {
            var cfg = new MapperConfiguration(c => c.AddProfile<Mapping>());
            mapper = cfg.CreateMapper();
        }

        public static List<UserDTO> GetAll()
        {
            var data = DataAccess.Userdata().Read();
            return mapper.Map<List<UserDTO>>(data);
        }

        public static UserDTO GetById(int id)
        {
            var data = DataAccess.Userdata().Read(id);
            return data == null ? null : mapper.Map<UserDTO>(data);
        }

        
        public static UserDTO Register(UserRegisterDTO dto)
        {
            var entity = mapper.Map<User>(dto);     
            var created = DataAccess.Userdata().Create(entity);
            return created == null ? null : mapper.Map<UserDTO>(created);
        }

     
        public static UserDTO Update(int id, UserDTO dto)
        {
            var repo = DataAccess.Userdata();
            var ex = repo.Read(id);
            if (ex == null) return null;

            ex.Username = dto.Username;
            ex.Email = dto.Email;
            ex.Role = dto.Role;

            var updated = repo.Update(ex);
            return updated == null ? null : mapper.Map<UserDTO>(updated);
        }

        public static bool Delete(int id) => DataAccess.Userdata().Delete(id);

       
        public static UserDTO Login(UserLoginDTO dto)
        {
            var all = DataAccess.Userdata().Read();
            var user = all.FirstOrDefault(u => u.Username == dto.Username && u.Password == dto.Password);
            return user == null ? null : mapper.Map<UserDTO>(user);
        }

        
       
    }
}
