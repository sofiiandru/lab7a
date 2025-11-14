using lab5a.Models.RBAC;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab5a.Services
{
    internal class AuthorizationService
    {
        public bool CheckPermission(User user, string permissionCode)
        {
            return user.Roles.Any(role => role.HasPermission(permissionCode));
        }
    }
}
