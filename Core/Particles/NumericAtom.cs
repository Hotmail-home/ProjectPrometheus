using System.Globalization;
using System.Linq;
using ProjectPrometheus.Core.Interfaces;

namespace ProjectPrometheus.Core.Particles
{
    /// <summary>
    /// Represents a numeric information particle containing numbers and mathematical concepts.
    /// </summary>
    public class NumericAtom : IInformationParticle
    {
        public Guid Id { get; }
        public string RawValue { get; }
        public ParticleType Type => ParticleType.Numeric;
        public CultureInfo Culture { get; }
        public EnergyVector TotalEnergy { get; private set; }
        public double NumericValue { get; }
        public NumericFormat Format { get; }
        public bool IsInteger { get; }
        public bool IsNegative { get; }

        public NumericAtom(string rawValue, CultureInfo culture)
        {
            Id = Guid.NewGuid();
            RawValue = string.IsNullOrWhiteSpace(rawValue) ? throw new ArgumentException("Raw value cannot be null or empty", nameof(rawValue)) : rawValue.Trim();
            Culture = culture ?? throw new ArgumentNullException(nameof(culture));
            
            if (!TryParseNumericValue(RawValue, culture, out double numericValue, out NumericFormat format))
            {
                throw new ArgumentException($"Cannot parse numeric value: {rawValue}", nameof(rawValue));
            }
            
            NumericValue = numericValue;
            Format = format;
            IsInteger = Math.Abs(NumericValue - Math.Round(NumericValue)) < double.Epsilon;
            IsNegative = NumericValue < 0;
            
            TotalEnergy = CalculateEnergyVector();
            ValidateIntegrity();
        }

        private EnergyVector CalculateEnergyVector()
        {
            double semanticEnergy = CalculateNumericSemanticEnergy();
            double phoneticEnergy = CalculateNumericPhoneticEnergy();
            double patternEnergy = CalculateNumericPatternEnergy();

            return new EnergyVector(semanticEnergy, phoneticEnergy, patternEnergy);
        }

        private double CalculateNumericSemanticEnergy()
        {
            // Base energy from magnitude
            double magnitudeEnergy = Math.Log(Math.Abs(NumericValue) + 1);
            
            // Special number energy
            double specialEnergy = CalculateSpecialNumberEnergy();
            
            // Format energy
            double formatEnergy = Format switch
            {
                NumericFormat.Integer => 1.0,
                NumericFormat.Decimal => 1.2,
                NumericFormat.Fraction => 1.5,
                NumericFormat.Percentage => 1.3,
                NumericFormat.Scientific => 1.8,
                NumericFormat.Roman => 2.0,
                _ => 1.0
            };
            
            // Mathematical significance
            double mathematicalEnergy = CalculateMathematicalSignificance();
            
            return (magnitudeEnergy + specialEnergy + mathematicalEnergy) * formatEnergy;
        }

        private double CalculateNumericPhoneticEnergy()
        {
            // Phonetic energy based on number pronunciation
            double digitCount = RawValue.Count(char.IsDigit);
            double basePhonetic = digitCount * 0.8;
            
            // Complexity based on format
            double complexityFactor = Format switch
            {
                NumericFormat.Decimal => 1.2,
                NumericFormat.Fraction => 1.5,
                NumericFormat.Scientific => 1.8,
                NumericFormat.Roman => 1.6,
                _ => 1.0
            };
            
            // Rhythmic patterns in number pronunciation
            double rhythmicEnergy = CalculateNumberRhythm();
            
            return (basePhonetic + rhythmicEnergy) * complexityFactor;
        }

        private double CalculateNumericPatternEnergy()
        {
            // Pattern recognition in numbers
            double patternScore = 0.0;
            
            // Repeating digits (e.g., 111, 777)
            if (IsRepeatingNumber())
            {
                patternScore += 2.0;
            }
            
            // Sequential digits (e.g., 123, 456)
            if (IsSequentialNumber())
            {
                patternScore += 1.5;
            }
            
            // Palindromic numbers (e.g., 121, 1331)
            if (IsPalindromicNumber())
            {
                patternScore += 1.8;
            }
            
            // Symmetric patterns
            double symmetryScore = CalculateNumberSymmetry();
            
            return (patternScore + symmetryScore) * RawValue.Length * 0.3;
        }

