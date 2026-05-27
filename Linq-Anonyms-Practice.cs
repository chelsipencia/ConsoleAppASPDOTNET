using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppASPDOTNET
{
    class product
    { 
        public int Id { get; set; }
        public string Name { get; set; }
        public int price { get; set; }
        public  int quantity { get; set; }

    }
    internal class Linq_Anonyms_Practice
    {
        static void Main()
        {
            List<product> products = new List<product>
            {
               new product{ Id = 1, Name = "Laptop", price = 50000, quantity = 10 },
               new product{ Id = 2, Name = "Smartphone", price = 20000, quantity = 20 },
               new product{ Id = 3, Name = "Tablet", price = 15000, quantity = 15 },
               new product{ Id = 4, Name = "Headphones", price = 5000, quantity = 30 },
            };
            var result = products.Select(p => new
            {
                p.Name,
                p.price
            });

            foreach(var item in result)
            {
                Console.WriteLine($"Name: {item.Name}, Price: {item.price}");
            };
        }
    }
}
