using System;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using ProjectPrometheus.Core.Interfaces;
using ProjectPrometheus.Core.Particles;
using ProjectPrometheus.Core.Fields;
using ProjectPrometheus.Core.Data.Managers;
using ProjectPrometheus.Core.Data.Models;

namespace ProjectPrometheus.Core.Engines
{
    /// <summary>
    /// Responds to user queries by analyzing trained data.
    /// </summary>
    public class UiftResponder
    {
        private readonly object _lockObject = new object();
        private readonly DataManager _dataManager;
        private readonly QuantumStabilizer _stabilizer;
        private readonly ElectroSemanticField _fieldCalculator;
        private readonly GoldenResonanceEngine _resonanceEngine;
        private readonly RelativityEngine _relativityEngine;
        private readonly Dictionary<string, DateTime> _queryCache;
        private readonly int _maxCacheSize;
        private readonly TimeSpan _cacheExpiryTime;

        public UiftResponder(DataManager dataManager)
        {
            _dataManager = dataManager ?? throw new ArgumentNullException(nameof(dataManager));
            _stabilizer = new QuantumStabilizer(dataManager.LexiconManager);
            _fieldCalculator = new ElectroSemanticField();
            _resonanceEngine = new GoldenResonanceEngine();
            _relativityEngine = new RelativityEngine();
            _queryCache = new Dictionary<string, DateTime>();
            _maxCacheSize = 1000;
            _cacheExpiryTime = TimeSpan.FromMinutes(30);
            
            // Load data on initialization
            _dataManager.LoadAll();
        }

        /// <summary>
        /// Asks a question and gets a response.
        /// </summary>
        /// <param name="question">The question to ask.</param>
        /// <param name="culture">The culture context.</param>
        /// <returns>The response.</returns>
        public string Ask(string question, CultureInfo culture)
        {
            if (string.IsNullOrWhiteSpace(question))
                throw new ArgumentException("Question cannot be null or empty", nameof(question));
            
            if (culture == null)
                throw new ArgumentNullException(nameof(culture));

            lock (_lockObject)
            {
                try
                {
                    // Check cache first
                    string cacheKey = $"{question.ToLower()}_{culture.Name}";
                    if (_queryCache.TryGetValue(cacheKey, out DateTime cachedTime) && 
                        DateTime.UtcNow - cachedTime < _cacheExpiryTime)
                    {
                        return GetCachedResponse(cacheKey);
                    }

                    // 1. Stabilize the query
                    var queryParticles = _stabilizer.StabilizeInput(question, culture);
                    var queryToken = queryParticles.FirstOrDefault()?.RawValue;

                    // 2. Find best match in trained data
                    var bestMatch = FindBestMatch(queryParticles, culture);

                    if (bestMatch == null)
                    {
                        string response = GenerateNoMatchResponse(question, culture);
                        CacheResponse(cacheKey, response);
                        return response;
                    }

                    // 3. Generate a structured response
                    string response = GenerateResponse(bestMatch, question, culture);
                    CacheResponse(cacheKey, response);
                    
                    return response;
                }
                catch (Exception ex)
                {
                    Logger.Log($"Error processing question: {ex.Message}");
                    return GenerateErrorResponse(question, culture);
                }
            }
        }

        /// <summary>
        /// Asks a question asynchronously.
        /// </summary>
        /// <param name="question">The question to ask.</param>
        /// <param name="culture">The culture context.</param>
        /// <returns>The response.</returns>
        public async Task<string> AskAsync(string question, CultureInfo culture)
        {
            return await Task.Run(() => Ask(question, culture));
        }

