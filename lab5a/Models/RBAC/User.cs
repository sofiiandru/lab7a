using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace lab5a.Models.RBAC
{
    internal class User
    {
        public int Id { get; set; }
        public string Name { get; private set; }
        public List<Role> Roles { get; private set; }
        public User(string name, RoleType roleType, int id)
        {
            Id = id;
            Name = name;
            Roles = roleType switch
            {
                RoleType.Guest => new List<Role> { Role.Guest },
                RoleType.Receptionist => new List<Role> { Role.Receptionist },
                RoleType.Manager => new List<Role> { Role.Manager },
                _ => new List<Role>()
            };
            Id = id;
        }
    }
}
