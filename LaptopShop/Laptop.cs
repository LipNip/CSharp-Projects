using System;
using System.Collections.Generic;
using System.Text;

namespace LaptopShop
{
    public class Laptop
    {
        private string vendor;
        private double price;

        public string Vendor { get => vendor; set => vendor = value; }
        public double Price { get => price; set {
                if (value < 0)
                    throw new Exception("Price cannot be negative!");
                price = value;
            } 
        }

        public Laptop()
        {
            vendor = "No vendor";
            price = 0;
        }
        public Laptop(string vendor, double price)
        {
            Vendor = vendor;
            Price = price;
        }

        public override string ToString()
        {
            return $"Vendor: {vendor} | Price: {price}";
        }
    }
}