        private double CalculateSpecialNumberEnergy()
        {
            double specialEnergy = 0.0;
            
            // Mathematical constants
            if (Math.Abs(NumericValue - Math.PI) < 0.001) specialEnergy += 3.0;
            if (Math.Abs(NumericValue - Math.E) < 0.001) specialEnergy += 2.8;
            if (Math.Abs(NumericValue - Math.Sqrt(2)) < 0.001) specialEnergy += 2.5;
            if (Math.Abs(NumericValue - 1.618) < 0.001) specialEnergy += 2.7; // Golden ratio
            
            // Special integers
            int intValue = (int)Math.Abs(NumericValue);
            if (intValue == 0) specialEnergy += 1.5;
            if (intValue == 1) specialEnergy += 1.2;
            if (intValue == 2) specialEnergy += 1.1;
            if (intValue == 3) specialEnergy += 1.3;
            if (intValue == 7) specialEnergy += 1.4;
            if (intValue == 12) specialEnergy += 1.2;
            if (intValue == 42) specialEnergy += 2.0; // Answer to everything
            
            // Powers of 2 and 10
            if (IsPowerOf(intValue, 2)) specialEnergy += 1.5;
            if (IsPowerOf(intValue, 10)) specialEnergy += 1.3;
            
            return specialEnergy;
        }

        private double CalculateMathematicalSignificance()
        {
            double significance = 0.0;
            
            // Prime numbers
            if (IsInteger && IsPrime((int)Math.Abs(NumericValue)))
            {
                significance += 1.5;
            }
            
            // Perfect numbers
            if (IsInteger && IsPerfectNumber((int)Math.Abs(NumericValue)))
            {
                significance += 2.0;
            }
            
            // Fibonacci numbers
            if (IsFibonacciNumber(NumericValue))
            {
                significance += 1.8;
            }
            
            // Factorial significance
            if (IsInteger && IsFactorial((int)Math.Abs(NumericValue)))
            {
                significance += 1.6;
            }
            
            return significance;
        }

        private double CalculateNumberRhythm()
        {
            // Rhythmic patterns based on digit transitions
            double rhythmScore = 0.0;
            string digits = new string(RawValue.Where(char.IsDigit).ToArray());
            
            for (int i = 1; i < digits.Length; i++)
            {
                int diff = Math.Abs(digits[i] - digits[i - 1]);
                rhythmScore += diff == 1 ? 0.5 : diff == 0 ? 0.3 : 0.1;
            }
            
            return rhythmScore;
        }

        private double CalculateNumberSymmetry()
        {
            // Symmetry in digit distribution
            var digitGroups = RawValue.Where(char.IsDigit).GroupBy(c => c).ToList();
            if (digitGroups.Count == 0) return 0.0;
            
            double entropy = 0.0;
            int totalDigits = digitGroups.Sum(g => g.Count());
            
            foreach (var group in digitGroups)
            {
                double probability = (double)group.Count() / totalDigits;
                entropy -= probability * Math.Log(probability);
            }
            
            return entropy;
        }

        private bool TryParseNumericValue(string value, CultureInfo culture, out double numericValue, out NumericFormat format)
        {
            numericValue = 0;
            format = NumericFormat.Integer;
            
            // Try different parsing methods
            if (double.TryParse(value, NumberStyles.Any, culture, out numericValue))
            {
                format = DetermineFormat(value);
                return true;
            }
            
            // Try Roman numerals
            if (TryParseRoman(value, out int romanValue))
            {
                numericValue = romanValue;
                format = NumericFormat.Roman;
                return true;
            }
            
            return false;
        }

        private NumericFormat DetermineFormat(string value)
        {
            if (value.Contains("%")) return NumericFormat.Percentage;
            if (value.Contains("E") || value.Contains("e")) return NumericFormat.Scientific;
            if (value.Contains("/")) return NumericFormat.Fraction;
            if (value.Contains(".")) return NumericFormat.Decimal;
            return NumericFormat.Integer;
        }

