using System;
using System.Collections.Generic;
using System.Text;

namespace KlasyAbstrakcyjne
{
    abstract class Bryla
    {
        protected double h;
        public Bryla(double h)
        {
            this.h = h;
        }
        public abstract double PolePodstawy();
        public abstract double PoleBoczne();
        public double PoleCalkowite()
        {
            return PolePodstawy() + PoleBoczne();
        }
        public double Objetosc()
        {
            return (PolePodstawy() * h) / 3;
        }
    }
}