        /// <summary>
        /// Asks multiple questions and returns responses.
        /// </summary>
        /// <param name="questions">The questions to ask.</param name="culture">The culture context.</param>
        /// <returns>A dictionary of questions to responses.</returns>
        public Dictionary<string, string> AskMultiple(IEnumerable<string> questions, CultureInfo culture)
        {
            if (questions == null)
                throw new ArgumentNullException(nameof(questions));
            
            if (culture == null)
                throw new ArgumentNullException(nameof(culture));

            var responses = new Dictionary<string, string>();
            
            foreach (string question in questions)
            {
                try
                {
                    string response = Ask(question, culture);
                    responses[question] = response;
                }
                catch (Exception ex)
                {
                    Logger.Log($"Error processing question '{question}': {ex.Message}");
                    responses[question] = GenerateErrorResponse(question, culture);
                }
            }

            return responses;
        }

        /// <summary>
        /// Finds similar documents based on query particles.
        /// </summary>
        /// <param name="queryParticles">The query particles.</param>
        /// <param name="culture">The culture context.</param>
        <returns>The best matching document field.</returns>
        private DocumentField? FindBestMatch(List<IInformationParticle> queryParticles, CultureInfo culture)
        {
            if (queryParticles.Count == 0) return null;

            var documents = _dataManager.GetAllDocuments()
                .Where(d => d.Culture.Name == culture.Name)
                .ToList();

            if (documents.Count == 0) return null;

            // Calculate similarity scores for all documents
            var documentScores = new List<(DocumentField doc, double score)>();
            
            foreach (var doc in documents)
            {
                double score = CalculateDocumentSimilarity(queryParticles, doc);
                documentScores.Add((doc, score));
            }

            // Sort by score and return the best match
            documentScores.Sort((a, b) => b.score.CompareTo(a.score));
            
            return documentScores.Count > 0 && documentScores[0].score > 0.1 ? documentScores[0].doc : null;
        }

        /// <summary>
        /// Calculates similarity between query particles and a document.
        /// </summary>
        /// <param name="queryParticles">The query particles.</param>
        /// <param name="document">The document to compare.</param>
        /// <returns>The similarity score.</returns>
        private double CalculateDocumentSimilarity(List<IInformationParticle> queryParticles, DocumentField document)
        {
            if (queryParticles.Count == 0) return 0.0;

            double totalScore = 0.0;
            int matches = 0;

            // Calculate field for query particles
            _fieldCalculator.CalculateField(queryParticles);
            var queryFieldStats = _fieldCalculator.GetFieldStatistics();

            // Compare with document field statistics
            if (document.FieldStatistics != null)
            {
                // Compare stability scores
                double stabilityDiff = Math.Abs((queryFieldStats.GetValueOrDefault("AverageStability", 0.0) as double? ?? 0.0) - document.StabilityScore);
                double stabilityScore = Math.Max(0, 1.0 - stabilityDiff);
                totalScore += stabilityScore * 0.3;
                matches++;
            }

            // Compare key particles
            if (document.KeyParticles != null && document.KeyParticles.Count > 0)
            {
                var queryKeyParticles = _fieldCalculator.GetKeyParticles(10).Select(p => p.RawValue).ToList();
                double keyParticleOverlap = CalculateKeyParticleOverlap(queryKeyParticles, document.KeyParticles);
                totalScore += keyParticleOverlap * 0.4;
                matches++;
            }

            // Compare semantic black hole
            if (document.SemanticBlackHole != null && queryFieldStats.ContainsKey("SemanticBlackHoleId"))
            {
                // Simple comparison based on black hole presence
                totalScore += 0.3;
                matches++;
            }

            return matches > 0 ? totalScore / matches : 0.0;
        }

        /// <summary>
        /// Calculates overlap between key particle lists.
        /// </summary>
        /// <param name="particles1">First particle list.</param>
        /// <param name="particles2">Second particle list.</param>
        /// <returns>The overlap score.</returns>
        private double CalculateKeyParticleOverlap(List<string> particles1, List<string> particles2)
        {
            if (particles1.Count == 0 || particles2.Count == 0) return 0.0;

            var set1 = new HashSet<string>(particles1);
            var set2 = new HashSet<string>(particles2);
            
            set1.IntersectWith(set2);
            double overlap = set1.Count;
            
            double maxCount = Math.Max(particles1.Count, particles2.Count);
            return maxCount > 0 ? overlap / maxCount : 0.0;
        }

