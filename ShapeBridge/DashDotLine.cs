using System;
using System.Collections.Generic;
using System.Text;

namespace ShapeBridge
{
    public class DashDotLine : LineStyle
    {
        public override string Draw(ConsoleColor color)
        {
            Console.ForegroundColor = color;
            return "-.-.-.-.-";
        }
    }
}
