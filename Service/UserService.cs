using gestion_utilisateurs.Model;
using gestion_utilisateurs.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gestion_utilisateurs.Service
{
    public class UserService : IUserService
    {
        private UserRepositoryImpl userRepositoryImpl;
        private HashSet<User> _users;

        public UserService(HashSet<User> users)
        {
            this.userRepositoryImpl = new UserRepositoryImpl(users);
        }

        public void CreateUser(User user)
        {
            userRepositoryImpl.Save(user);   
        }

        public void DeleteUser(long id)
        {
            userRepositoryImpl.Delete(id);
        }

        public User? GetUserByEmail(string email)
        {
            return userRepositoryImpl.getByEMail(email);
        }

        public User? GetUserById(long id)
        {
            return userRepositoryImpl.getById(id);
        }

        public HashSet<User> GetUsers()
        {
            return userRepositoryImpl.getAllUsers();
        }

        public void UpdateUser(User user)
        {
            userRepositoryImpl.Update(user);
        }
    }
}
