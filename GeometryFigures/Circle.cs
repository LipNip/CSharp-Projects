using System;
using System.Collections.Generic;
using System.Text;

namespace GeometryFigures
{
    public class Circle : Figure, IMove
    {
        public Circle(Point center, double radius, ConsoleColor color, double thickness)
            : base(color, thickness)
        {
            Center = center;
            Radius = radius;
        }

        public Point Center { get; set; }
        public double Radius { get; set; }
        public override void Draw()
        {
            Console.ForegroundColor = Color;
            Console.WriteLine($"Circle [Thickness: {Thickness} | Center: {Center} | Radius: {Radius}]");
            Console.ResetColor();
        }
        public void Down()
        {
            Center.Y--;
        }

        public void Left()
        {
            Center.X--;
        }

        public void Right()
        {
            Center.X++;
        }

        public void Up()
        {
            Center.Y++;
        }
    }
}