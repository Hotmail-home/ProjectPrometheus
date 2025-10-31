using System.Globalization;
using System.Linq;
using ProjectPrometheus.Core.Interfaces;

namespace ProjectPrometheus.Core.Particles
{
    /// <summary>
    /// Represents a symbolic information particle containing symbols, emojis, and visual representations.
    /// </summary>
    public class SymbolicAtom : IInformationParticle
    {
        public Guid Id { get; }
        public string RawValue { get; }
        public ParticleType Type => ParticleType.Symbolic;
        public CultureInfo Culture { get; }
        public EnergyVector TotalEnergy { get; private set; }
        public SymbolCategory Category { get; }
        public bool IsEmoji { get; }
        public bool IsPunctuation { get; }
        public bool IsMathematical { get; }
        public bool IsSpecialCharacter { get; }

        public SymbolicAtom(string rawValue, CultureInfo culture)
        {
            Id = Guid.NewGuid();
            RawValue = string.IsNullOrWhiteSpace(rawValue) ? throw new ArgumentException("Raw value cannot be null or empty", nameof(rawValue)) : rawValue;
            Culture = culture ?? throw new ArgumentNullException(nameof(culture));
            
            Category = ClassifySymbol(RawValue);
            IsEmoji = IsEmojiSymbol(RawValue);
            IsPunctuation = IsPunctuationSymbol(RawValue);
            IsMathematical = IsMathematicalSymbol(RawValue);
            IsSpecialCharacter = IsSpecialCharacterSymbol(RawValue);
            
            TotalEnergy = CalculateEnergyVector();
            ValidateIntegrity();
        }

        private EnergyVector CalculateEnergyVector()
        {
            double semanticEnergy = CalculateSymbolicSemanticEnergy();
            double phoneticEnergy = CalculateSymbolicPhoneticEnergy();
            double patternEnergy = CalculateSymbolicPatternEnergy();

            return new EnergyVector(semanticEnergy, phoneticEnergy, patternEnergy);
        }

        private double CalculateSymbolicSemanticEnergy()
        {
            // Base semantic energy from symbol category
            double categoryEnergy = Category switch
            {
                SymbolCategory.Emoji => 2.5,
                SymbolCategory.Mathematical => 2.0,
                SymbolCategory.Currency => 1.8,
                SymbolCategory.Punctuation => 0.8,
                SymbolCategory.Arrow => 1.5,
                SymbolCategory.Geometric => 1.6,
                SymbolCategory.Musical => 1.9,
                SymbolCategory.Special => 1.2,
                _ => 1.0
            };
            
            // Unicode complexity energy
            double unicodeEnergy = CalculateUnicodeComplexity();
            
            // Visual complexity
            double visualComplexity = CalculateVisualComplexity();
            
            // Cultural significance
            double culturalEnergy = CalculateCulturalSignificance();
            
            return (categoryEnergy + unicodeEnergy + visualComplexity + culturalEnergy) * 0.8;
        }

        private double CalculateSymbolicPhoneticEnergy()
        {
            // Phonetic energy based on symbol pronunciation
            double basePhonetic = 0.0;
            
            if (IsEmoji)
            {
                // Emojis have descriptive names
                basePhonetic = GetEmojiDescriptionLength() * 0.6;
            }
            else if (IsMathematical)
            {
                // Mathematical symbols have spoken names
                basePhonetic = GetMathSymbolNameLength() * 0.7;
            }
            else
            {
                // Other symbols have varying phonetic representations
                basePhonetic = RawValue.Length * 0.4;
            }
            
            // Rhythmic patterns in symbol sequences
            double rhythmicEnergy = CalculateSymbolRhythm();
            
            return basePhonetic + rhythmicEnergy;
        }

