using HRTEST.Data.Context;
using HRTEST.Models.Entity;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRTEST.Services
{
    public class UsersServices
    {
        private readonly HRContext _context = new HRContext();

        public UsersServices() { 
        //{ var conn = new DbContextOptionsBuilder<HRContext>()
        //        .UseSqlServer("Data Source=PCDEV\\PCDEV;Initial Catalog=hr-db; Trusted_Connection=True;TrustServerCertificate=True")
        //    .Options;
        //    _context = new HRContext(conn);
        }

        public User Login(string username, string password)
        {
            var user = _context.Users
                .FirstOrDefault(u => u.UserName == username && u.Password == password);
            if (user == null) {
               return null;
            }
            return user;
        }
    }
}
