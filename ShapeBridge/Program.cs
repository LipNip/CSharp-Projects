namespace ShapeBridge
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Shape square = new Square(new DotLine());
                square.Draw(ConsoleColor.Cyan);

                Shape triangle = new Triangle(new DashDotLine());
                triangle.Draw(ConsoleColor.Yellow);

                Shape pentagon = new Pentagon(new DotLine());
                pentagon.Draw(ConsoleColor.Green);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}