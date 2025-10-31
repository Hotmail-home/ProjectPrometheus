using System;

namespace ProjectPrometheus.Core.Interfaces
{
    /// <summary>
    /// Represents the energy vector of an information particle.
    /// </summary>
    public class EnergyVector
    {
        public double SemanticEnergy { get; set; }
        public double PhoneticEnergy { get; set; }
        public double PatternEnergy { get; set; }
        public double Magnitude { get; private set; }

        public EnergyVector(double semanticEnergy, double phoneticEnergy, double patternEnergy)
        {
            SemanticEnergy = Math.Max(0, semanticEnergy);
            PhoneticEnergy = Math.Max(0, phoneticEnergy);
            PatternEnergy = Math.Max(0, patternEnergy);
            CalculateMagnitude();
        }

        private void CalculateMagnitude()
        {
            Magnitude = Math.Sqrt(SemanticEnergy * SemanticEnergy + 
                                 PhoneticEnergy * PhoneticEnergy + 
                                 PatternEnergy * PatternEnergy);
        }

        public void Normalize()
        {
            if (Magnitude > 0)
            {
                SemanticEnergy /= Magnitude;
                PhoneticEnergy /= Magnitude;
                PatternEnergy /= Magnitude;
                Magnitude = 1.0;
            }
        }

        public double CalculateDistance(EnergyVector other)
        {
            if (other == null) throw new ArgumentNullException(nameof(other));
            
            double ds = SemanticEnergy - other.SemanticEnergy;
            double dp = PhoneticEnergy - other.PhoneticEnergy;
            double dpat = PatternEnergy - other.PatternEnergy;
            
            return Math.Sqrt(ds * ds + dp * dp + dpat * dpat);
        }

        public void ValidateIntegrity()
        {
            if (SemanticEnergy < 0) throw new InvalidOperationException("Semantic energy cannot be negative");
            if (PhoneticEnergy < 0) throw new InvalidOperationException("Phonetic energy cannot be negative");
            if (PatternEnergy < 0) throw new InvalidOperationException("Pattern energy cannot be negative");
            if (Magnitude < 0) throw new InvalidOperationException("Magnitude cannot be negative");
        }
    }
}