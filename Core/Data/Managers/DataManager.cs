using System.Globalization;
using System.Linq;
using System.Text.Json;
using ProjectPrometheus.Core.Data.Models;
using ProjectPrometheus.Core.Data.Serialization;
using ProjectPrometheus.Core.Interfaces;
using ProjectPrometheus.Core.Utils;

namespace ProjectPrometheus.Core.Data.Managers
{
    /// <summary>
    /// Manages all data operations for the UIFT system.
    /// Implements complete CRUD operations with de-duplication and persistence.
    /// </summary>
    public class DataManager
    {
        private readonly object _lockObject = new object();
        private readonly string _dataPath;
        private readonly BinarySerializer _binarySerializer;
        private TrainedData _trainedData;
        private SettingsModel _settings;
        private LexiconManager _lexiconManager;
        private readonly Dictionary<string, DocumentField> _documentCache;
        private readonly Dictionary<string, List<DocumentField>> _cultureCache;
        private readonly Dictionary<string, double> _semanticCache;

        public DataManager(string dataPath)
        {
            _dataPath = dataPath ?? throw new ArgumentNullException(nameof(dataPath));
            _binarySerializer = new BinarySerializer();
            _lexiconManager = new LexiconManager();
            _documentCache = new Dictionary<string, DocumentField>();
            _cultureCache = new Dictionary<string, List<DocumentField>>();
            _semanticCache = new Dictionary<string, double>();
            
            InitializeData();
        }

        public LexiconManager LexiconManager => _lexiconManager;

        /// <summary>
        /// Initializes the data manager.
        /// </summary>
        private void InitializeData()
        {
            lock (_lockObject)
            {
                try
                {
                    // Ensure data directory exists
                    Directory.CreateDirectory(_dataPath);
                    
                    // Load or create trained data
                    LoadTrainedData();
                    
                    // Load or create settings
                    LoadSettings();
                    
                    // Load lexicon
                    _lexiconManager.LoadLexicon(_dataPath);
                    
                    // Build caches
                    BuildCaches();
                    
                    Logger.Log("Data manager initialized successfully.");
                }
                catch (Exception ex)
                {
                    Logger.LogException(ex, "Error initializing data manager");
                    throw;
                }
            }
        }

        /// <summary>
        /// Loads all data from storage.
        /// </summary>
        public void LoadAll()
        {
            lock (_lockObject)
            {
                try
                {
                    LoadTrainedData();
                    LoadSettings();
                    _lexiconManager.LoadLexicon(_dataPath);
                    BuildCaches();
                    
                    Logger.Log("All data loaded successfully.");
                }
                catch (Exception ex)
                {
                    Logger.LogException(ex, "Error loading data");
                    throw;
                }
            }
        }

        /// <summary>
        /// Saves all data to storage.
        /// </summary>
        public void SaveAll()
        {
            lock (_lockObject)
            {
                try
                {
                    SaveTrainedData();
                    SaveSettings();
                    _lexiconManager.SaveLexicon(_dataPath);
                    
                    Logger.Log("All data saved successfully.");
                }
                catch (Exception ex)
                {
                    Logger.LogException(ex, "Error saving data");
                    throw;
                }
            }
        }

        /// <summary>
        /// Adds a document to the trained data.
        /// </summary>
        public void AddDocument(DocumentField document)
        {
            if (document == null)
                throw new ArgumentNullException(nameof(document));

            lock (_lockObject)
            {
                try
                {
                    document.ValidateIntegrity();
                    
                    // Check for de-duplication
                    if (Exists(document))
                    {
                        Logger.Log($"Duplicate document detected and skipped: {document.Id}");
                        return;
                    }
                    
                    // Add to trained data
                    _trainedData.Documents.Add(document);
                    
                    // Update caches
                    UpdateCaches(document);
                    
                    // Update statistics
                    _trainedData.UpdateStatistics();
                    
                    // Auto-save if enabled
                    if (_settings.AutoSave)
                    {
                        SaveTrainedData();
                    }
                    
                    Logger.Log($"Document {document.Id} added successfully.");
                }
                catch (Exception ex)
                {
                    Logger.LogException(ex, "Error adding document");
                    throw;
                }
            }
        }

