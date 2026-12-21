using System;
using System.Collections.Generic;
using System.Text;

namespace GeometryFigures
{
    public class Triangle : Figure, IMove
    {
        public Triangle(Point[] coordinates, ConsoleColor color, double thickness)
            : base(color, thickness)
        {
            if(coordinates == null || coordinates.Length != 3)
            {
                throw new ArgumentException("Triangle must have exactly 3 coordinates.");
            }
            Coordinates = coordinates;
        }

        public Point[] Coordinates { get; set; }
        public override void Draw()
        {
            Console.ForegroundColor = Color;
            Console.WriteLine($"Triangle [Thickness: {Thickness} | Vertices: {Coordinates[0]}, {Coordinates[1]}, {Coordinates[2]}]");
            Console.ResetColor();
        }
        public void Down()
        {
            for( int i = 0; i < Coordinates.Length; i++ )
            {
                Coordinates[i].Y--;
            }
        }

        public void Left()
        {
            for (int i = 0; i < Coordinates.Length; i++)
            {
                Coordinates[i].X--;
            }
        }

        public void Right()
        {
            for (int i = 0; i < Coordinates.Length; i++)
            {
                Coordinates[i].X++;
            }
        }

        public void Up()
        {
            for (int i = 0; i < Coordinates.Length; i++)
            {
                Coordinates[i].Y++;
            }
        }
    }
}