        private double CalculateSymbolicPatternEnergy()
        {
            // Pattern recognition in symbols
            double patternScore = 0.0;
            
            // Symmetry patterns
            if (IsSymmetricSymbol())
            {
                patternScore += 1.5;
            }
            
            // Repetitive patterns
            if (RawValue.Length > 1 && RawValue.Distinct().Count() == 1)
            {
                patternScore += 1.2;
            }
            
            // Sequential patterns
            if (IsSequentialSymbol())
            {
                patternScore += 1.0;
            }
            
            // Geometric patterns
            double geometricScore = CalculateGeometricPatterns();
            
            return (patternScore + geometricScore) * RawValue.Length * 0.4;
        }

        private double CalculateUnicodeComplexity()
        {
            // Unicode complexity based on code point
            double complexity = 0.0;
            
            foreach (char c in RawValue)
            {
                int codePoint = (int)c;
                
                if (codePoint <= 0x7F) // Basic Latin
                    complexity += 0.5;
                else if (codePoint <= 0xFF) // Latin-1 Supplement
                    complexity += 0.8;
                else if (codePoint <= 0x7FF) // Extended Latin
                    complexity += 1.0;
                else if (codePoint <= 0xFFFF) // Basic Multilingual Plane
                    complexity += 1.5;
                else // Supplementary Planes
                    complexity += 2.0;
            }
            
            return complexity / RawValue.Length;
        }

        private double CalculateVisualComplexity()
        {
            // Visual complexity based on symbol characteristics
            double complexity = 0.0;
            
            foreach (char c in RawValue)
            {
                // Count strokes/lines in symbol (simplified)
                complexity += EstimateSymbolStrokes(c);
                
                // Check for enclosed areas
                if (HasEnclosedAreas(c))
                {
                    complexity += 0.5;
                }
                
                // Check for curves vs straight lines
                if (HasCurves(c))
                {
                    complexity += 0.3;
                }
            }
            
            return complexity / RawValue.Length;
        }

        private double CalculateCulturalSignificance()
        {
            // Cultural significance varies by symbol
            double significance = 0.0;
            
            // Religious symbols
            if (IsReligiousSymbol())
            {
                significance += 2.0;
            }
            
            // Cultural symbols
            if (IsCulturalSymbol())
            {
                significance += 1.5;
            }
            
            // Universal symbols
            if (IsUniversalSymbol())
            {
                significance += 1.2;
            }
            
            return significance;
        }

        private double GetEmojiDescriptionLength()
        {
            // Simplified emoji description length
            return RawValue.Length * 3.0; // Average emoji description length
        }

        private double GetMathSymbolNameLength()
        {
            // Mathematical symbol name lengths
            var mathSymbolNames = new Dictionary<char, double>
            {
                {'+', 4.0}, // "plus"
                {'-', 5.0}, // "minus"
                {'*', 8.0}, // "multiply"
                {'/', 6.0}, // "divide"
                {'=', 5.0}, // "equals"
                {'<', 4.0}, // "less"
                {'>', 4.0}, // "greater"
                {'√', 4.0}, // "root"
                {'π', 2.0}, // "pi"
                {'∞', 8.0}, // "infinity"
                {'∑', 5.0}, // "sigma"
                {'∫', 8.0}, // "integral"
            };
            
            double totalLength = 0.0;
            foreach (char c in RawValue)
            {
                totalLength += mathSymbolNames.GetValueOrDefault(c, 3.0);
            }
            
            return totalLength / RawValue.Length;
        }

        private double CalculateSymbolRhythm()
        {
            // Rhythmic patterns in symbol sequences
            double rhythmScore = 0.0;
            
            for (int i = 1; i < RawValue.Length; i++)
            {
                // Similar symbols create rhythm
                if (GetSymbolCategory(RawValue[i]) == GetSymbolCategory(RawValue[i - 1]))
                {
                    rhythmScore += 0.3;
                }
                
                // Alternating patterns
                if (i > 1 && GetSymbolCategory(RawValue[i]) == GetSymbolCategory(RawValue[i - 2]))
                {
                    rhythmScore += 0.2;
                }
            }
            
            return rhythmScore;
        }

