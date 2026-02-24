using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gestion_utilisateurs.Model
{
    public class User
    {
        private long _Id;
        private string _Name;
        private string _Surname;
        private string _Email;
        private string _Password;
        private DateTime _Created;
        private DateTime _Updated;
        private DateTime? _Deleted;

        public User(long Id, string name, string surname, string email, string password, DateTime created, DateTime updated, DateTime? deleted)
        {
            _Id = Id;
            _Name = name;
            _Surname = surname;
            _Email = email;
            _Password = password;
            _Created = created;
            _Updated = updated;
            _Deleted = deleted;
        }

        public long Id { get { return _Id; } set { _Id = value; }}
        public string Name { get { return _Name; } set { _Name = value; } }
        public string Surname {  get { return _Surname; } set { _Surname = value; }}
        public string Email { get { return _Email; } set { _Email = value; }}
        public string Password { get { return _Password; } set { _Password = value; }}
        public DateTime Created { get { return _Created; } set { _Created = value; }}
        public DateTime Update { get { return _Updated; } set { _Updated = value; }}
        public DateTime? Deleted { get { return _Deleted; } set { _Deleted = value; }}

        public override string ToString()
        {
            return $"Id: {Id} Name: {Name} {Surname} Email: {Email} Password: {Password}";
        }
    }
}