        /// <summary>
        /// Checks if a document already exists.
        /// </summary>
        public bool Exists(DocumentField document)
        {
            if (document == null)
                return false;

            lock (_lockObject)
            {
                try
                {
                    // Create document fingerprint
                    string fingerprint = CreateDocumentFingerprint(document);
                    
                    // Check against existing documents
                    foreach (var existingDoc in _trainedData.Documents)
                    {
                        string existingFingerprint = CreateDocumentFingerprint(existingDoc);
                        if (fingerprintsAreEqual(fingerprint, existingFingerprint))
                        {
                            return true;
                        }
                    }
                    
                    return false;
                }
                catch (Exception ex)
                {
                    Logger.LogException(ex, "Error checking document existence");
                    return false;
                }
            }
        }

        /// <summary>
        /// Finds the best matching document for a query.
        /// </summary>
        public DocumentField? FindBestMatch(string query, CultureInfo culture)
        {
            if (string.IsNullOrWhiteSpace(query))
                return null;

            if (culture == null)
                throw new ArgumentNullException(nameof(culture));

            lock (_lockObject)
            {
                try
                {
                    // Get documents for the specified culture
                    if (!_cultureCache.ContainsKey(culture.Name))
                        return null;
                    
                    var candidates = _cultureCache[culture.Name];
                    if (candidates.Count == 0)
                        return null;

                    // Calculate match scores
                    var scoredDocuments = new List<(DocumentField doc, double score)>();
                    
                    foreach (var doc in candidates)
                    {
                        double score = CalculateMatchScore(doc, query, culture);
                        if (score > 0.1)
                        {
                            scoredDocuments.Add((doc, score));
                        }
                    }
                    
                    // Return best match
                    var bestMatch = scoredDocuments.OrderByDescending(x => x.score).FirstOrDefault();
                    return bestMatch?.doc;
                }
                catch (Exception ex)
                {
                    Logger.LogException(ex, "Error finding best match");
                    return null;
                }
            }
        }

        /// <summary>
        /// Gets all documents.
        /// </summary>
        public List<DocumentField> GetAllDocuments()
        {
            lock (_lockObject)
            {
                return new List<DocumentField>(_trainedData.Documents);
            }
        }

        /// <summary>
        /// Gets document count.
        /// </summary>
        public int GetDocumentCount()
        {
            lock (_lockObject)
            {
                return _trainedData.Documents.Count;
            }
        }

        /// <summary>
        /// Gets total particle count.
        /// </summary>
        public int GetTotalParticleCount()
        {
            lock (_lockObject)
            {
                return _trainedData.TotalParticles;
            }
        }

        /// <summary>
        /// Gets average stability score.
        /// </summary>
        public double GetAverageStability()
        {
            lock (_lockObject)
            {
                return _trainedData.Documents.Count > 0 ? 
                    _trainedData.Documents.Average(d => d.StabilityScore) : 0.0;
            }
        }

        /// <summary>
        /// Gets average golden ratio score.
        /// </summary>
        public double GetAverageGoldenRatio()
        {
            lock (_lockObject)
            {
                return _trainedData.Documents.Count > 0 ? 
                    _trainedData.Documents.Average(d => d.GoldenRatioScore) : 0.0;
            }
        }

        /// <summary>
        /// Gets culture distribution.
        /// </summary>
        public Dictionary<string, int> GetCultureDistribution()
        {
            lock (_lockObject)
            {
                return new Dictionary<string, int>(_trainedData.CultureDistribution);
            }
        }

        /// <summary>
        /// Gets available cultures.
        /// </summary>
        public List<string> GetAvailableCultures()
        {
            lock (_lockObject)
            {
                return _trainedData.CultureDistribution.Keys.ToList();
            }
        }

        /// <summary>
        /// Gets last training date.
        /// </summary>
        public DateTime GetLastTrainingDate()
        {
            lock (_lockObject)
            {
                return _trainedData.LastUpdated;
            }
        }

        /// <summary>
        /// Gets current settings.
        /// </summary>
        public SettingsModel GetSettings()
        {
            lock (_lockObject)
            {
                return _settings;
            }
        }

        /// <summary>
        /// Updates settings.
        /// </summary>
        public void UpdateSettings(SettingsModel settings)
        {
            if (settings == null)
                throw new ArgumentNullException(nameof(settings));

            lock (_lockObject)
            {
                try
                {
                    settings.ValidateIntegrity();
                    _settings = settings;
                    SaveSettings();
                    
                    Logger.Log("Settings updated successfully.");
                }
                catch (Exception ex)
                {
                    Logger.LogException(ex, "Error updating settings");
                    throw;
                }
            }
        }

