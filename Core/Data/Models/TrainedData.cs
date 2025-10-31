using System.Globalization;
using System.Linq;
using System.Text.Json.Serialization;

namespace ProjectPrometheus.Core.Data.Models
{
    /// <summary>
    /// Represents the complete trained data set.
    /// </summary>
    public class TrainedData
    {
        public Guid Id { get; set; }
        public string Version { get; set; } = "3.0";
        public DateTime CreatedDate { get; set; }
        public DateTime LastUpdated { get; set; }
        public List<DocumentField> Documents { get; set; } = new List<DocumentField>();
        public Dictionary<string, int> CultureDistribution { get; set; } = new Dictionary<string, int>();
        public Dictionary<string, object> Statistics { get; set; } = new Dictionary<string, object>();
        public long TotalSize { get; set; }
        public int TotalDocuments => Documents.Count;
        public int TotalParticles => Documents.Sum(d => d.ParticleCount);

        public void ValidateIntegrity()
        {
            if (Id == Guid.Empty)
                throw new InvalidOperationException("Trained data ID cannot be empty");
            
            if (string.IsNullOrWhiteSpace(Version))
                throw new InvalidOperationException("Version cannot be null or empty");
            
            if (Documents == null)
                throw new InvalidOperationException("Documents list cannot be null");
            
            if (CultureDistribution == null)
                throw new InvalidOperationException("Culture distribution cannot be null");
            
            if (Statistics == null)
                throw new InvalidOperationException("Statistics cannot be null");
            
            // Validate each document
            foreach (var document in Documents)
            {
                document.ValidateIntegrity();
            }
        }

        public void UpdateStatistics()
        {
            LastUpdated = DateTime.UtcNow;
            TotalSize = CalculateTotalSize();
            UpdateCultureDistribution();
            UpdateAggregatedStatistics();
        }

        private long CalculateTotalSize()
        {
            return Documents.Sum(d => d.OriginalText.Length * 2); // Approximate size in bytes
        }

        private void UpdateCultureDistribution()
        {
            CultureDistribution.Clear();
            foreach (var document in Documents)
            {
                string cultureName = document.Culture.Name;
                if (CultureDistribution.ContainsKey(cultureName))
                {
                    CultureDistribution[cultureName]++;
                }
                else
                {
                    CultureDistribution[cultureName] = 1;
                }
            }
        }

        private void UpdateAggregatedStatistics()
        {
            Statistics["TotalDocuments"] = TotalDocuments;
            Statistics["TotalParticles"] = TotalParticles;
            Statistics["AverageStability"] = Documents.Count > 0 ? Documents.Average(d => d.StabilityScore) : 0.0;
            Statistics["AverageGoldenRatio"] = Documents.Count > 0 ? Documents.Average(d => d.GoldenRatioScore) : 0.0;
            Statistics["CreatedDate"] = CreatedDate;
            Statistics["LastUpdated"] = LastUpdated;
            Statistics["TotalSize"] = TotalSize;
        }
    }
}