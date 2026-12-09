using System;

namespace KT1
{
    public class Complex
    {
        public double Re { get; set; }
        public double Im { get; set; }

        public Complex(double re, double im)
        {
            Re = re;
            Im = im;
        }

        public static Complex operator +(Complex a, Complex b)
            => new Complex(a.Re + b.Re, a.Im + b.Im);

        public static Complex operator -(Complex a, Complex b)
            => new Complex(a.Re - b.Re, a.Im - b.Im);

        public static Complex operator -(Complex a)
            => new Complex(-a.Re, -a.Im);

        public static Complex operator *(Complex a, Complex b)
            => new Complex(a.Re * b.Re - a.Im * b.Im, a.Re * b.Im + a.Im * b.Re);

        public static Complex operator /(Complex a, Complex b)
        {
            if (b.Re == 0 && b.Im == 0)
                throw new DivideByZeroException("Деление на нулевое комплексное число.");
            double denom = b.Re * b.Re + b.Im * b.Im;
            return new Complex((a.Re * b.Re + a.Im * b.Im) / denom, (a.Im * b.Re - a.Re * b.Im) / denom);
        }

        public static bool operator ==(Complex a, Complex b)
        {
            if (ReferenceEquals(a, b)) return true;
            if (a is null || b is null) return false;
            return a.Re == b.Re && a.Im == b.Im;
        }

        public static bool operator !=(Complex a, Complex b) => !(a == b);

        public override bool Equals(object obj)
            => obj is Complex c && this == c;

        public override int GetHashCode()
            => HashCode.Combine(Re, Im);

        public override string ToString()
        {
            if (Im >= 0)
                return $"{Re} + {Im}i";
            return $"{Re} - {-Im}i";
        }
    }
}