        private double CalculateGeometricPatterns()
        {
            // Geometric pattern recognition
            double geometricScore = 0.0;
            
            // Check for geometric shapes
            if (ContainsGeometricShapes())
            {
                geometricScore += 1.5;
            }
            
            // Check for symmetry
            if (IsSymmetricSymbol())
            {
                geometricScore += 1.2;
            }
            
            // Check for patterns
            if (HasGeometricPattern())
            {
                geometricScore += 1.0;
            }
            
            return geometricScore;
        }

        private SymbolCategory ClassifySymbol(string symbol)
        {
            if (IsEmojiSymbol(symbol)) return SymbolCategory.Emoji;
            if (IsMathematicalSymbol(symbol)) return SymbolCategory.Mathematical;
            if (IsCurrencySymbol(symbol)) return SymbolCategory.Currency;
            if (IsPunctuationSymbol(symbol)) return SymbolCategory.Punctuation;
            if (IsArrowSymbol(symbol)) return SymbolCategory.Arrow;
            if (IsGeometricSymbol(symbol)) return SymbolCategory.Geometric;
            if (IsMusicalSymbol(symbol)) return SymbolCategory.Musical;
            
            return SymbolCategory.Special;
        }

        private bool IsEmojiSymbol(string symbol)
        {
            // Simplified emoji detection
            return symbol.Any(c => c >= 0x1F600 && c <= 0x1F64F) || // Emoticons
                   symbol.Any(c => c >= 0x1F300 && c <= 0x1F5FF) || // Misc Symbols
                   symbol.Any(c => c >= 0x1F680 && c <= 0x1F6FF) || // Transport
                   symbol.Any(c => c >= 0x2600 && c <= 0x26FF) ||   // Misc symbols
                   symbol.Any(c => c >= 0x2700 && c <= 0x27BF);     // Dingbats
        }

        private bool IsMathematicalSymbol(string symbol)
        {
            var mathSymbols = "+-×÷=<>≤≥≠≈∞∑∫√π∂∇∆∩∪∈∉⊂⊃∧∨¬∀∃";
            return symbol.Any(c => mathSymbols.Contains(c));
        }

        private bool IsCurrencySymbol(string symbol)
        {
            var currencySymbols = "$€£¥₹₽₩₪₫₡₦₨₱₲₴₸₼₾₿";
            return symbol.Any(c => currencySymbols.Contains(c));
        }

        private bool IsPunctuationSymbol(string symbol)
        {
            var punctuation = ".,;:!?\"'()[]{}<>-–—/\\&@#%*^~`|";
            return symbol.All(c => punctuation.Contains(c));
        }

        private bool IsArrowSymbol(string symbol)
        {
            var arrows = "←→↑↓↔↕↖↗↘↙⇐⇒⇑⇓⇔⇕⇖⇗⇘⇙";
            return symbol.Any(c => arrows.Contains(c));
        }

        private bool IsGeometricSymbol(string symbol)
        {
            var geometric = "■□●○◆△▽☆★♠♣♥♦";
            return symbol.Any(c => geometric.Contains(c));
        }

        private bool IsMusicalSymbol(string symbol)
        {
            var musical = "♪♫♬♭♮♯𝄞𝄢𝄪𝄫";
            return symbol.Any(c => musical.Contains(c));
        }

        private bool IsSpecialCharacterSymbol(string symbol)
        {
            return !IsEmoji && !IsPunctuation && !IsMathematical && 
                   !IsCurrencySymbol(symbol) && !IsArrowSymbol(symbol) && 
                   !IsGeometricSymbol(symbol) && !IsMusicalSymbol(symbol);
        }

        private bool IsSymmetricSymbol()
        {
            // Check for horizontal symmetry
            return RawValue.SequenceEqual(RawValue.Reverse());
        }