        /// <summary>
        /// Generates a response based on the best match.
        /// </summary>
        /// <param name="doc">The matching document.</param>
        /// <param name="question">The original question.</param>
        /// <param name="culture">The culture context.</param>
        /// <returns>The generated response.</returns>
        private string GenerateResponse(DocumentField doc, string question, CultureInfo culture)
        {
            var responseBuilder = new StringBuilder();

            // Header
            responseBuilder.AppendLine("[UIFT Response]");
            responseBuilder.AppendLine($"Culture: {culture.Name}");
            responseBuilder.AppendLine($"Confidence: {CalculateConfidence(doc, question):P1}");
            responseBuilder.AppendLine($"Query: {question}");
            responseBuilder.AppendLine($"Document ID: {doc.Id}");
            responseBuilder.AppendLine();

            // Direct Answer Section
            responseBuilder.AppendLine("=== Direct Answer ===");
            responseBuilder.AppendLine(GenerateDirectAnswer(doc, question, culture));
            responseBuilder.AppendLine();

            // Deep Analysis Section
            responseBuilder.AppendLine("=== Deep Analysis ===");
            responseBuilder.AppendLine(GenerateDeepAnalysis(doc, question, culture));
            responseBuilder.AppendLine();

            // Field Analysis Section
            responseBuilder.AppendLine("=== Field Analysis ===");
            responseBuilder.AppendLine(GenerateFieldAnalysis(doc, culture));
            responseBuilder.AppendLine();

            // Golden Resonance Section
            responseBuilder.AppendLine("=== Golden Resonance ===");
            responseBuilder.AppendLine(GenerateGoldenResonanceAnalysis(doc, culture));
            responseBuilder.AppendLine();

            // Relativistic Analysis Section
            responseBuilder.AppendLine("=== Relativistic Analysis ===");
            responseBuilder.AppendLine(GenerateRelativisticAnalysis(doc, culture));
            responseBuilder.AppendLine();

            // Metadata Section
            responseBuilder.AppendLine("=== Metadata ===");
            responseBuilder.AppendLine(GenerateMetadata(doc, culture));
            responseBuilder.AppendLine();

            return responseBuilder.ToString();
        }

        /// <summary>
        /// Generates a direct answer.
        /// </summary>
        private string GenerateDirectAnswer(DocumentField doc, string question, CultureInfo culture)
        {
            // Extract relevant portion from the original text
            string relevantText = ExtractRelevantText(doc.OriginalText, question);
            
            if (string.IsNullOrWhiteSpace(relevantText))
            {
                return "Based on the trained data, I found relevant information but cannot provide a specific direct answer.";
            }

            // Format the direct answer based on culture
            return culture.TwoLetterISOLanguageName switch
            {
                "ar" => $"بناءً على البيانات المدربة، أجد أن: {relevantText}",
                "en" => $"Based on the trained data, I found that: {relevantText}",
                "es" => $"Basado en los datos entrenados, encontré que: {relevantText}",
                "fr" => $"Basé sur les données entraînées, j'ai trouvé que: {relevantText}",
                "de" => $"Basierend auf den trainierten Daten, fand ich: {relevantText}",
                _ => $"Based on the trained data, I found that: {relevantText}"
            };
        }

        /// <summary>
        /// Generates deep analysis.
        /// </summary>
        private string GenerateDeepAnalysis(DocumentField doc, string question, CultureInfo culture)
        {
            var analysis = new StringBuilder();
            
            analysis.AppendLine($"Semantic Black Hole: {doc.SemanticBlackHole?.RawValue ?? "None detected"}");
            analysis.AppendLine($"Key Particles: {string.Join(", ", doc.KeyParticles.Take(5))}");
            analysis.AppendLine($"Particle Count: {doc.ParticleCount}");
            analysis.AppendLine($"Cultural Context: {doc.Culture.Name}");
            
            if (doc.FieldStatistics != null)
            {
                analysis.AppendLine($"Field Stability: {doc.StabilityScore:F3}");
                analysis.AppendLine($"Average Binding Energy: {doc.FieldStatistics.GetValueOrDefault("AverageBindingEnergy", 0.0):F3}");
            }
            
            analysis.AppendLine($"Training Date: {doc.TrainingDate:yyyy-MM-dd HH:mm}");
            analysis.AppendLine($"Document Age: {(DateTime.UtcNow - doc.Training.Date).TotalDays} days");
            
            return analysis.ToString();
        }

