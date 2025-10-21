using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LinqDemo
{
    public class Npc : Humans
    {
        public string Occupation { get; set; }
        public Npc(string name, int age, string city, string occupation) : base(name, age, city)
        {
            Occupation = occupation;
        }

        public override string RoleDescription()
        {
            return $"{Name} works with {Occupation} in {City}";
        }
    }
}
