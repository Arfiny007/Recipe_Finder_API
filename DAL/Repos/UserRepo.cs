using DAL.Interfaces;
using DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repos
{
    internal class UserRepo : repo, IRepo<User, int, User> 
    {
        public User Create(User obj)
        {
            context.Users.Add(obj);
            return context.SaveChanges() > 0 ? obj : null;
        }

        public bool Delete(int id)
        {
            var ex = Read(id);
            if (ex == null) return false;
            context.Users.Remove(ex);
            return context.SaveChanges()>0;

           
        }

        public List<User> Read()
        {
            return context.Users.ToList();
        }

        public User Read(int id)
        {
            return context.Users.Find(id);
        }

        public User Update(User obj)
        {
            var ex = Read(obj.Id);
            if (ex == null) return null;

            context.Entry(ex).CurrentValues.SetValues(obj);
            return context.SaveChanges() > 0 ? ex : null;
        }
    }
}
