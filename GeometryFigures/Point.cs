using System;
using System.Collections.Generic;
using System.Text;

namespace GeometryFigures
{
    public class Point
    {
        public Point(double x, double y)
        {
            X = x;
            Y = y;
        }

        public double X { get; set; }
        public double Y { get; set; }
        public override string ToString()
        {
            return $"X: {X} | Y: {Y}";
        }
    }
}