namespace GeometryFigures
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Figure[] figures = new Figure[]
                {
                new Line(new Point(0, 0), new Point(5, 5), ConsoleColor.Cyan, 2.3),
                new Triangle(new Point[]{new Point(1, 1), new Point(4, 6), new Point(7, 1)}, ConsoleColor.Yellow, 3.3),
                new Rectangle(new Point[]{new Point(2, 2), new Point(2, 8), new Point(10, 8), new Point(10, 2)}, ConsoleColor.Green, 2.9),
                new Circle(new Point(5, 5), 4.5, ConsoleColor.Magenta, 1.6)
                };
                Console.WriteLine("Initial position of shapes");
                foreach (Figure f in figures)
                {
                    f.Draw();
                }
                Console.WriteLine("\nMoving shapes (up, right)");
                foreach (Figure f in figures)
                {
                    if (f is IMove movableFigure)   // клас Figure не знає про інтерфейс IMove тому без цього на f.Up() буде сваритися. f is IMove перевіряє чи f реалізує IMove, далі створює змінyу movableFigure типу IMove. Через f видно те що є в Figure, через movableFigure те що є в IMove
                    {
                        movableFigure.Up();
                        movableFigure.Right();
                    }
                    f.Draw();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}
