namespace ShopEvents
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Shop shop = new Shop("Walmart");
            Person person = new Person("John", 17);
            Person person1 = new Person("Ann", 22);
      
            person.BuyCigarettes += shop.SellCigarettes;
            person1.BuyCigarettes += shop.SellCigarettes;

            Console.WriteLine(person);
            person.TryBuyCigarettes();
            Console.WriteLine(person1);
            person1.TryBuyCigarettes();
        }
    }
}