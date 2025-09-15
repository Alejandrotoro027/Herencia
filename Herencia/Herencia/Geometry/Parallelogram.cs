using System;

namespace Geometry
{
    public class Parallelogram : Rectangle
    {
        private double _h;
        public double H { get => _h; set => _h = value > 0 ? value : throw new ArgumentException("H > 0"); }

        public Parallelogram(string name, double a, double b, double h) : base(name, a, b)
        {
            H = h;
        }

        public override double GetArea() => B * H;
        public override double GetPerimeter() => 2 * (A + B);
    }
}
