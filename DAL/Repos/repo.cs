using DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repos
{
    internal class repo
    {
        internal RecipeContextt context;

        internal repo()
        {
            context = new RecipeContextt();
        }
    }
}
