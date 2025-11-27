using System.Numerics;

namespace tymakov.Classes
{
    internal class RationalNumbers
    {
        public int Denominator;
        public int Numerator;
        private double Value
        {
            get
            {
                return (double)Numerator / Denominator;
            }
        }

        public RationalNumbers(int denominator, int numerator)
        {
            if (denominator == 0 )
            {
                throw new ArgumentException("Знаменатель не может быть равен нулю!");
            }

            Denominator = denominator;
            Numerator = numerator;
        }

        public static RationalNumbers operator +(RationalNumbers rational1, RationalNumbers rational2)
        {
            return new RationalNumbers(
                rational1.Numerator * rational2.Denominator + rational2.Numerator * rational1.Denominator,
                rational1.Denominator * rational2.Denominator
            );
        }

        public static RationalNumbers operator -(RationalNumbers rational1, RationalNumbers rational2)
        {
            return new RationalNumbers(
                rational1.Numerator * rational2.Denominator - rational2.Numerator * rational1.Denominator,
                rational1.Denominator * rational2.Denominator
            );
        }

        public static RationalNumbers operator /(RationalNumbers rational1, RationalNumbers rational2)
        {
            return new RationalNumbers(
                rational1.Numerator * rational2.Denominator,
                rational1.Denominator * rational2.Numerator
            );
        }

        public static RationalNumbers operator %(RationalNumbers rational1, RationalNumbers rational2)
        {
            return new RationalNumbers(
                rational1.Numerator % rational2.Numerator,
                rational1.Denominator % rational2.Denominator
            );
        }

        public static RationalNumbers operator ++(RationalNumbers rational)
        {
            return new RationalNumbers(rational.Numerator + rational.Denominator, rational.Denominator);
        }

        public static RationalNumbers operator --(RationalNumbers rational)
        {
            return new RationalNumbers(rational.Numerator - rational.Denominator, rational.Denominator);
        }

        public static bool operator ==(RationalNumbers rational1, RationalNumbers rational2)
        {
            if (ReferenceEquals(rational1, rational2)) return true;
            if (rational1 is null || rational2 is null) return false;

            return rational1.Value == rational2.Value;
        }

        public static bool operator !=(RationalNumbers rational1, RationalNumbers rational2)
        {
            return !(rational1 == rational2);
        }

        public static bool operator <(RationalNumbers rational1, RationalNumbers rational2) 
        {
                return rational1.Value < rational2.Value; 
        }
        public static bool operator >(RationalNumbers rational1, RationalNumbers rational2)
        {
            return rational1.Value > rational2.Value;
        }
        public static bool operator <=(RationalNumbers rational1, RationalNumbers rational2)
        {
            return rational1.Value <= rational2.Value;
        }
        public static bool operator >=(RationalNumbers rational1, RationalNumbers rational2)
        {
            return rational1.Value >= rational2.Value;
        }

        public override string ToString()
        {
            return $"{Numerator}/{Denominator}";
        }

        public override bool Equals(object? obj)
        {
            if (obj is RationalNumbers other)
            {
                return this == other;
            }
            return false;
        }

        public override int GetHashCode()
        {
            return Value.GetHashCode();
        }



    }
}
