using System.Globalization;
using System.Linq;
using System;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using ProjectPrometheus.Core.Interfaces;
using ProjectPrometheus.Core.Particles;
using ProjectPrometheus.Core.Fields;
using ProjectPrometheus.Core.Data.Managers;
using ProjectPrometheus.Core.Data.Models;

namespace ProjectPrometheus.Core.Engines
{
    /// <summary>
    /// Trains the system on new documents and saves the data.
    /// Implements incremental training and de-duplication.
    /// </summary>
    public class UiftTrainer
    {
        private readonly object _lockObject = new object();
        private readonly DataManager _dataManager;
        private readonly QuantumStabilizer _stabilizer;
        private readonly ElectroSemanticField _fieldCalculator;
        private readonly GoldenResonanceEngine _resonanceEngine;
        private readonly RelativityEngine _relativityEngine;

        public UiftTrainer(DataManager dataManager)
        {
            _dataManager = dataManager ?? throw new ArgumentNullException(nameof(dataManager));
            _stabilizer = new QuantumStabilizer(dataManager.LexiconManager);
            _fieldCalculator = new ElectroSemanticField();
            _resonanceEngine = new GoldenResonanceEngine();
            _relativityEngine = new RelativityEngine();
        }

        /// <summary>
        /// Adds a new document to the training set.
        /// </summary>
        /// <param name="text">The document text.</param>
        /// <param name="culture">The culture context.</param>
        public void AddDocument(string text, CultureInfo culture)
        {
            if (string.IsNullOrWhiteSpace(text))
                throw new ArgumentException("Text cannot be null or empty", nameof(text));
            
            if (culture == null)
                throw new ArgumentNullException(nameof(culture));

            lock (_lockObject)
            {
                try
                {
                    // 1. Stabilize input
                    var particles = _stabilizer.StabilizeInput(text, culture);
                    
                    // 2. Calculate field
                    _fieldCalculator.CalculateField(particles);
                    
                    // 3. Apply relativistic transformations
                    _relativityEngine.ApplyRelativisticTransformations(particles);
                    
                    // 4. Extract fingerprint
                    var docField = new DocumentField
                    {
                        Id = Guid.NewGuid(),
                        OriginalText = text,
                        Culture = culture,
                        SemanticBlackHole = _fieldCalculator.GetSemanticBlackHole(),
                        KeyParticles = _fieldCalculator.GetKeyParticles(10).Select(p => p.RawValue).ToList(),
                        StabilityScore = _fieldCalculator.CalculateStability(),
                        GoldenRatioScore = GoldenResonanceEngine.CalculateExpressiveHarmonyIndex(particles),
                        ParticleCount = particles.Count,
                        TrainingDate = DateTime.UtcNow,
                        FieldStatistics = _fieldCalculator.GetFieldStatistics(),
                        RelativisticProperties = ExtractRelativisticProperties(particles)
                    };

                    // 5. Check for de-duplication before adding
                    if (!_dataManager.Exists(docField))
                    {
                        _dataManager.AddDocument(docField);
                        Logger.Log($"Document '{text.Substring(0, Math.Min(50, text.Length))}...' added to training data.");
                    }
                    else
                    {
                        Logger.Log($"Duplicate document detected and skipped.");
                    }
                }
                catch (Exception ex)
                {
                    Logger.Log($"Error adding document: {ex.Message}");
                    throw;
                }
            }
        }

        /// <summary>
        /// Adds multiple documents to the training set.
        /// </summary>
        /// <param name="documents">The documents to add.</param>
        public void AddDocuments(IEnumerable<(string text, CultureInfo culture)> documents)
        {
            if (documents == null)
                throw new ArgumentNullException(nameof(documents));

            foreach (var (text, culture) in documents)
            {
                AddDocument(text, culture);
            }
        }

        /// <summary>
        /// Adds a document from a file.
        /// </summary>
        /// <param name="filePath">The path to the file.</param>
        /// <param name="culture">The culture context.</param>
        public void AddDocumentFromFile(string filePath, CultureInfo culture)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException("File path cannot be null or empty", nameof(filePath));
            
            if (!File.Exists(filePath))
                throw new FileNotFoundException($"File not found: {filePath}");

            string text = File.ReadAllText(filePath);
            AddDocument(text, culture);
        }

