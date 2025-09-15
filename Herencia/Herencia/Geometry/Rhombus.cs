using System;

namespace Geometry
{
    public class Rhombus : Square
    {
        private double _d1, _d2;
        public double D1 { get => _d1; set => _d1 = value > 0 ? value : throw new ArgumentException("D1 > 0"); }
        public double D2 { get => _d2; set => _d2 = value > 0 ? value : throw new ArgumentException("D2 > 0"); }

        public Rhombus(string name, double a, double d1, double d2) : base(name, a)
        {
            D1 = d1;
            D2 = d2;
        }

        public override double GetArea() => (D1 * D2) / 2;
        public override double GetPerimeter() => 4 * A;
    }
}
