using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Struct__Indexer__Enum
{
    public struct Circle : IShape
    {
        public double Radius { get; set; }

        public Circle(double radius)
        {
            Radius = radius;
        }

        public void GetArea()
        {
            double area = Math.PI * Math.Pow(Radius, 2);
            Console.WriteLine($"Area of the circle with radius {Radius} is {area:F2}");
        }
    }
}