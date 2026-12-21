using System;
using System.Collections.Generic;
using System.Text;

namespace GeometryFigures
{
    public class Line : Figure, IMove
    {
        public Line(Point start, Point end, ConsoleColor color, double thickness)
            : base(color, thickness)
        {
            Start = start;
            End = end;
        }

        public Point Start { get; set; }
        public Point End { get; set; }
        public override void Draw()
        {
            Console.ForegroundColor = Color;
            Console.WriteLine($"Line [Thickness: {Thickness} | Start: {Start} | End: {End}]");
            Console.ResetColor();
        }
        public void Down()
        {
            Start.Y--;
            End.Y--;
        }

        public void Left()
        {
            Start.X--;
            End.X--;
        }

        public void Right()
        {
            Start.X++;
            End.X++;
        }

        public void Up()
        {
            Start.Y++;
            End.Y++;
        }
    }
}