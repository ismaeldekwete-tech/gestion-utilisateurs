using gestion_utilisateurs.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gestion_utilisateurs.Repository
{
    public class UserRepositoryImpl : IUserRepository
    {
        private HashSet<User> _users = new HashSet<User>();
        public UserRepositoryImpl(HashSet<User> users) {
            _users = users;
        }

        public void Delete(long id)
        {
            User? user = _users.FirstOrDefault(x => x.Id == id);
            if (user != null)
            {
                _users.Remove(user);
            }
            else
            {
                Console.WriteLine("Ce user n'existe pas");
            }
        }

        public HashSet<User> getAllUsers()
        {
            return _users;
        }

        public User? getByEMail(string email)
        {
            User? user = _users.FirstOrDefault(x => x.Email == email);
            return user;
        }

        public User? getById(long id)
        {
            User? user = _users.FirstOrDefault(x => x.Id == id);
            return user;
        }

        public void Save(User user)
        {
            _users.Add(user);
        }

        public void Update(User user)
        {
            User? userInDb = _users.FirstOrDefault(x => x.Id == user.Id);
            if (userInDb != null)
            {
                userInDb.Name = user.Name;
                userInDb.Email = user.Email;
                userInDb.Password = user.Password;
                userInDb.Surname = user.Surname;
                userInDb.Update = DateTime.Now;
            }
            else
            {
                Console.WriteLine("Ce user n'existe pas");
            }
        }
    }
}
