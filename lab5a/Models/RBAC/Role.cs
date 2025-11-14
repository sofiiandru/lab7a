using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab5a.Models.RBAC
{
    internal class Role
    {
        public string Type { get; set; }
        public List<Permission> Permissions { get; set; }

        public Role(string type, List<Permission> permissions)
        {
            Type = type;
            Permissions = permissions;
        }
        public bool HasPermission(string code) => Permissions.Any(p => p.Code == code);

        public static Role Guest => new Role("Guest", new List<Permission>
        {
            new Permission("VIEW_BOOKINGS"),
            new Permission("BOOK_ROOM")
        });
        public static Role Receptionist => new Role("Receptionist", new List<Permission>
        {
            new Permission("BOOK_ROOM"),
            new Permission("CANCEL_BOOKING")
        });
        public static Role Manager => new Role("Manager", new List<Permission>
        {
            new Permission("BOOK_ROOM"),
            new Permission("CANCEL_BOOKING"),
            new Permission("VIEW_REPORTS")
        });

    }
    internal enum RoleType
    {
        Guest,
        Receptionist,
        Manager
    }
}


