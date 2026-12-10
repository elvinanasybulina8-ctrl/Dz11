using System;

namespace tumakov11.Attribute
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct, AllowMultiple = true)]
    public class DeveloperInfoAttribute : System.Attribute
    {
        public string DeveloperName { get; }
        public DateTime DevelopmentDate { get; }

        public DeveloperInfoAttribute(string developerName, string developmentDate)
        {
            DeveloperName = developerName;
            DevelopmentDate = DateTime.Parse(developmentDate);
        }
    }

    [DeveloperInfo("Иван Иванов", "2023-10-01")]
    [DeveloperInfo("Алексей Смирнов", "2023-10-15")]
    public class Rational
    {
        private int _numerator;
        private int _denominator;

        public int Numerator
        {
            get
            {
                return _numerator;
            }
            set
            {
                _numerator = value;
            }
        }

        public int Denominator
        {
            get
            {
                return _denominator;
            }
            set
            {
                if (value == 0)
                {
                    throw new ArgumentException("Знаменатель не может быть нулевым.");
                }
                _denominator = value;
            }
        }

        public Rational(int numerator, int denominator)
        {
            if (denominator == 0)
            {
                throw new ArgumentException("Знаменатель не может быть нулевым.");
            }

            Numerator = numerator;
            Denominator = denominator;
        }

        public static implicit operator Rational(string fractionString)
        {
            try
            {
                string[] parts = fractionString.Split('/');
                int numerator = Convert.ToInt32(parts[0]);
                int denominator = Convert.ToInt32(parts[1]);

                return new Rational(numerator, denominator);
            }
            catch
            {
                throw new FormatException("Ошибка формата дроби.");
            }
        }

        public override string ToString()
        {
            return $"{Numerator}/{Denominator}";
        }

        public static explicit operator int(Rational rational)
        {
            return rational.Numerator / rational.Denominator;
        }

        public static explicit operator double(Rational rational)
        {
            return (double)rational.Numerator / rational.Denominator;
        }

        public static Rational operator +(Rational left, Rational right)
        {
            int newNumerator = left.Numerator * right.Denominator + right.Numerator * left.Denominator;
            int newDenominator = left.Denominator * right.Denominator;

            return Reduce(new Rational(newNumerator, newDenominator));
        }

        public static Rational operator -(Rational left, Rational right)
        {
            int newNumerator = left.Numerator * right.Denominator - right.Numerator * left.Denominator;
            int newDenominator = left.Denominator * right.Denominator;

            return Reduce(new Rational(newNumerator, newDenominator));
        }

        public static Rational operator *(Rational left, Rational right)
        {
            int newNumerator = left.Numerator * right.Numerator;
            int newDenominator = left.Denominator * right.Denominator;

            return Reduce(new Rational(newNumerator, newDenominator));
        }

        public static Rational operator /(Rational left, Rational right)
        {
            if (right.Numerator == 0)
            {
                throw new DivideByZeroException("Деление на ноль невозможно.");
            }

            int newNumerator = left.Numerator * right.Denominator;
            int newDenominator = left.Denominator * right.Numerator;

            return Reduce(new Rational(newNumerator, newDenominator));
        }

        public static Rational operator ++(Rational rational)
        {
            return rational + new Rational(1, 1);
        }

        public static Rational operator --(Rational rational)
        {
            return rational - new Rational(1, 1);
        }

        public static bool operator ==(Rational left, Rational right)
        {
            return Equals(left, right);
        }

        public static bool operator !=(Rational left, Rational right)
        {
            return !Equals(left, right);
        }

        public static bool operator >(Rational left, Rational right)
        {
            return left.CompareTo(right) > 0;
        }

        public static bool operator <(Rational left, Rational right)
        {
            return left.CompareTo(right) < 0;
        }

        public static bool operator >=(Rational left, Rational right)
        {
            return left.CompareTo(right) >= 0;
        }

        public static bool operator <=(Rational left, Rational right)
        {
            return left.CompareTo(right) <= 0;
        }

        public int CompareTo(Rational other)
        {
            int leftValue = Numerator * other.Denominator;
            int rightValue = Denominator * other.Numerator;

            return leftValue.CompareTo(rightValue);
        }
        public override bool Equals(object? obj)
        {
            if (obj is Rational other)
            {
                return Numerator * other.Denominator == Denominator * other.Numerator;
            }

            return false;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Numerator, Denominator);
        }

        private static Rational Reduce(Rational rational)
        {
            int gcd = GreatestCommonDivisor(rational.Numerator, rational.Denominator);
            return new Rational(rational.Numerator / gcd, rational.Denominator / gcd);
        }

        private static int GreatestCommonDivisor(int a, int b)
        {
            while (b != 0)
            {
                int temp = b;
                b = a % b;
                a = temp;
            }

            return Math.Abs(a);
        }
    }
}
