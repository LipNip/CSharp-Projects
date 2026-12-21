namespace LaptopShop
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            try
            {
                Shop shop = new Shop(3);
                shop[0] = new Laptop("Apple", 54999.99);
                shop[1] = new Laptop("Dell", 32500.00);
                shop[2] = new Laptop("Lenovo", 28999.50);

                Console.WriteLine(shop[0]);
                Console.WriteLine(shop["Dell"]);
                Console.WriteLine(shop[28999.50]);
                Console.WriteLine(shop["Asus"]);
            }
            catch(Exception ex) 
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}