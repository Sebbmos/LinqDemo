using System.ComponentModel.DataAnnotations;
using System.Net.Cache;

namespace LinqDemo
{
    internal class Program
    {
        static void Main(string[] args)
        {
     

            //Where Statement


            //var adults = human.Where(h => h.Age >= 18);
            //foreach (Humans h in adults)
            //{
            //    Console.WriteLine(h.Name);
            //}

            // Order by
            //var sorted = human.OrderBy(h => h.Age);
            //foreach (Humans h in sorted)
            //{
            //    Console.WriteLine($"{h.Name} {h.Age} {h.City}");
            //}

            //// Order by Reverse
            //var sorted1 = human.OrderByDescending(h => h.Age);
            //foreach (Humans h in sorted1)
            //{
            //    Console.WriteLine($"{h.Name} {h.Age} {h.City}");
            //}

            //Only Names
            //var names = human.Select(h => h.Name);
            //foreach (var name in names)
            //{
            //    Console.WriteLine(name);
            //}

            //Distinct

            //var cities = human.Select(h => h.City).Distinct();
            //foreach (var c in cities)
            //{
            //    Console.WriteLine(c);
            //}

            //Count 
            //var numberOfGothenburgians = human.Count(h => h.City == "Göteborg");
            //Console.WriteLine(numberOfGothenburgians);

            //first of

            //var firstGothenburgian = human.First(h => h.City == "Göteborg");
            //Console.WriteLine(firstGothenburgian.Name);

            //default

            //var notFound = human.FirstOrDefault(h => h.City == "Gävle");
            //Console.WriteLine(notFound);

            //Any bool check

            //var hasChildren = human.Any(h => h.Age >= 18);
            //Console.WriteLine(hasChildren);

            //All bool check

            //var isEveryOneAdult = human.All(h => h.Age >= 18);
            //Console.WriteLine(isEveryOneAdult);


            //Dictionary 
            //Dictionary<string, int> ages = new Dictionary<string, int>();
            //ages["Kassuar"] = 23;
            //ages["William"] = 58;
            //ages["Alina"] = 76;


            //Group by

            //var groupByCity = human.GroupBy(h => h.City);
            //foreach (var group in groupByCity)
            //{
            //    Console.WriteLine(group.Key);
            //    foreach (var humans in group)
            //    {
            //        Console.WriteLine($"{humans.Name},{humans.Age}");
            //    }
            //}

            // TOP 3

            //var top3 = human.OrderBy(p => p.Age).Take(3);
            //foreach (var h in top3)
            //{
            //    Console.WriteLine(h.Name);
            //}

            // SKIP 2

            //var skip2 = human.OrderBy(s => s.Age).Skip(2);
            //foreach (var h in skip2)
            //{
            //    Console.WriteLine(h.Name);
            //}

            //var result = human.Where
            //    (h => h.City == "Göteborg" && h.Age >= 25)
            //    .OrderBy(h => h.Name)
            //    .ToList();

            //foreach (var h in result)
            //{
            //    Console.WriteLine($"{h.Name} {h.Age}");
            //}
                
        }
    }
}
