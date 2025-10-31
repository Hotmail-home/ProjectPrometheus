using System;
using System.Globalization;

namespace ProjectPrometheus.Core.Interfaces
{
    /// <summary>
    /// Represents the quantum entanglement between two information particles.
    /// </summary>
    public class AtomicEdge
    {
        public Guid Id { get; }
        public IInformationParticle Source { get; }
        public IInformationParticle Target { get; }
        public double Entanglement { get; }
        public double Distance { get; }
        public double BindingEnergy { get; }

        public AtomicEdge(IInformationParticle source, IInformationParticle target, double entanglement, double distance)
        {
            Id = Guid.NewGuid();
            Source = source ?? throw new ArgumentNullException(nameof(source));
            Target = target ?? throw new ArgumentNullException(nameof(target));
            Entanglement = Math.Max(0, Math.Min(1, entanglement));
            Distance = Math.Max(0, distance);
            BindingEnergy = CalculateBindingEnergy();
        }

        private double CalculateBindingEnergy()
        {
            return Entanglement * Math.Abs(Source.TotalEnergy.Magnitude * Target.TotalEnergy.Magnitude) / (Distance + 1);
        }

        public void ValidateIntegrity()
        {
            if (Source == null) throw new InvalidOperationException("Source particle cannot be null");
            if (Target == null) throw new InvalidOperationException("Target particle cannot be null");
            if (Entanglement < 0 || Entanglement > 1) throw new InvalidOperationException("Entanglement must be between 0 and 1");
            if (Distance < 0) throw new InvalidOperationException("Distance cannot be negative");
        }
    }
}