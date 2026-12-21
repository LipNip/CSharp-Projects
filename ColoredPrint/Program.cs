namespace ColoredPrint
{
    internal class Program
    {
        static void Print(string str, int color)
        {
            if (color >= (int)Colors.Black && color <= (int)Colors.White)
            {
                Console.ForegroundColor = (ConsoleColor)color;
                Console.WriteLine(str);
                Console.ResetColor();
            }
            else
            {
                throw new ArgumentOutOfRangeException("color", $"From {(int)Colors.Black} to {(int)Colors.White}");  // ArgumentOutOfRangeException перше вказують аргумент а потім текст, інакше виведе (Parameter 'From 0 to 15') (текст як параметр сприймається)
            }
        }
        static void Main(string[] args)
        {
            try
            {
                Console.Write("Enter text: ");
                string text = Console.ReadLine();

                for (int i = 0; i < 16; i++)
                {
                    Print($"{i} - {(Colors)i}", i);
                }
                    
                Console.Write("\nChoose text color: ");
                int color = int.Parse(Console.ReadLine());

                Console.WriteLine("========================================================");
                Print(text, color);
                Console.WriteLine("========================================================");
            }
            catch (Exception e)
            {
                Console.WriteLine("Error: " + e.Message);
            }
        }
    }
}
