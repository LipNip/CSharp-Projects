using System;
using System.Collections.Generic;
using System.Text;

namespace ShopEvents
{
    public class Person
    {
        public event MyDelegate BuyCigarettes;
        public Person(string name, double age)
        {
            Name = name;
            Age = age;
        }

        public string Name { get; set; }
        public double Age { get; set; }

        public override string ToString()
        {
            return $"Name : {Name} | Age: {Age}";
        }

        public void TryBuyCigarettes()
        {
            BuyCigarettes?.Invoke(Age);
        }
    }
}