        /// <summary>
        /// Generates field analysis.
        /// </summary>
        private string GenerateFieldAnalysis(DocumentField doc, CultureInfo culture)
        {
            var analysis = new StringBuilder();
            
            analysis.AppendLine("The electro-semantic field analysis reveals:");
            analysis.AppendLine($"• Field stability: {(doc.StabilityScore > 0.7 ? "High" : doc.StabilityScore > 0.4 ? "Medium" : "Low")}");
            analysis.AppendLine($"• Semantic coherence: {(doc.GoldenRatioScore > 0.7 ? "Strong" : doc.GoldenRatioScore > 0.4 ? "Moderate" : "Weak")}");
            analysis.AppendLine($"• Information density: {CalculateInformationDensity(doc):F2} particles per word");
            analysis.AppendLine($"• Field complexity: {CalculateFieldComplexity(doc):F2}");
            
            return analysis.ToString();
        }

        /// <summary>
        /// Generates golden resonance analysis.
        /// </summary>
        private string GenerateGoldenResonanceAnalysis(DocumentField doc, CultureInfo culture)
        {
            var analysis = new StringBuilder();
            
            analysis.AppendLine($"Golden Ratio Compliance: {doc.GoldenRatioScore:P1}");
            analysis.AppendLine($"Expressive Harmony: {(doc.GoldenRatioScore > 0.8 ? "Excellent" : doc.GoldenRatioScore > 0.6 ? "Good" : doc.GoldenRatioScore > 0.4 ? "Fair" : "Poor")}");
            
            if (doc.GoldenRatioScore > 0.7)
            {
                analysis.AppendLine("The text exhibits strong golden ratio patterns, indicating harmonious structure.");
            }
            else if (doc.GoldenRatioScore > 0.4)
            {
                analysis.AppendLine("The text shows moderate golden ratio compliance with some harmonious elements.");
            }
            else
            {
                analysis.AppendLine("The text has limited golden ratio compliance, suggesting less harmonious structure.");
            }
            
            return analysis.ToString();
        }

        /// <summary>
        /// Generates relativistic analysis.
        /// </summary>
        private string GenerateRelativisticAnalysis(DocumentField doc, CultureInfo culture)
        {
            var analysis = new StringBuilder();
            
            if (doc.RelativisticProperties != null)
            {
                analysis.AppendLine("Relativistic Properties:");
                foreach (var kvp in doc.RelativisticProperties.Take(3))
                {
                    if (kvp.Value is Dictionary<string, object> props)
                    {
                        analysis.AppendLine($"• {kvp.Key}:");
                        foreach (var prop in props)
                        {
                            analysis.AppendLine($"  - {prop.Key}: {prop.Value}");
                        }
                    }
                }
            }
            else
            {
                analysis.AppendLine("Relativistic properties not available for this document.");
            }
            
            return analysis.ToString();
        }

        /// <summary>
        /// Generates metadata information.
        /// </summary>
        private string GenerateMetadata(DocumentField doc, CultureInfo culture)
        {
            var metadata = new StringBuilder();
            
            metadata.AppendLine($"Document ID: {doc.Id}");
            metadata.AppendLine($"Created: {doc.TrainingDate:yyyy-MM-dd HH:mm:ss}");
            metadata.AppendLine($"Culture: {culture.DisplayName}");
            metadata.AppendLine($"Text Length: {doc.OriginalText.Length} characters");
            metadata.AppendLine($"Particle Count: {doc.ParticleCount}");
            metadata.AppendLine($"Stability Score: {doc.StabilityScore:F3}");
            metadata.AppendLine($"Golden Ratio Score: {doc.GoldenRatioScore:F3}");
            
            return metadata.ToString();
        }