        private bool TryParseRoman(string value, out int result)
        {
            result = 0;
            if (string.IsNullOrWhiteSpace(value)) return false;
            
            var romanNumerals = new Dictionary<char, int>
            {
                {'I', 1}, {'V', 5}, {'X', 10}, {'L', 50},
                {'C', 100}, {'D', 500}, {'M', 1000}
            };
            
            value = value.ToUpper();
            for (int i = 0; i < value.Length; i++)
            {
                if (!romanNumerals.ContainsKey(value[i])) return false;
                
                int currentValue = romanNumerals[value[i]];
                int nextValue = i + 1 < value.Length ? romanNumerals[value[i + 1]] : 0;
                
                if (currentValue < nextValue)
                {
                    result += nextValue - currentValue;
                    i++;
                }
                else
                {
                    result += currentValue;
                }
            }
            
            return true;
        }

        private bool IsRepeatingNumber()
        {
            string digits = new string(RawValue.Where(char.IsDigit).ToArray());
            return digits.Length > 1 && digits.Distinct().Count() == 1;
        }

        private bool IsSequentialNumber()
        {
            string digits = new string(RawValue.Where(char.IsDigit).ToArray());
            if (digits.Length < 2) return false;
            
            bool ascending = true;
            bool descending = true;
            
            for (int i = 1; i < digits.Length; i++)
            {
                int diff = digits[i] - digits[i - 1];
                if (diff != 1) ascending = false;
                if (diff != -1) descending = false;
            }
            
            return ascending || descending;
        }

        private bool IsPalindromicNumber()
        {
            string digits = new string(RawValue.Where(char.IsDigit).ToArray());
            return digits.SequenceEqual(digits.Reverse());
        }

        private bool IsPowerOf(int number, int power)
        {
            if (number < 1) return false;
            while (number % power == 0)
            {
                number /= power;
            }
            return number == 1;
        }

        private bool IsPrime(int number)
        {
            if (number < 2) return false;
            if (number == 2) return true;
            if (number % 2 == 0) return false;
            
            for (int i = 3; i * i <= number; i += 2)
            {
                if (number % i == 0) return false;
            }
            return true;
        }

        private bool IsPerfectNumber(int number)
        {
            if (number < 2) return false;
            int sum = 1;
            for (int i = 2; i * i <= number; i++)
            {
                if (number % i == 0)
                {
                    sum += i;
                    if (i != number / i) sum += number / i;
                }
            }
            return sum == number;
        }

        private bool IsFibonacciNumber(double number)
        {
            if (number < 0) return false;
            double phi = (1 + Math.Sqrt(5)) / 2;
            double a = phi * number;
            return Math.Abs(Math.Round(a) - a) < 0.001;
        }

        private bool IsFactorial(int number)
        {
            if (number < 1) return false;
            int factorial = 1;
            int i = 1;
            while (factorial < number)
            {
                i++;
                factorial *= i;
            }
            return factorial == number;
        }

        public void ValidateIntegrity()
        {
            if (string.IsNullOrWhiteSpace(RawValue))
                throw new InvalidOperationException("Raw value cannot be null or empty");
            
            if (Culture == null)
                throw new InvalidOperationException("Culture cannot be null");
            
            if (TotalEnergy == null)
                throw new InvalidOperationException("Total energy cannot be null");
            
            if (!Enum.IsDefined(typeof(NumericFormat), Format))
                throw new InvalidOperationException("Invalid numeric format");
            
            TotalEnergy.ValidateIntegrity();
        }

        public override string ToString()
        {
            return $"NumericAtom: {RawValue} [{Format}] Value: {NumericValue} Energy: {TotalEnergy.Magnitude:F3}";
        }

        public override bool Equals(object? obj)
        {
            return obj is NumericAtom other && 
                   Id.Equals(other.Id) && 
                   RawValue.Equals(other.RawValue, StringComparison.OrdinalIgnoreCase) && 
                   Culture.Equals(other.Culture);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Id, RawValue, Culture);
        }
    }

    /// <summary>
    /// Enumeration of numeric formats.
    /// </summary>
    public enum NumericFormat
    {
        Integer = 0,
        Decimal = 1,
        Fraction = 2,
        Percentage = 3,
        Scientific = 4,
        Roman = 5
    }
}