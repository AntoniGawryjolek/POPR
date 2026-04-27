using System;
using System.Collections.Generic;
using System.Text;

namespace KlasyAbstrakcyjne
{
    internal class Czworoscian : Bryla
    {  
        private double a;
        public Czworoscian(double a) : base(a * Math.Sqrt(6) / 2)
        {
            this.a = a;
        }
        public override double PolePodstawy()
        {
            return (Math.Sqrt(3) * a * a) / 4;
        }
        public override double PoleBoczne()
        {
            return 3 * (a * h) / 2;
        }
    }
}
