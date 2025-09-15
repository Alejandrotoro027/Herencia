using System;

namespace Geometry
{
    public abstract class GeometricFigure
    {
        public string Name { get; }

        protected GeometricFigure(string name)
        {
            Name = name;
        }

        public abstract double GetArea();
        public abstract double GetPerimeter();

        public override string ToString()
        {
            return $"{Name,-10} => Area.....: {GetArea(),10:0.000000}    Perimeter: {GetPerimeter(),10:0.000000}";
        }
    }
}