        /// <summary>
        /// Adds a document from a URL.
        /// </summary>
        /// <param name="url">The URL to fetch content from.</param>
        /// <param name="culture">The culture context.</param>
        public async Task AddDocumentFromUrlAsync(string url, CultureInfo culture)
        {
            if (string.IsNullOrWhiteSpace(url))
                throw new ArgumentException("URL cannot be null or empty", nameof(url));
            
            if (culture == null)
                throw new ArgumentNullException(nameof(culture));

            try
            {
                var webScraper = new WebScraper();
                string content = await webScraper.ScrapeTextAsync(url);
                AddDocument(content, culture);
            }
            catch (Exception ex)
            {
                Logger.Log($"Error adding document from URL '{url}': {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Trains the system on a batch of documents.
        /// </summary>
        /// <param name="batch">The batch of documents to train.</param>
        /// <param name="progressCallback">Optional progress callback.</param>
        public void TrainBatch(IEnumerable<(string text, CultureInfo culture)> batch, Action<int, int>? progressCallback = null)
        {
            if (batch == null)
                throw new ArgumentNullException(nameof(batch));

            var documents = batch.ToList();
            int total = documents.Count;
            int processed = 0;

            foreach (var (text, culture) in documents)
            {
                try
                {
                    AddDocument(text, culture);
                    processed++;
                    
                    progressCallback?.Invoke(processed, total);
                }
                catch (Exception ex)
                {
                    Logger.Log($"Error processing document {processed}/{total}: {ex.Message}");
                    // Continue processing other documents
                }
            }
        }

        /// <summary>
        /// Removes a document from the training set.
        /// </summary>
        /// <param name="documentId">The ID of the document to remove.</param>
        public void RemoveDocument(Guid documentId)
        {
            lock (_lockObject)
            {
                try
                {
                    _dataManager.RemoveDocument(documentId);
                    Logger.Log($"Document {documentId} removed from training data.");
                }
                catch (Exception ex)
                {
                    Logger.Log($"Error removing document {documentId}: {ex.Message}");
                    throw;
                }
            }
        }

        /// <summary>
        /// Updates an existing document.
        /// </summary>
        /// <param name="documentId">The ID of the document to update.</param>
        /// <param name="newText">The new text content.</param>
        /// <param name="newCulture">The new culture context.</param>
        public void UpdateDocument(Guid documentId, string newText, CultureInfo newCulture)
        {
            if (string.IsNullOrWhiteSpace(newText))
                throw new ArgumentException("New text cannot be null or empty", nameof(newText));
            
            if (newCulture == null)
                throw new ArgumentNullException(nameof(newCulture));

            lock (_lockObject)
            {
                try
                {
                    // Remove old document
                    _dataManager.RemoveDocument(documentId);
                    
                    // Add updated document
                    AddDocument(newText, newCulture);
                    
                    Logger.Log($"Document {documentId} updated successfully.");
                }
                catch (Exception ex)
                {
                    Logger.Log($"Error updating document {documentId}: {ex.Message}");
                    throw;
                }
            }
        }

        /// <summary>
        /// Validates the training data integrity.
        /// </summary>
        /// <returns>A dictionary containing validation results.</returns>
        public Dictionary<string, object> ValidateTrainingData()
        {
            lock (_lockObject)
            {
                var results = new Dictionary<string, object>();
                
                try
                {
                    var documents = _dataManager.GetAllDocuments();
                    
                    // Basic validation
                    results["TotalDocuments"] = documents.Count;
                    results["TotalParticles"] = documents.Sum(d => d.ParticleCount);
                    results["AverageStability"] = documents.Count > 0 ? documents.Average(d => d.StabilityScore) : 0.0;
                    results["AverageGoldenRatio"] = documents.Count > 0 ? documents.Average(d => d.GoldenRatioScore) : 0.0;
                    
                    // Check for duplicate fingerprints
                    var fingerprints = documents.Select(d => GetDocumentFingerprint(d)).ToList();
                    var duplicateCount = fingerprints.Count - fingerprints.Distinct().Count();
                    results["DuplicateFingerprints"] = duplicateCount;
                    
                    // Check for invalid documents
                    var invalidDocuments = documents.Where(d => !IsValidDocument(d)).ToList();
                    results["InvalidDocuments"] = invalidDocuments.Count;
                    
                    // Check for documents with missing black holes
                    var missingBlackHoles = documents.Where(d => d.SemanticBlackHole == null).ToList();
                    results["MissingBlackHoles"] = missingBlackHoles.Count;
                    
                    // Check for documents with empty key particles
                    var emptyKeyParticles = documents.Where(d => d.KeyParticles == null || d.KeyParticles.Count == 0).ToList();
                    results["EmptyKeyParticles"] = emptyKeyParticles.Count;
                    
                    results["ValidationStatus"] = (duplicateCount == 0 && invalidDocuments.Count == 0 && missingBlackHoles.Count == 0) ? "Valid" : "Issues Found";
                }
                catch (Exception ex)
                {
                    Logger.Log($"Error validating training data: {ex.Message}");
                    results["ValidationStatus"] = "Error";
                    results["ErrorMessage"] = ex.Message;
                }
                
                return results;
            }
        }

        /// <summary>
        /// Gets training statistics.
        /// </summary>
        /// <returns>Training statistics.</returns>
        public Dictionary<string, object> GetTrainingStatistics()
        {
            lock (_lockObject)
            {
                var stats = new Dictionary<string, object>
                {
                    ["TotalDocuments"] = _dataManager.GetDocumentCount(),
                    ["TotalParticles"] = _dataManager.GetTotalParticleCount(),
                    ["AverageStability"] = _dataManager.GetAverageStability(),
                    ["AverageGoldenRatio"] = _dataManager.GetAverageGoldenRatio(),
                    ["CultureDistribution"] = _dataManager.GetCultureDistribution(),
                    ["LastTrainingDate"] = _dataManager.GetLastTrainingDate(),
                    ["DataSize"] = _dataManager.GetDataSize(),
                    ["CacheHitRate"] = _stabilizer.GetStabilizationStatistics()["AverageCorrectionProbability"],
                    ["FieldCalculationCount"] = _fieldCalculator.GetFieldStatistics()["ParticleCount"],
                    ["ResonanceEngineStats"] = _resonanceEngine.GetEngineStatistics(),
                    ["RelativityEngineStats"] = _relativityEngine.GetSystemStatistics()
                };

                return stats;
            }
        }

        /// <summary>
        /// Exports training data to a file.
        /// </summary>
        /// <param name="filePath">The file path to export to.</param>
        /// <param name="format">The export format ("json" or "binary").</param>
        public void ExportData(string filePath, string format = "json")
        {
            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException("File path cannot be null or empty", nameof(filePath));
            
            if (string.IsNullOrWhiteSpace(format))
                format = "json";

            lock (_lockObject)
            {
                try
                {
                    if (format.ToLower() == "json")
                    {
                        var data = _dataManager.GetAllDocuments();
                        string json = System.Text.Json.JsonSerializer.Serialize(data, new System.Text.Json.JsonSerializerOptions { WriteIndented = true });
                        File.WriteAllText(filePath, json);
                    }
                    else if (format.ToLower() == "binary")
                    {
                        _dataManager.SaveAll(); // Binary save is handled by DataManager
                    }
                    else
                    {
                        throw new ArgumentException($"Unsupported format: {format}");
                    }
                    
                    Logger.Log($"Training data exported to {filePath} in {format} format.");
                }
                catch (Exception ex)
                {
                    Logger.Log($"Error exporting data: {ex.Message}");
                    throw;
                }
            }
        }

        /// <summary>
        /// Imports training data from a file.
        /// </summary>
        /// <param name="filePath">The file path to import from.</param>
        /// <param name="format">The import format ("json" or "binary").</param>
        public void ImportData(string filePath, string format = "json")
        {
            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException("File path cannot be null or empty", nameof(filePath));
            
            if (string.IsNullOrWhiteSpace(format))
                format = "json";

            lock (_lockObject)
            {
                try
                {
                    if (format.ToLower() == "json")
                    {
                        string json = File.ReadAllText(filePath);
                        var documents = System.Text.Json.JsonSerializer.Deserialize<List<DocumentField>>(json);
                        
                        foreach (var doc in documents)
                        {
                            if (!_dataManager.Exists(doc))
                            _dataManager.AddDocument(doc);
                        }
                    }
                    else if (format.ToLower() == "binary")
                    {
                        _dataManager.LoadAll(); // Binary load is handled by DataManager
                    }
                    else
                    {
                        throw new ArgumentException($"Unsupported format: {format}");
                    }
                    
                    Logger.Log($"Training data imported from {filePath} in {format} format.");
                }
                catch (Exception ex)
                {
                    Logger.Log($"Error importing data: {ex.Message}");
                    throw;
                }
            }
        }

        /// <summary>
        /// Clears all training data.
        /// </summary>
        public void ClearAllData()
        {
            lock (_lockObject)
            {
                try
                {
                    _dataManager.ClearAllData();
                    Logger.Log("All training data cleared.");
                }
                catch (Exception ex)
                {
                    Logger.Log($"Error clearing data: {ex.Message}");
                    throw;
                }
            }
        }

        /// <summary>
        /// Optimizes the training data by removing duplicates and invalid entries.
        /// </summary>
        public void OptimizeData()
        {
            lock (_lockObject)
            {
                try
                {
                    var documents = _dataManager.GetAllDocuments();
                    var optimizedDocuments = new List<DocumentField>();
                    
                    foreach (var doc in documents)
                    {
                        if (IsValidDocument(doc) && !optimizedDocuments.Any(d => GetDocumentFingerprint(d) == GetDocumentFingerprint(doc)))
                        {
                            optimizedDocuments.Add(doc);
                        }
                    }
                    
                    // Clear and re-add optimized documents
                    _dataManager.ClearAllData();
                    foreach (var doc in optimizedDocuments)
                    {
                        _dataManager.AddDocument(doc);
                    }
                    
                    Logger.Log($"Training data optimized. Removed {documents.Count - optimizedDocuments.Count} duplicate/invalid entries.");
                }
                catch (Exception ex)
                {
                    Logger.Log($"Error optimizing data: {ex.Message}");
                    throw;
                }
            }
        }

        /// <summary>
        /// Saves all training data.
        /// </summary>
        public void Save()
        {
            lock (_lockObject)
            {
                try
                {
                    _dataManager.SaveAll();
                    Logger.Log("Training data saved successfully.");
                }
                catch (Exception ex)
                {
                    Logger.Log($"Error saving training data: {ex.Message}");
                    throw;
                }
            }
        }

        /// <summary>
        /// Extracts relativistic properties from particles.
        /// </summary>
        /// <param name="particles">The particles to analyze.</param name="returns>Dictionary of relativistic properties.</returns>
        private Dictionary<string, object> ExtractRelativisticProperties(List<IInformationParticle> particles)
        {
            var properties = new Dictionary<string, object>();
            
            foreach (var particle in particles.Take(10)) // Limit for performance
            {
                var props = _relativityEngine.CalculateParticleProperties(particle);
                properties[particle.Id.ToString()] = new Dictionary<string, object>
                {
                    ["RestMass"] = props.RestMass,
                    ["RelativisticMass"] = props.RelativisticMass,
                    ["Velocity"] = props.Velocity,
                    ["TimeDilation"] = props.TimeDilationFactor,
                    ["TotalEnergy"] = props.TotalEnergy
                };
            }

            return properties;
        }

        /// <summary>
        /// Gets a unique fingerprint for a document.
        /// </summary>
        /// <param name="document">The document to fingerprint.</param>
        /// <returns>The document fingerprint.</returns>
        private string GetDocumentFingerprint(DocumentField document)
        {
            var fingerprint = new StringBuilder();
            
            // Include semantic black hole
            if (document.SemanticBlackHole != null)
            {
                fingerprint.Append(document.SemanticBlackHole.RawValue);
            }
            
            // Include key particles
            if (document.KeyParticles != null)
            {
                fingerprint.Append(string.Join("|", document.KeyParticles.OrderBy(p => p)));
            }
            
            // Include culture
            fingerprint.Append(document.Culture.Name);
            
            // Include particle count and stability score
            fingerprint.Append(document.ParticleCount);
            fingerprint.Append(document.StabilityScore.ToString("F3"));
            
            return fingerprint.ToString();
        }

        /// <summary>
        /// Validates if a document is valid.
        /// </summary>
        /// <param name="document">The document to validate.</param>
        /// <returns>True if the document is valid.</returns>
        private bool IsValidDocument(DocumentField document)
        {
            try
            {
                document.ValidateIntegrity();
                
                // Check for required fields
                if (string.IsNullOrWhiteSpace(document.OriginalText))
                    return false;
                
                if (document.Culture == null)
                    return false;
                
                if (document.ParticleCount <= 0)
                    return false;
                
                if (document.StabilityScore < 0 || document.StabilityScore > 1)
                    return false;
                
                if (document.GoldenRatioScore < 0 || document.GoldenRatioScore > 1)
                    return false;
                
                if (document.TrainingDate == default)
                    return false;
                
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}