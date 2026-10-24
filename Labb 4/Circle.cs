using System;
using System.Collections.Generic;
using System.Text;

namespace Labb_4
{
    internal class Circle
    {
        public int _Radius { get; set; }

        public Circle(int _radius)
        {
            _Radius = _radius;
        }

        public double GetArea()
        {
            return Math.PI * _Radius * _Radius;
        }
    }

}
