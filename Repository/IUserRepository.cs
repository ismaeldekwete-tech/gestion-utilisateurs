using gestion_utilisateurs.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gestion_utilisateurs.Repository
{
    public interface IUserRepository
    {
        public HashSet<User> getAllUsers();
        public User? getById(long id);
        public User? getByEMail(string email);
        public void Delete(long id);
        public void Update(User user);
        public void Save(User user);
    }
}
