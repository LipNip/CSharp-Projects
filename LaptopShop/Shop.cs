using System;
using System.Collections.Generic;
using System.Text;

namespace LaptopShop
{
    public class Shop
    {
        private Laptop[] laptops;

        public Shop(int size)
        {
            laptops = new Laptop[size];
        }

        public Shop(Laptop[] laptops)
        {
            this.laptops = laptops;
        }

        public Laptop this[int index]
        {
            get => laptops[index];
            set
            {
                if (index >= 0 && index < laptops.Length) laptops[index] = value;
                else throw new IndexOutOfRangeException();
            }
        }

        public Laptop this[string vendor]
        {
            get
            {
                Laptop res = laptops.FirstOrDefault(laptop => laptop.Vendor == vendor);
                if (res != null) return res;
                throw new Exception("Not Found!!!");
            }
        }

        public Laptop this[double price]
        {
            get
            {
                Laptop res = laptops.FirstOrDefault(laptop => laptop.Price == price);
                if (res != null) return res;
                throw new Exception("Not Found!!!");
            }
        }
    }
}
