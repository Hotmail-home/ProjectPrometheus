using System.Globalization;
using System.Linq;
using System.Text.Json.Serialization;

namespace ProjectPrometheus.Core.Data.Models
{
    /// <summary>
    /// Represents a document field in the trained data.
    /// </summary>
    public class DocumentField
    {
        public Guid Id { get; set; }
        public string OriginalText { get; set; } = string.Empty;
        public CultureInfo Culture { get; set; } = CultureInfo.CurrentCulture;
        public IInformationParticle? SemanticBlackHole { get; set; }
        public List<string> KeyParticles { get; set; } = new List<string>();
        public double StabilityScore { get; set; }
        public double GoldenRatioScore { get; set; }
        public int ParticleCount { get; set; }
        public DateTime TrainingDate { get; set; }
        public Dictionary<string, object>? FieldStatistics { get; set; }
        public Dictionary<string, object>? RelativisticProperties { get; set; }

        public void ValidateIntegrity()
        {
            if (Id == Guid.Empty)
                throw new InvalidOperationException("Document ID cannot be empty");
            
            if (string.IsNullOrWhiteSpace(OriginalText))
                throw new InvalidOperationException("Original text cannot be null or empty");
            
            if (Culture == null)
                throw new InvalidOperationException("Culture cannot be null");
            
            if (KeyParticles == null)
                throw new InvalidOperationException("Key particles cannot be null");
            
            if (StabilityScore < 0 || StabilityScore > 1)
                throw new InvalidOperationException("Stability score must be between 0 and 1");
            
            if (GoldenRatioScore < 0 || GoldenRatioScore > 1)
                throw new InvalidOperationException("Golden ratio score must be between 0 and 1");
            
            if (ParticleCount < 0)
                throw new InvalidOperationException("Particle count cannot be negative");
        }
    }
}