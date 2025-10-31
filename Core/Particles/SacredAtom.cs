using System.Globalization;
using System.Linq;
using ProjectPrometheus.Core.Interfaces;

namespace ProjectPrometheus.Core.Particles
{
    /// <summary>
    /// Represents a sacred information particle containing divine knowledge and sacred texts.
    /// </summary>
    public class SacredAtom : IInformationParticle
    {
        public Guid Id { get; }
        public string RawValue { get; }
        public ParticleType Type => ParticleType.Sacred;
        public CultureInfo Culture { get; }
        public EnergyVector TotalEnergy { get; private set; }
        public SacredSource Source { get; }
        public int Chapter { get; }
        public int Verse { get; }

        public SacredAtom(string rawValue, CultureInfo culture, SacredSource source, int chapter = 0, int verse = 0)
        {
            Id = Guid.NewGuid();
            RawValue = string.IsNullOrWhiteSpace(rawValue) ? throw new ArgumentException("Raw value cannot be null or empty", nameof(rawValue)) : rawValue.Trim();
            Culture = culture ?? throw new ArgumentNullException(nameof(culture));
            Source = source;
            Chapter = Math.Max(0, chapter);
            Verse = Math.Max(0, verse);
            TotalEnergy = CalculateEnergyVector();
            ValidateIntegrity();
        }

        private EnergyVector CalculateEnergyVector()
        {
            double semanticEnergy = CalculateSacredSemanticEnergy();
            double phoneticEnergy = CalculateSacredPhoneticEnergy();
            double patternEnergy = CalculateSacredPatternEnergy();

            return new EnergyVector(semanticEnergy, phoneticEnergy, patternEnergy);
        }

        private double CalculateSacredSemanticEnergy()
        {
            if (string.IsNullOrWhiteSpace(RawValue)) return 0.0;
            
            // Base semantic energy with sacred multiplier
            double baseEnergy = Math.Log(RawValue.Length + 1) * 2.5; // Sacred texts get higher base energy
            
            // Divine presence factor based on source
            double divineFactor = Source switch
            {
                SacredSource.Quran => 3.0,
                SacredSource.Bible => 2.8,
                SacredSource.Torah => 2.7,
                SacredSource.Vedas => 2.6,
                SacredSource.Tripitaka => 2.5,
                _ => 2.0
            };
            
            // Contextual energy from chapter and verse
            double contextualEnergy = (Chapter * 0.1 + Verse * 0.05) * 0.5;
            
            // Sacred pattern recognition
            double sacredPatternEnergy = DetectSacredPatterns();
            
            return (baseEnergy + contextualEnergy + sacredPatternEnergy) * divineFactor;
        }

        private double CalculateSacredPhoneticEnergy()
        {
            if (string.IsNullOrWhiteSpace(RawValue)) return 0.0;
            
            // Sacred phonetic patterns have higher energy
            double basePhonetic = RawValue.Length * 1.5;
            
            // Rhythmic patterns common in sacred texts
            double rhythmicEnergy = CalculateSacredRhythm();
            
            // Resonance factor for sacred recitation
            double resonanceFactor = Source switch
            {
                SacredSource.Quran => 1.8, // Quranic recitation resonance
                SacredSource.Vedas => 1.6, // Vedic chant resonance
                _ => 1.3
            };
            
            return (basePhonetic + rhythmicEnergy) * resonanceFactor;
        }

        private double CalculateSacredPatternEnergy()
        {
            if (string.IsNullOrWhiteSpace(RawValue)) return 0.0;
            
            // Sacred numerical patterns (e.g., 786 in Islamic tradition)
            double numericalEnergy = DetectSacredNumericalPatterns();
            
            // Geometric patterns in sacred text structure
            double geometricEnergy = CalculateGeometricPatterns();
            
            // Symbolic energy from sacred symbols
            double symbolicEnergy = DetectSacredSymbols();
            
            return (numericalEnergy + geometricEnergy + symbolicEnergy) * RawValue.Length * 0.3;
        }

