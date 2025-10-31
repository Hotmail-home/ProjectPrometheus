using System.Globalization;

namespace ProjectPrometheus.Core.Interfaces
{
    /// <summary>
    /// Represents the base interface for all fundamental information particles in the UIFT universe.
    /// </summary>
    public interface IInformationParticle
    {
        Guid Id { get; }
        string RawValue { get; }
        ParticleType Type { get; }
        CultureInfo Culture { get; }
        EnergyVector TotalEnergy { get; }
    }
}