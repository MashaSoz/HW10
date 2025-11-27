using System;
namespace TUMAKOV.CLASS
{
    class Rational
    {
        public int Numerator { get; set; }
        public int Denominator { get; set; }

        public Rational(int numerator, int denominator)
        {
            if (denominator == 0)
                throw new ArgumentException("Знаменатель не может быть равен нулю");

            Numerator = numerator;
            Denominator = denominator;
            Simplify();
        }

        private void Simplify()
        {
            int gcd = GCD(Math.Abs(Numerator), Math.Abs(Denominator));
            Numerator /= gcd;
            Denominator /= gcd;

            if (Denominator < 0)
            {
                Numerator = -Numerator;
                Denominator = -Denominator;
            }
        }

        private int GCD(int a, int b)
        {
            while (b != 0)
            {
                int temp = b;
                b = a % b;
                a = temp;
            }
            return a;
        }

        public static bool operator ==(Rational r1, Rational r2)
        {
            return r1.Numerator == r2.Numerator && r1.Denominator == r2.Denominator;
        }

        public static bool operator !=(Rational r1, Rational r2)
        {
            return !(r1 == r2);
        }

        public static bool operator <(Rational r1, Rational r2)
        {
            return (r1.Numerator * r2.Denominator) < (r2.Numerator * r1.Denominator);
        }

        public static bool operator >(Rational r1, Rational r2)
        {
            return (r1.Numerator * r2.Denominator) > (r2.Numerator * r1.Denominator);
        }

        public static bool operator <=(Rational r1, Rational r2)
        {
            return (r1 < r2) || (r1 == r2);
        }

        public static bool operator >=(Rational r1, Rational r2)
        {
            return (r1 > r2) || (r1 == r2);
        }

        public override bool Equals(object obj)
        {
            if (obj is Rational other)
                return this == other;
            return false;
        }

        public override int GetHashCode()
        {
            return Numerator.GetHashCode() ^ Denominator.GetHashCode();
        }

        public static Rational operator +(Rational r1, Rational r2)
        {
            return new Rational(
                r1.Numerator * r2.Denominator + r2.Numerator * r1.Denominator,
                r1.Denominator * r2.Denominator
            );
        }

        public static Rational operator -(Rational r1, Rational r2)
        {
            return new Rational(
                r1.Numerator * r2.Denominator - r2.Numerator * r1.Denominator,
                r1.Denominator * r2.Denominator
            );
        }

        public static Rational operator ++(Rational r)
        {
            return new Rational(r.Numerator + r.Denominator, r.Denominator);
        }

        public static Rational operator --(Rational r)
        {
            return new Rational(r.Numerator - r.Denominator, r.Denominator);
        }

        public static Rational operator *(Rational r1, Rational r2)
        {
            return new Rational(
                r1.Numerator * r2.Numerator,
                r1.Denominator * r2.Denominator
            );
        }

        public static Rational operator /(Rational r1, Rational r2)
        {
            if (r2.Numerator == 0)
                throw new DivideByZeroException("Деление на ноль");

            return new Rational(
                r1.Numerator * r2.Denominator,
                r1.Denominator * r2.Numerator
            );
        }

        public static Rational operator %(Rational r1, Rational r2)
        {
            if (r2.Numerator == 0)
                throw new DivideByZeroException("Деление на ноль");

            Rational quotient = r1 / r2;
            int wholePart = (int)(float)quotient;
            Rational remainder = r1 - r2 * new Rational(wholePart, 1);

            return remainder;
        }

        public static explicit operator float(Rational r)
        {
            return (float)r.Numerator / r.Denominator;
        }

        public static explicit operator int(Rational r)
        {
            return r.Numerator / r.Denominator;
        }

        public static implicit operator Rational(int value)
        {
            return new Rational(value, 1);
        }

        public override string ToString()
        {
            if (Denominator == 1)
                return Numerator.ToString();
            else
                return $"{Numerator}/{Denominator}";
        }
    }

}
