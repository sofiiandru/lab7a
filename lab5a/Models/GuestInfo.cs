using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab5a.Models
{
    internal class GuestInfo
    {
        public string Name { get; private set; }
        public string Phone { get; private set; }
        public int Age { get; private set; }
        public string Gender { get; private set; }

        public GuestInfo(string name, string phone, int age, string gender)
        {
            Name = name;
            Phone = phone;

            Age = age;
            Gender = gender;
        }
    }
}
