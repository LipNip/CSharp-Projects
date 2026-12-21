using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;

namespace ShapeBridge
{
    public class Pentagon : Shape
    {
        public Pentagon()
        {
        }

        public Pentagon(LineStyle implementor) : base(implementor)
        {
        }

        public override void Draw(ConsoleColor color)
        {
            if (implementor == null) { throw new Exception("LineStyle not set"); }

            string line = implementor.Draw(color);
            Console.WriteLine($"Draw Pentagon: {line}");
            Console.ResetColor();
        }
    }
}
