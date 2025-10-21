using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LinqDemo
{
    public class Villian : Humans
    {
        public string EvilPlan { get; set; }
        public Villian(string name, int age, string city, string evilPlan) : base(name, age, city)
        {
            EvilPlan = evilPlan;

        }

        public override string RoleDescription()
        {
            return "I am a villain";
        }
    }
}
