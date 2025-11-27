namespace tymakov.Classes
{
    internal class ComplexNumbers
    {
        public double Real ;
        public double Imaginary;

        public ComplexNumbers(double real, double imaginary)
        {
            Real = real;
            Imaginary = imaginary;
        }

        public static ComplexNumbers operator +(ComplexNumbers a, ComplexNumbers b)
        {
            return new ComplexNumbers(a.Real +  b.Real, a.Imaginary + b.Imaginary);
        }
        
        public static ComplexNumbers operator -(ComplexNumbers a, ComplexNumbers b)
        {
            return new ComplexNumbers(a.Real -  b.Real, a.Imaginary - b.Imaginary);
        }

        public static ComplexNumbers operator *(ComplexNumbers a, ComplexNumbers b)
        {
            return new ComplexNumbers(a.Real * b.Real - a.Imaginary * b.Imaginary, a.Real * b.Imaginary + a.Imaginary * b.Real);
        }

        public static bool operator ==(ComplexNumbers a, ComplexNumbers b)
        {
            if (ReferenceEquals(a, b)) return true;
            if (a is null || b is null) return false;

            return a.Real == b.Real && a.Imaginary == b.Imaginary;
        }

        public static bool operator !=(ComplexNumbers a, ComplexNumbers b)
        {
            return !(a == b);
        }

        public override bool Equals(object? obj)
        {
            if (obj is ComplexNumbers other)
            {
                return this == other;
            }
            return false;
        }
        public override int GetHashCode()
        {
            return HashCode.Combine(Real, Imaginary);
        }

        public override string ToString()
        {
            return $"{Real} + {Imaginary}i";
        }
    }
}
