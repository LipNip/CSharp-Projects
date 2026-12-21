using System;
using System.Collections.Generic;
using System.Text;

namespace _021_Events.Task1
{
    public class Person
    {
        //private MyDelegate1 _buyCigarettes;
        event EventHandler<BuyEventArgs> _BuyEvent;
        public string name;
        public int age;

        public Person(string name, int age)
        {
            this.name = name;
            this.age = age;
        }

        public void TryBuyCigarettes(BuyEventArgs args)
        {
            //_buyCigarettes?.Invoke(age);
            _BuyEvent?.Invoke(this, new BuyEventArgs { Age = this.age});
        }
        public event EventHandler<BuyEventArgs> BuyEvent
        {
            add { _BuyEvent += value; }
            remove { _BuyEvent -= value; }
        }
        //public event MyDelegate1 BuyCigarettes
        //{
        //    add { _buyCigarettes += value;  }
        //    remove { _buyCigarettes -= value; }
        //}
    }
}
