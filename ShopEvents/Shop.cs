using System;
using System.Collections.Generic;
using System.Text;

namespace ShopEvents
{
    public class Shop
    {
        public Shop(string name)
        {
            Name = name;
        }

        public string Name { get; set; }
        
        public override string ToString()
        {
            return $"Name : {Name}";
        }

        public void SellCigarettes(double age)
        {
            if(age >= 18)
            {
                Console.WriteLine("Sold");
            }
            else
            {
                Console.WriteLine("Rejected");
            }
        }
    }
}