        private double DetectSacredPatterns()
        {
            double patternScore = 0.0;
            string lowerValue = RawValue.ToLower();
            
            // Common sacred patterns
            string[] sacredPatterns = { "bismillah", "in the name of", "amen", "om", "shanti", "peace", "mercy", "compassion" };
            
            foreach (string pattern in sacredPatterns)
            {
                if (lowerValue.Contains(pattern))
                {
                    patternScore += 0.5;
                }
            }
            
            // Divine names and attributes
            string[] divineNames = { "allah", "god", "yahweh", "brahman", "buddha", "krishna" };
            
            foreach (string name in divineNames)
            {
                if (lowerValue.Contains(name))
                {
                    patternScore += 1.0;
                }
            }
            
            return patternScore;
        }

        private double CalculateSacredRhythm()
        {
            // Sacred texts often have specific rhythmic patterns
            int syllableCount = CountSyllables();
            double rhythmScore = 0.0;
            
            // Common sacred meters (e.g., 7, 11, 14 syllables)
            int[] sacredMeters = { 7, 11, 14, 21, 28 };
            
            foreach (int meter in sacredMeters)
            {
                if (Math.Abs(syllableCount - meter) <= 1)
                {
                    rhythmScore += 2.0 / Math.Abs(syllableCount - meter + 1);
                }
            }
            
            return rhythmScore;
        }

        private int CountSyllables()
        {
            // Simple syllable counting for sacred texts
            int syllableCount = 0;
            bool previousWasVowel = false;
            
            foreach (char c in RawValue.ToLower())
            {
                bool isVowel = "aeiou".Contains(c);
                if (isVowel && !previousWasVowel)
                {
                    syllableCount++;
                }
                previousWasVowel = isVowel;
            }
            
            return Math.Max(1, syllableCount);
        }

        private double DetectSacredNumericalPatterns()
        {
            double numericalScore = 0.0;
            
            // Check for sacred numbers
            int[] sacredNumbers = { 1, 3, 7, 12, 21, 28, 99, 786 };
            
            foreach (int number in sacredNumbers)
            {
                if (RawValue.Contains(number.ToString()))
                {
                    numericalScore += 0.3;
                }
            }
            
            return numericalScore;
        }

        private double CalculateGeometricPatterns()
        {
            // Geometric patterns based on text structure
            double geometricScore = 0.0;
            
            // Symmetry in character distribution
            var charGroups = RawValue.GroupBy(c => c).ToList();
            double symmetryScore = charGroups.Count / (double)RawValue.Length;
            
            // Golden ratio patterns
            double goldenRatio = 1.618;
            double lengthRatio = (double)RawValue.Length / (RawValue.Split(' ').Length);
            double goldenScore = 1.0 / (1.0 + Math.Abs(lengthRatio - goldenRatio));
            
            geometricScore = symmetryScore + goldenScore;
            
            return geometricScore;
        }

        private double DetectSacredSymbols()
        {
            double symbolScore = 0.0;
            
            // Sacred symbols and characters
            char[] sacredSymbols = { '☪', '✡', '☦', '☸', 'ॐ', '✝', '☯' };
            
            foreach (char symbol in sacredSymbols)
            {
                if (RawValue.Contains(symbol))
                {
                    symbolScore += 0.5;
                }
            }
            
            return symbolScore;
        }

        public void ValidateIntegrity()
        {
            if (string.IsNullOrWhiteSpace(RawValue))
                throw new InvalidOperationException("Raw value cannot be null or empty");
            
            if (Culture == null)
                throw new InvalidOperationException("Culture cannot be null");
            
            if (TotalEnergy == null)
                throw new InvalidOperationException("Total energy cannot be null");
            
            if (!Enum.IsDefined(typeof(SacredSource), Source))
                throw new InvalidOperationException("Invalid sacred source");
            
            TotalEnergy.ValidateIntegrity();
        }

        public override string ToString()
        {
            return $"SacredAtom: {RawValue} [{Source} {Chapter}:{Verse}] Energy: {TotalEnergy.Magnitude:F3}";
        }

        public override bool Equals(object? obj)
        {
            return obj is SacredAtom other && 
                   Id.Equals(other.Id) && 
                   RawValue.Equals(other.RawValue, StringComparison.OrdinalIgnoreCase) && 
                   Culture.Equals(other.Culture) &&
                   Source == other.Source;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Id, RawValue, Culture, Source);
        }
    }

    /// <summary>
    /// Enumeration of sacred text sources.
    /// </summary>
    public enum SacredSource
    {
        Unknown = 0,
        Quran = 1,
        Bible = 2,
        Torah = 3,
        Vedas = 4,
        Tripitaka = 5,
        Other = 6
    }
}