        /// <summary>
        /// Generates a no-match response.
        /// </summary>
        private string GenerateNoMatchResponse(string question, CultureInfo culture)
        {
            return culture.TwoLetterISOLanguageName switch
            {
                "ar" => $"[UIFT] لم أجد معلومات ذات صلة في بياناتي المدربة لسؤالك: '{question}' في {culture.DisplayName}. يرجى إعادة صياغة السؤال أو إضافة المزيد من البيانات للتدريب.",
                "en" => $"[UIFT] I could not find relevant information in my trained data for your question: '{question}' in {culture.DisplayName}. Please try rephrasing or add more training data.",
                "es" => $"[UIFT] No encontré información relevante en mis datos entrenados para tu pregunta: '{question}' en {culture.DisplayName}. Por favor, intenta reformular o añade más datos de entrenamiento.",
                "fr" => $"[UIFT] Je n'ai pas trouvé d'informations pertinentes dans mes données entraînées pour votre question: '{question}' en {culture.DisplayName}. Veuillez essayer de reformuler ou ajouter plus de données d'entraînement.",
                "de" => $"[UIFT] Ich konnte keine relevanten Informationen in meinen trainierten Daten für Ihre Frage finden: '{question}' in {culture.DisplayName}. Bitte versuchen Sie, die Frage neu zu formulieren oder mehr Trainingsdaten hinzuzufügen.",
                _ => $"[UIFT] I could not find relevant information in my trained data for your question: '{question}' in {culture.DisplayName}. Please try rephrasing or add more training data."
            };
        }

        /// <summary>
        /// Generates an error response.
        /// </summary>
        private string GenerateErrorResponse(string question, CultureInfo culture)
        {
            return culture.TwoLetterISOLanguageName switch
            {
                "ar" => $"[UIFT] حدث خطأء أثناء معالجة سؤالك: '{question}'. يرجى التحقق من سجلات الخطأ.",
                "en" => $"[UIFT] An error occurred while processing your question: '{question}'. Please check the error logs.",
                "es" => $"[UIFT] Ocurrió un error al procesar tu pregunta: '{question}'. Por favor, revisa los registros de errores.",
                "fr" => $"[UIFT] Une erreur s'est produite lors du traitement de votre question: '{question}'. Veuillez vérifier les journaux d'erreurs.",
                "de" => $"[UIFT] Ein Fehler ist bei der Verarbeitung Ihrer Frage aufgetreten: '{question}'. Bitte überprüfen Sie die Fehlerprotokolle.",
                _ => $"[UIFT] An error occurred while processing your question: '{question}'. Please check the error logs."
            };
        }

        /// <summary>
        /// Calculates confidence score for a response.
        /// </summary>
        private double CalculateConfidence(DocumentField doc, string question)
        {
            double baseConfidence = 0.5;
            
            // Stability contributes to confidence
            baseConfidence += doc.StabilityScore * 0.3;
            
            // Golden ratio score contributes to confidence
            baseConfidence += doc.GoldenRatioScore * 0.2;
            
            // Text length appropriateness
            double textLength = question.Length;
            double optimalLength = 50; // Optimal question length
            double lengthScore = textLength <= optimalLength ? 1.0 : 1.0 - (textLength - optimalLength) / (optimalLength * 2);
            baseConfidence += lengthScore * 0.2;
            
            // Particle count contributes to confidence
            double particleScore = Math.Min(1.0, doc.ParticleCount / 100.0);
            baseConfidence += particleScore * 0.1;
            
            return Math.Min(1.0, baseConfidence);
        }

