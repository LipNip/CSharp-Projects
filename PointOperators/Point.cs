using System;
using System.Collections.Generic;
using System.Text;

namespace PointOperators
{
    public class Point
    {
        public double X { get; set; }
        public double Y { get; set; }

        public Point()
        {
            X = 0;
            Y = 0;
        }

        public Point(double x, double y)
        {
            X = x;
            Y = y;
        }

        public static double operator -(Point p1, Point p2)
        {
            return Math.Sqrt(Math.Pow(p2.X - p1.X, 2) + Math.Pow(p2.Y - p1.Y, 2));
        }

        public static bool operator ==(Point p1, Point p2)
        {
            return p1.X == p2.X && p1.Y == p2.Y;
        }

        public static bool operator !=(Point p1, Point p2)
        {
            return !(p1 == p2);
        }

        public static Point operator ++(Point p)
        {
            return new Point(p.X + 1, p.Y + 1);
        }

        public static Point operator --(Point p)
        {
            return new Point(p.X - 1, p.Y - 1);
        }
        public override string ToString()
        {
            return $"({X}; {Y})";
        }
    }
}
