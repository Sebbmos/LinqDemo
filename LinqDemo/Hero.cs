using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LinqDemo
{
    public class Hero : Humans
    {
        public int PowerLevel { get; set;
        }
        public Hero(string name, int age, string city, int powerLevel) : base(name, age, city)
        {
            PowerLevel = powerLevel;

        }

        public override string RoleDescription()
        {
            return "I am a hero";
        }
    }
}