        private bool IsSequentialSymbol()
        {
            // Check for sequential Unicode code points
            for (int i = 1; i < RawValue.Length; i++)
            {
                if ((int)RawValue[i] != (int)RawValue[i - 1] + 1)
                {
                    return false;
                }
            }
            return RawValue.Length > 1;
        }

        private double EstimateSymbolStrokes(char c)
        {
            // Simplified stroke estimation
            if ("IJij".Contains(c)) return 1.0;
            if ("LTlt".Contains(c)) return 2.0;
            if ("EFHKefhk".Contains(c)) return 3.0;
            if ("ABDNPQRabdnpr".Contains(c)) return 3.5;
            if ("CGOScgos".Contains(c)) return 4.0;
            if "MWmw".Contains(c)) return 4.5;
            return 2.5;
        }

        private bool HasEnclosedAreas(char c)
        {
            var enclosedChars = "ABDOPQRabdegopq0689";
            return enclosedChars.Contains(c);
        }

        private bool HasCurves(char c)
        {
            var curvedChars = "BCDGJOPQRSUbcdegjopqrsu";
            return curvedChars.Contains(c);
        }

        private bool IsReligiousSymbol()
        {
            var religiousSymbols = "☪✡☦☸ॐ✝☯";
            return RawValue.Any(c => religiousSymbols.Contains(c));
        }

        private bool IsCulturalSymbol()
        {
            var culturalSymbols = "♠♣♥♦☀☁☂☃❄⚡⭐";
            return RawValue.Any(c => culturalSymbols.Contains(c));
        }

        private bool IsUniversalSymbol()
        {
            var universalSymbols = "♥☀☽⚡⭐";
            return RawValue.Any(c => universalSymbols.Contains(c));
        }

        private SymbolCategory GetSymbolCategory(char c)
        {
            string s = c.ToString();
            return ClassifySymbol(s);
        }

        private bool ContainsGeometricShapes()
        {
            var geometricShapes = "■□●○◆△▽";
            return RawValue.Any(c => geometricShapes.Contains(c));
        }

        private bool HasGeometricPattern()
        {
            // Check for repeating geometric patterns
            if (RawValue.Length < 3) return false;
            
            for (int i = 0; i <= RawValue.Length - 3; i++)
            {
                string pattern = RawValue.Substring(i, 2);
                if (RawValue.Substring(i + 2).Contains(pattern))
                {
                    return true;
                }
            }
            
            return false;
        }

        public void ValidateIntegrity()
        {
            if (string.IsNullOrWhiteSpace(RawValue))
                throw new InvalidOperationException("Raw value cannot be null or empty");
            
            if (Culture == null)
                throw new InvalidOperationException("Culture cannot be null");
            
            if (TotalEnergy == null)
                throw new InvalidOperationException("Total energy cannot be null");
            
            if (!Enum.IsDefined(typeof(SymbolCategory), Category))
                throw new InvalidOperationException("Invalid symbol category");
            
            TotalEnergy.ValidateIntegrity();
        }

        public override string ToString()
        {
            return $"SymbolicAtom: {RawValue} [{Category}] Energy: {TotalEnergy.Magnitude:F3}";
        }

        public override bool Equals(object? obj)
        {
            return obj is SymbolicAtom other && 
                   Id.Equals(other.Id) && 
                   RawValue.Equals(other.RawValue, StringComparison.Ordinal) && 
                   Culture.Equals(other.Culture);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Id, RawValue, Culture);
        }
    }

    /// <summary>
    /// Enumeration of symbol categories.
    /// </summary>
    public enum SymbolCategory
    {
        Unknown = 0,
        Emoji = 1,
        Mathematical = 2,
        Currency = 3,
        Punctuation = 4,
        Arrow = 5,
        Geometric = 6,
        Musical = 7,
        Special = 8
    }
}