using gestion_utilisateurs.Model;
using gestion_utilisateurs.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gestion_utilisateurs.Controller
{
    public class UserController
    {
        private readonly UserService _userService;

        public UserController(HashSet<User>? users) { 
            this._userService = new UserService(users); 
        }

        public User CreateUser(long id,  string name, string secondName, string email, string mdp)
        {
            User user = new User(id, name, secondName, email, mdp, DateTime.Now, DateTime.Now, null);
            User? userGotByThisId = GetUserById(id);
            if (userGotByThisId != null)
            {
                throw new Exception("\n Un user avec un tel ID existe déjà");
            }
            else
            {
                _userService.CreateUser(user);
                return user;
            }
        }

        public void DeleteUser(long id)
        {
            _userService.DeleteUser(id);
        }

        public User? GetUserById(long id)
        {
            return _userService.GetUserById(id);
        }

        public HashSet<User> GetUsers()
        {
            return _userService.GetUsers();
        }

        public void UpdateUser(User user)
        {
            if (user != null)
            {
                _userService.UpdateUser(user);
            }
        }

        public User? GetUserByEmail(string email)
        {
            if (email.Contains(".") && email.Contains("@"))
            {
                return _userService.GetUserByEmail(email);
            }
            else
            {
                throw new Exception("Email non valide");
            }
        }
    }
}
