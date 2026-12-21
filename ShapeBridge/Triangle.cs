using System;
using System.Collections.Generic;
using System.Text;

namespace ShapeBridge
{
    public class Triangle : Shape
    {
        public Triangle()
        {
        }

        public Triangle(LineStyle implementor) : base(implementor)
        {
        }

        public override void Draw(ConsoleColor color)
        {
            if (implementor == null) { throw new Exception("LineStyle not set"); }

            string line = implementor.Draw(color);
            Console.WriteLine($"Draw Triangle: {line}");
            Console.ResetColor();
        }
    }
}
