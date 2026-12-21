using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;

namespace ShapeBridge
{
    public class DotLine : LineStyle
    {
        public override string Draw(ConsoleColor color)
        {
            Console.ForegroundColor = color;
            return ".........";
        }
    }
}