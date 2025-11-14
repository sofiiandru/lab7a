using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab5a.Models.RBAC
{
    internal class Permission
    {
        public string Code { get; private set; }
        public Permission(string code)
        {
            Code = code;
        }
    }
}
