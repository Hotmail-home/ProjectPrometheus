using System.Linq;
using System.Text.Json.Serialization;

namespace ProjectPrometheus.Core.Data.Models
{
    /// <summary>
    /// Represents application settings.
    /// </summary>
    public class SettingsModel
    {
        public Guid Id { get; set; }
        public string Version { get; set; } = "3.0";
        public DateTime LastSaved { get; set; }
        public bool AutoSave { get; set; } = true;
        public int AutoSaveInterval { get; set; } = 300; // 5 minutes
        public string DefaultCulture { get; set; } = "en-US";
        public double TunnelingThreshold { get; set; } = 0.7;
        public double GoldenTolerance { get; set; } = 0.1;
        public int MaxCacheSize { get; set; } = 1000;
        public bool EnableLogging { get; set; } = true;
        public string LogLevel { get; set; } = "Info";
        public int MaxDocumentsInMemory { get; set; } = 10000;
        public bool EnableRelativisticCalculations { get; set; } = true;
        public bool EnableGoldenResonance { get; set; } = true;
        public Dictionary<string, object> CustomSettings { get; set; } = new Dictionary<string, object>();

        public void ValidateIntegrity()
        {
            if (Id == Guid.Empty)
                throw new InvalidOperationException("Settings ID cannot be empty");
            
            if (string.IsNullOrWhiteSpace(Version))
                throw new InvalidOperationException("Version cannot be null or empty");
            
            if (AutoSaveInterval <= 0)
                throw new InvalidOperationException("Auto save interval must be positive");
            
            if (string.IsNullOrWhiteSpace(DefaultCulture))
                throw new InvalidOperationException("Default culture cannot be null or empty");
            
            if (TunnelingThreshold < 0 || TunnelingThreshold > 1)
                throw new InvalidOperationException("Tunneling threshold must be between 0 and 1");
            
            if (GoldenTolerance < 0 || GoldenTolerance > 1)
                throw new InvalidOperationException("Golden tolerance must be between 0 and 1");
            
            if (MaxCacheSize <= 0)
                throw new InvalidOperationException("Max cache size must be positive");
            
            if (MaxDocumentsInMemory <= 0)
                throw new InvalidOperationException("Max documents in memory must be positive");
            
            if (CustomSettings == null)
                throw new InvalidOperationException("Custom settings cannot be null");
        }
    }
}