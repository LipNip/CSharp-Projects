namespace PointOperators
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Point p1 = new Point(12.62, 6.21);
            Point p2 = new Point(3.64, 4.43);
            Point p3 = new Point(27.23, 22.23);

            Console.WriteLine($"Point 1: {p1}");
            Console.WriteLine($"Point 2: {p2}");
            Console.WriteLine($"Point 3: {p3}");

            Console.WriteLine($"\nDistance between p2 and p1: {p2 - p1}");
            Console.WriteLine($"p1 == p3: {p1 == p3}");
            Console.WriteLine($"p1 != p2: {p1 != p2}");

            p1++;
            Console.WriteLine($"Point 1: {p1}");
            p2--;
            Console.WriteLine($"Point 2: {p2}");
        }
    }
}