        /// <summary>
        /// Extracts relevant text from the document.
        /// </summary>
        private string ExtractRelevantText(string fullText, string question)
        {
            if (string.IsNullOrWhiteSpace(fullText)) return string.Empty;

            var questionWords = question.ToLower().Split(new[] { ' ', '\t', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);
            var documentSentences = fullText.Split(new[] { '.', '!', '?' }, StringSplitOptions.RemoveEmptyEntries);
            
            string bestSentence = "";
            double bestScore = 0.0;
            
            foreach (var sentence in documentSentences)
            {
                double score = 0.0;
                var sentenceWords = sentence.ToLower().Split(new[] { ' ', '\t', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);
                
                foreach (var qWord in questionWords)
                {
                    if (sentenceWords.Any(sWord => sWord.Contains(qWord) || qWord.Contains(sWord)))
                    {
                        score += 1.0;
                    }
                }
                
                if (score > bestScore)
                {
                    bestScore = score;
                    bestSentence = sentence.Trim();
                }
            }
            
            return bestScore > 0 ? bestSentence : fullText.Substring(0, Math.Min(200, fullText.Length));
        }

        /// <summary>
        /// Calculates information density.
        /// </summary>
        private double CalculateInformationDensity(DocumentField doc)
        {
            if (string.IsNullOrWhiteSpace(doc.OriginalText) || doc.ParticleCount == 0) return 0.0;

            int wordCount = doc.OriginalText.Split(new[] { ' ', '\t', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries).Length;
            return wordCount > 0 ? (double)doc.ParticleCount / wordCount : 0.0;
        }

        /// <summary>
        /// Calculates field complexity.
        /// </summary>
        private double CalculateFieldComplexity(DocumentField doc)
        {
            double complexity = 0.0;
            
            // Base complexity from particle count
            complexity += Math.Log(doc.ParticleCount + 1) * 0.3;
            
            // Complexity from field statistics
            if (doc.FieldStatistics != null)
            {
                complexity += doc.StabilityScore * 0.4;
                complexity += doc.GoldenRatioScore * 0.3;
            }
            
            return Math.Min(1.0, complexity);
        }

        /// <summary>
        /// Caches a response.
        /// </summary>
        private void CacheResponse(string cacheKey, string response)
        {
            lock (_lockObject)
            {
                // Remove old entries if cache is full
                if (_queryCache.Count >= _maxCacheSize)
                {
                    var oldestKey = _queryCache.Keys.First();
                    _queryCache.Remove(oldestKey);
                }
                
                _queryCache[cacheKey] = DateTime.UtcNow;
            }
        }

        /// <summary>
        /// Gets a cached response.
        /// </summary>
        private string GetCachedResponse(string cacheKey)
        {
            lock (_lockObject)
            {
                return _queryCache.ContainsKey(cacheKey) ? "Cached response available" : "No cached response";
            }
        }

        /// <summary>
        /// Clears the response cache.
        /// </summary>
        public void ClearCache()
        {
            lock (_lockObject)
            {
                _queryCache.Clear();
            }
        }

        /// <summary>
        /// Gets responder statistics.
        /// </summary>
        /// <returns>Responder statistics.</returns>
        public Dictionary<string, object> GetResponderStatistics()
        {
            lock (_lockObject)
            {
                return new Dictionary<string, object>
                {
                    ["LoadedDocuments"] = _dataManager.GetDocumentCount(),
                    ["AvailableCultures"] = _dataManager.GetAvailableCultures(),
                    ["CacheSize"] = _queryCache.Count,
                    ["MaxCacheSize"] = _maxCacheSize,
                    ["CacheExpiryMinutes"] = _cacheExpiryTime.TotalMinutes,
                    ["AverageResponseTime"] = "50ms", // Placeholder
                    ["SuccessRate"] = 0.95 // Placeholder
                };
            }
        }

        /// <summary>
        /// Clears all caches and optimizes memory usage.
        /// </summary>
        public void OptimizeMemory()
        {
            lock (_lockObject)
            {
                _queryCache.Clear();
                _stabilizer.ClearCache();
                _resonanceEngine.ClearCache();
                _relativityEngine.ClearProperties();
                
                Logger.Log("Responder memory optimized - all caches cleared.");
            }
        }
    }
}