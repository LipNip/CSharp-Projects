using System;
using System.Collections.Generic;
using System.Text;

namespace _021_Events.Task1
{
    public class Shop
    {
        public string name;

        public Shop(string name)
        {
            this.name = name;
        }

        //public void SellCigarettes(int age)
        //{
        //    if (age >= 18)
        //    {
        //        Console.WriteLine("Sold");
        //    }
        //    else
        //    {
        //        Console.WriteLine("Rejected");
        //    }
        //}
        public void SellCigarettes(object sender, BuyEventArgs e)
        {
            
            
                if (e.Age >= 18)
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
