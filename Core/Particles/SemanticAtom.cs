using System.Globalization;
using System.Linq;
using ProjectPrometheus.Core.Interfaces;

namespace ProjectPrometheus.Core.Particles
{
    /// <summary>
    /// Represents a semantic information particle carrying meaning and concepts.
    /// </summary>
    public class SemanticAtom : IInformationParticle
    {
        public Guid Id { get; }
        public string RawValue { get; }
        public ParticleType Type => ParticleType.Semantic;
        public CultureInfo Culture { get; }
        public EnergyVector TotalEnergy { get; private set; }

        public SemanticAtom(string rawValue, CultureInfo culture)
        {
            Id = Guid.NewGuid();
            RawValue = string.IsNullOrWhiteSpace(rawValue) ? throw new ArgumentException("Raw value cannot be null or empty", nameof(rawValue)) : rawValue.Trim();
            Culture = culture ?? throw new ArgumentNullException(nameof(culture));
            TotalEnergy = CalculateEnergyVector();
            ValidateIntegrity();
        }

        private EnergyVector CalculateEnergyVector()
        {
            double semanticEnergy = CalculateSemanticEnergy();
            double phoneticEnergy = CalculatePhoneticEnergy();
            double patternEnergy = CalculatePatternEnergy();

            return new EnergyVector(semanticEnergy, phoneticEnergy, patternEnergy);
        }

        private double CalculateSemanticEnergy()
        {
            if (string.IsNullOrWhiteSpace(RawValue)) return 0.0;
            
            // Base energy from word length and complexity
            double lengthEnergy = Math.Log(RawValue.Length + 1);
            
            // Semantic complexity based on character diversity
            double uniqueChars = RawValue.Distinct().Count();
            double complexityEnergy = uniqueChars / RawValue.Length;
            
            // Cultural weighting
            double culturalWeight = Culture.TwoLetterISOLanguageName switch
            {
                "ar" => 1.2, // Arabic gets higher semantic weight
                "en" => 1.0, // English baseline
                _ => 0.9
            };
            
            return (lengthEnergy + complexityEnergy) * culturalWeight;
        }

        private double CalculatePhoneticEnergy()
        {
            if (string.IsNullOrWhiteSpace(RawValue)) return 0.0;
            
            // Vowel/consonant ratio affects phonetic energy
            int vowels = RawValue.Count(c => "aeiouAEIOU".Contains(c));
            int consonants = RawValue.Length - vowels;
            double vowelRatio = consonants > 0 ? (double)vowels / consonants : 0;
            
            // Character repetition affects phonetic patterns
            double repetitionFactor = 1.0 - (RawValue.GroupBy(c => c).Max(g => g.Count()) / (double)RawValue.Length);
            
            return (vowelRatio * 0.7 + repetitionFactor * 0.3) * RawValue.Length;
        }

        private double CalculatePatternEnergy()
        {
            if (string.IsNullOrWhiteSpace(RawValue)) return 0.0;
            
            // Pattern recognition based on common linguistic patterns
            double patternScore = 0.0;
            
            // Check for common prefixes/suffixes
            string[] commonPrefixes = { "pre", "un", "re", "in", "dis", "en", "non", "im", "over", "mis" };
            string[] commonSuffixes = { "ing", "ed", "ly", "tion", "able", "ment", "ness", "ity", "er", "or" };
            
            foreach (string prefix in commonPrefixes)
            {
                if (RawValue.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                {
                    patternScore += 0.2;
                    break;
                }
            }
            
            foreach (string suffix in commonSuffixes)
            {
                if (RawValue.EndsWith(suffix, StringComparison.OrdinalIgnoreCase))
                {
                    patternScore += 0.2;
                    break;
                }
            }
            
            // Rhythm and flow patterns
            double rhythmScore = CalculateRhythmScore();
            
            return (patternScore + rhythmScore) * RawValue.Length * 0.5;
        }

        private double CalculateRhythmScore()
        {
            // Calculate syllable-like patterns based on vowel groups
            int vowelGroups = 0;
            bool inVowelGroup = false;
            
            foreach (char c in RawValue.ToLower())
            {
                bool isVowel = "aeiou".Contains(c);
                if (isVowel && !inVowelGroup)
                {
                    vowelGroups++;
                    inVowelGroup = true;
                }
                else if (!isVowel)
                {
                    inVowelGroup = false;
                }
            }
            
            return vowelGroups > 0 ? (double)vowelGroups / RawValue.Length : 0;
        }

        public void ValidateIntegrity()
        {
            if (string.IsNullOrWhiteSpace(RawValue))
                throw new InvalidOperationException("Raw value cannot be null or empty");
            
            if (Culture == null)
                throw new InvalidOperationException("Culture cannot be null");
            
            if (TotalEnergy == null)
                throw new InvalidOperationException("Total energy cannot be null");
            
            TotalEnergy.ValidateIntegrity();
        }

        public override string ToString()
        {
            return $"SemanticAtom: {RawValue} [{Culture.Name}] Energy: {TotalEnergy.Magnitude:F3}";
        }

        public override bool Equals(object? obj)
        {
            return obj is SemanticAtom other && 
                   Id.Equals(other.Id) && 
                   RawValue.Equals(other.RawValue, StringComparison.OrdinalIgnoreCase) && 
                   Culture.Equals(other.Culture);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Id, RawValue, Culture);
        }
    }
}