using System;
using System.Collections.Generic;
using System.Text;

namespace GeometryFigures
{
    public abstract class Figure
    {
        protected Figure(ConsoleColor color, double thickness)
        {
            Color = color;
            Thickness = thickness;
        }

        public ConsoleColor Color { get; set; } // enum яке містить список кольорів консолі
        public double Thickness { get; set; }
        public abstract void Draw();
    }
}
