using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LinqDemo
{
   public abstract class Humans
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public string City { get; set; }

        public Humans(string name, int age, string city)
        {
            Name = name;
            Age = age;
            City = city;
        }

        public abstract string RoleDescription();

    }
  
}