        /// <summary>
        /// Clears all data.
        /// </summary>
        public void ClearAllData()
        {
            lock (_lockObject)
            {
                try
                {
                    _trainedData.Documents.Clear();
                    _documentCache.Clear();
                    _cultureCache.Clear();
                    _semanticCache.Clear();
                    _trainedData.UpdateStatistics();
                    SaveTrainedData();
                    
                    Logger.Log("All data cleared successfully.");
                }
                catch (Exception ex)
                {
                    Logger.LogException(ex, "Error clearing data");
                    throw;
                }
            }
        }

        /// <summary>
        /// Gets documents by culture.
        /// </summary>
        public List<DocumentField> GetDocumentsByCulture(string cultureName)
        {
            if (string.IsNullOrWhiteSpace(cultureName))
                return new List<DocumentField>();

            lock (_lockObject)
            {
                return _cultureCache.GetValueOrDefault(cultureName, new List<DocumentField>());
            }
        }

        /// <summary>
        /// Gets documents by date range.
        /// </summary>
        public List<DocumentField> GetDocumentsByDateRange(DateTime startDate, DateTime endDate)
        {
            lock (_lockObject)
            {
                return _trainedData.Documents
                    .Where(d => d.TrainingDate >= startDate && d.TrainingDate <= endDate)
                    .OrderBy(d => d.TrainingDate)
                    .ToList();
            }
        }

        /// <summary>
        /// Searches documents by content.
        /// </summary>
        public List<DocumentField> SearchDocuments(string searchTerm, string cultureName = null)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
                return new List<DocumentField>();

            lock (_lockObject)
            {
                var documents = _trainedData.Documents.AsEnumerable();
                
                if (!string.IsNullOrWhiteSpace(cultureName))
                {
                    documents = documents.Where(d => d.Culture.Name == cultureName);
                }
                
                return documents
                    .Where(d => d.OriginalText.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                                d.KeyParticles.Any(kp => kp.Contains(searchTerm, StringComparison.OrdinalIgnoreCase)))
                    .ToList();
            }
        }

        /// <summary>
        /// Gets document by ID.
        /// </summary>
        public DocumentField? GetDocumentById(Guid id)
        {
            lock (_lockObject)
            {
                return _trainedData.Documents.FirstOrDefault(d => d.Id == id);
            }
        }

        /// <summary>
        /// Updates an existing document.
        /// </summary>
        public void UpdateDocument(DocumentField document)
        {
            if (document == null)
                throw new ArgumentNullException(nameof(document));

            lock (_lockObject)
            {
                try
                {
                    document.ValidateIntegrity();
                    
                    var existingDoc = _trainedData.Documents.FirstOrDefault(d => d.Id == document.Id);
                    if (existingDoc == null)
                    {
                        throw new ArgumentException($"Document with ID {document.Id} not found.");
                    }
                    
                    // Update document
                    var index = _trainedData.Documents.IndexOf(existingDoc);
                    _trainedData.Documents[index] = document;
                    
                    // Update caches
                    UpdateCaches(document);
                    
                    // Update statistics
                    _trainedData.UpdateStatistics();
                    
                    // Auto-save if enabled
                    if (_settings.AutoSave)
                    {
                        SaveTrainedData();
                    }
                    
                    Logger.Log($"Document {document.Id} updated successfully.");
                }
                catch (Exception ex)
                {
                    Logger.LogException(ex, "Error updating document");
                    throw;
                }
            }
        }

        /// <summary>
        /// Deletes a document.
        /// </summary>
        public void DeleteDocument(Guid id)
        {
            lock (_lockObject)
            {
                try
                {
                    var document = _trainedData.Documents.FirstOrDefault(d => d.Id == id);
                    if (document == null)
                    {
                        throw new ArgumentException($"Document with ID {id} not found.");
                    }
                    
                    _trainedData.Documents.Remove(document);
                    
                    // Update caches
                    _documentCache.Remove(id.ToString());
                    if (_cultureCache.ContainsKey(document.Culture.Name))
                    {
                        _cultureCache[document.Culture.Name].Remove(document);
                    }
                    
                    // Update statistics
                    _trainedData.UpdateStatistics();
                    
                    // Auto-save if enabled
                    if (_settings.AutoSave)
                    {
                        SaveTrainedData();
                    }
                    
                    Logger.Log($"Document {id} deleted successfully.");
                }
                catch (Exception ex)
                {
                    Logger.LogException(ex, "Error deleting document");
                    throw;
                }
            }
        }

