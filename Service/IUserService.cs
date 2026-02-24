using gestion_utilisateurs.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gestion_utilisateurs.Service
{
    public interface IUserService
    {
        public void CreateUser(User user);
        public void UpdateUser(User user);
        public void DeleteUser(long id);
        public User? GetUserById(long id);
        public User? GetUserByEmail(string email);
        public HashSet<User> GetUsers();
    }
}
