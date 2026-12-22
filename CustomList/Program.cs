namespace CustomList
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                MyList<string> planets = new MyList<string>();
                planets.Add("Mercury");
                planets.Add("Venus");
                planets.Add("Earth");
                planets.Add("Mars");
                planets.Add("Jupiter");
                planets.Add("Saturn");
                planets.Add("Pluto");
                planets.Add("Uranus");
                planets.Add("Eris");

                planets.RemoveAt(6);
                planets[7] = "Neptune";

                Console.WriteLine($"Count: {planets.Count} | Capacity: {planets.Capacity}\n");

                foreach (string planet in planets)
                {
                    Console.WriteLine(planet);
                }
            }
            catch (ArgumentOutOfRangeException e)
            {
                Console.WriteLine(e.Message);
            }
        }
    }
}