        /// <summary>
        /// Gets statistics summary.
        /// </summary>
        public Dictionary<string, object> GetStatisticsSummary()
        {
            lock (_lockObject)
            {
                return new Dictionary<string, object>
                {
                    ["TotalDocuments"] = _trainedData.Documents.Count,
                    ["TotalParticles"] = _trainedData.TotalParticles,
                    ["AverageStability"] = GetAverageStability(),
                    ["AverageGoldenRatio"] = GetAverageGoldenRatio(),
                    ["CultureDistribution"] = GetCultureDistribution(),
                    ["LastTrainingDate"] = GetLastTrainingDate(),
                    ["DataSize"] = _trainedData.TotalSize,
                    ["CacheSize"] = _documentCache.Count,
                    ["AvailableCultures"] = GetAvailableCultures().Count
                };
            }
        }

        /// <summary>
        /// Loads trained data from file.
        /// </summary>
        private void LoadTrainedData()
        {
            string filePath = Path.Combine(_dataPath, "TrainedData.bin");
            
            if (File.Exists(filePath))
            {
                try
                {
                    _trainedData = _binarySerializer.Deserialize<TrainedData>(filePath);
                    _trainedData.ValidateIntegrity();
                    Logger.Log($"Loaded {_trainedData.Documents.Count} documents from trained data.");
                }
                catch (Exception ex)
                {
                    Logger.LogException(ex, "Error loading trained data");
                    _trainedData = CreateNewTrainedData();
                }
            }
            else
            {
                _trainedData = CreateNewTrainedData();
            }
        }

        /// <summary>
        /// Saves trained data to file.
        /// </summary>
        private void SaveTrainedData()
        {
            string filePath = Path.Combine(_dataPath, "TrainedData.bin");
            
            try
            {
                _trainedData.UpdateStatistics();
                _trainedData.ValidateIntegrity();
                _binarySerializer.Serialize(_trainedData, filePath);
                
                // Also save as JSON for debugging
                string jsonPath = Path.Combine(_dataPath, "TrainedData.json");
                File.WriteAllText(jsonPath, JsonSerializer.Serialize(_trainedData, new JsonSerializerOptions { WriteIndented = true }));
                
                Logger.Log($"Trained data saved to {filePath}");
            }
            catch (Exception ex)
            {
                Logger.LogException(ex, "Error saving trained data");
                throw;
            }
        }

        /// <summary>
        /// Loads settings from file.
        /// </summary>
        private void LoadSettings()
        {
            string filePath = Path.Combine(_dataPath, "settings.json");
            
            if (File.Exists(filePath))
            {
                try
                {
                    string json = File.ReadAllText(filePath);
                    _settings = JsonSerializer.Deserialize<SettingsModel>(json) ?? CreateNewSettings();
                    _settings.ValidateIntegrity();
                    Logger.Log("Settings loaded successfully.");
                }
                catch (Exception ex)
                {
                    Logger.LogException(ex, "Error loading settings");
                    _settings = CreateNewSettings();
                }
            }
            else
            {
                _settings = CreateNewSettings();
            }
        }

        /// <summary>
        /// Saves settings to file.
        /// </summary>
        private void SaveSettings()
        {
            string filePath = Path.Combine(_dataPath, "settings.json");
            
            try
            {
                _settings.LastSaved = DateTime.UtcNow;
                _settings.ValidateIntegrity();
                
                string json = JsonSerializer.Serialize(_settings, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(filePath, json);
                
                Logger.Log($"Settings saved to {filePath}");
            }
            catch (Exception ex)
            {
                Logger.LogException(ex, "Error saving settings");
                throw;
            }
        }

        /// <summary>
        /// Creates new trained data.
        /// </summary>
        private TrainedData CreateNewTrainedData()
        {
            var trainedData = new TrainedData
            {
                Id = Guid.NewGuid(),
                CreatedDate = DateTime.UtcNow,
                LastUpdated = DateTime.UtcNow
            };
            
            trainedData.UpdateStatistics();
            return trainedData;
        }

        /// <summary>
        /// Creates new settings.
        /// </summary>
        private SettingsModel CreateNewSettings()
        {
            return new SettingsModel
            {
                Id = Guid.NewGuid(),
                LastSaved = DateTime.UtcNow
            };
        }

        /// <summary>
        /// Builds caches for performance optimization.
        /// </summary>
        private void BuildCaches()
        {
            _documentCache.Clear();
            _cultureCache.Clear();
            _semanticCache.Clear();
            
            foreach (var document in _trainedData.Documents)
            {
                UpdateCaches(document);
            }
        }

        /// <summary>
        /// Updates caches with a new document.
        /// </summary>
        private void UpdateCaches(DocumentField document)
        {
            // Document cache
            _documentCache[document.Id.ToString()] = document;
            
            // Culture cache
            if (!_cultureCache.ContainsKey(document.Culture.Name))
            {
                _cultureCache[document.Culture.Name] = new List<DocumentField>();
            }
            _cultureCache[document.Culture.Name].Add(document);
            
            // Semantic cache
            foreach (var keyParticle in document.KeyParticles)
            {
                if (!_semanticCache.ContainsKey(keyParticle))
                {
                    _semanticCache[keyParticle] = 0.0;
                }
                _semanticCache[keyParticle] += document.StabilityScore;
            }
        }

        /// <summary>
        /// Creates a fingerprint for document comparison.
        /// </summary>
        private string CreateDocumentFingerprint(DocumentField document)
        {
            var fingerprint = new StringBuilder();
            
            // Include semantic black hole
            if (document.SemanticBlackHole != null)
            {
                fingerprint.Append(document.SemanticBlackHole.RawValue);
                fingerprint.Append("|");
            }
            
            // Include key particles (sorted for consistency)
            var sortedKeyParticles = document.KeyParticles.OrderBy(k => k).ToList();
            fingerprint.Append(string.Join(",", sortedKeyParticles));
            fingerprint.Append("|");
            
            // Include culture
            fingerprint.Append(document.Culture.Name);
            fingerprint.Append("|");
            
            // Include particle count
            fingerprint.Append(document.ParticleCount);
            
            return fingerprint.ToString();
        }

        /// <summary>
        /// Compares two document fingerprints.
        /// </summary>
        private bool fingerprintsAreEqual(string fingerprint1, string fingerprint2)
        {
            return string.Equals(fingerprint1, fingerprint2, StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// Calculates match score between document and query.
        /// </summary>
        private double CalculateMatchScore(DocumentField document, string query, CultureInfo culture)
        {
            double score = 0.0;
            var queryWords = query.ToLower().Split(new[] { ' ', '\t', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);
            var documentWords = document.OriginalText.ToLower().Split(new[] { ' ', '\t', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);
            
            // Keyword overlap
            foreach (var queryWord in queryWords)
            {
                if (documentWords.Any(docWord => docWord.Contains(queryWord) || queryWord.Contains(docWord)))
                {
                    score += 1.0;
                }
            }
            
            // Key particles match
            foreach (var keyParticle in document.KeyParticles)
            {
                if (queryWords.Any(qWord => keyParticle.ToLower().Contains(qWord) || qWord.Contains(keyParticle.ToLower())))
                {
                    score += 0.5;
                }
            }
            
            // Normalize score
            return queryWords.Length > 0 ? score / queryWords.Length : 0.0;
        }

        /// <summary>
        /// Validates the integrity of the data manager.
        /// </summary>
        public void ValidateIntegrity()
        {
            lock (_lockObject)
            {
                if (_trainedData == null)
                    throw new InvalidOperationException("Trained data cannot be null");
                
                if (_settings == null)
                    throw new InvalidOperationException("Settings cannot be null");
                
                if (_lexiconManager == null)
                    throw new InvalidOperationException("Lexicon manager cannot be null");
                
                if (_documentCache == null)
                    throw new InvalidOperationException("Document cache cannot be null");
                
                if (_cultureCache == null)
                    throw new InvalidOperationException("Culture cache cannot be null");
                
                if (_semanticCache == null)
                    throw new InvalidOperationException("Semantic cache cannot be null");
                
                _trainedData.ValidateIntegrity();
                _settings.ValidateIntegrity();
            }
        }
    }
}