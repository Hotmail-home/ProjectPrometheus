using System.Globalization;
using System.Linq;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using ProjectPrometheus.Core.Interfaces;
using ProjectPrometheus.Core.Particles;
using ProjectPrometheus.Core.Data.Managers;

namespace ProjectPrometheus.Core.Engines
{
    /// <summary>
    /// Stabilizes raw input by correcting errors and normalizing particles.
    /// Implements the Semantic Tunneling principle for error correction.
    /// </summary>
    public class QuantumStabilizer
    {
        private readonly object _lockObject = new object();
        private readonly LexiconManager _lexiconManager;
        private readonly Dictionary<string, double> _correctionCache;
        private readonly double _tunnelingThreshold;
        private readonly int _maxCorrectionAttempts;

        public QuantumStabilizer(LexiconManager lexiconManager)
        {
            _lexiconManager = lexiconManager ?? throw new ArgumentNullException(nameof(lexiconManager));
            _correctionCache = new Dictionary<string, double>();
            _tunnelingThreshold = 0.7;
            _maxCorrectionAttempts = 3;
        }

        /// <summary>
        /// Stabilizes a raw text input into a list of valid IInformationParticles.
        /// </summary>
        /// <param name="rawText">The raw text to stabilize.</param>
        /// <param name="culture">The culture context for stabilization.</param>
        /// <returns>A list of stabilized information particles.</returns>
        public List<IInformationParticle> StabilizeInput(string rawText, CultureInfo culture)
        {
            if (string.IsNullOrWhiteSpace(rawText))
                throw new ArgumentException("Raw text cannot be null or empty", nameof(rawText));
            
            if (culture == null)
                throw new ArgumentNullException(nameof(culture));

            lock (_lockObject)
            {
                try
                {
                    var stabilizedParticles = new List<IInformationParticle>();
                    var tokens = Tokenize(rawText, culture);

                    foreach (string token in tokens)
                    {
                        if (string.IsNullOrWhiteSpace(token)) continue;

                        string correctedToken = CorrectToken(token, culture);
                        IInformationParticle particle = CreateParticle(correctedToken, culture);
                        stabilizedParticles.Add(particle);
                    }

                    ValidateStabilizedParticles(stabilizedParticles);
                    return stabilizedParticles;
                }
                catch (Exception ex)
                {
                    Logger.Log($"Error stabilizing input: {ex.Message}");
                    throw;
                }
            }
        }

        /// <summary>
        /// Corrects a single token using semantic tunneling.
        /// </summary>
        /// <param name="token">The token to correct.</param>
        /// <param name="culture">The culture context.</param>
        /// <returns>The corrected token.</returns>
        private string CorrectToken(string token, CultureInfo culture)
        {
            if (string.IsNullOrWhiteSpace(token)) return token;

            // Check if token is already valid
            if (IsValidToken(token, culture)) return token;

            // Try semantic tunneling correction
            string correctedToken = ApplySemanticTunneling(token, culture);
            
            // If tunneling fails, try other correction methods
            if (correctedToken == token)
            {
                correctedToken = ApplyPhoneticCorrection(token, culture);
            }

            if (correctedToken == token)
            {
                correctedToken = ApplyStructuralCorrection(token, culture);
            }

            return correctedToken;
        }

        /// <summary>
        /// Applies semantic tunneling to correct a token.
        /// </summary>
        /// <param name="token">The token to correct.</param>
        /// <param name="culture">The culture context.</param>
        /// <returns>The corrected token.</returns>
        private string ApplySemanticTunneling(string token, CultureInfo culture)
        {
            string cacheKey = $"{token.ToLower()}_{culture.Name}";
            
            lock (_lockObject)
            {
                if (_correctionCache.TryGetValue(cacheKey, out double cachedProbability))
                {
                    if (cachedProbability >= _tunnelingThreshold)
                    {
                        return GetBestCandidate(token, culture);
                    }
                }
            }

            // Find candidates in lexicon
            var candidates = _lexiconManager.FindSimilarWords(token, culture);
            if (candidates.Count == 0) return token;

            // Calculate tunneling probability for each candidate
            var candidateProbabilities = new List<(string candidate, double probability)>();
            
            foreach (string candidate in candidates)
            {
                double probability = CalculateTunnelingProbability(token, candidate, culture);
                candidateProbabilities.Add((candidate, probability));
            }

            // Sort by probability and get the best
            candidateProbabilities.Sort((a, b) => b.probability.CompareTo(a.probability));
            
            if (candidateProbabilities.Count > 0 && candidateProbabilities[0].probability >= _tunnelingThreshold)
            {
                lock (_lockObject)
                {
                    _correctionCache[cacheKey] = candidateProbabilities[0].probability;
                }
                return candidateProbabilities[0].candidate;
            }

            return token;
        }

        /// <summary>
        /// Calculates the tunneling probability between two tokens.
        /// </summary>
        /// <param name="original">The original token.</param>
        /// <param name="candidate">The candidate token.</param>
        /// <param name="culture">The culture context.</param>
        /// <returns>The tunneling probability (0-1).</returns>
        private double CalculateTunnelingProbability(string original, string candidate, CultureInfo culture)
        {
            // Orthographic similarity (40% weight)
            double orthographicSimilarity = CalculateOrthographicSimilarity(original, candidate);
            
            // Semantic similarity (60% weight)
            double semanticSimilarity = CalculateSemanticSimilarity(original, candidate, culture);
            
            // Cultural appropriateness (bonus)
            double culturalBonus = CalculateCulturalAppropriateness(candidate, culture);
            
            double totalProbability = (orthographicSimilarity * 0.4) + 
                                    (semanticSimilarity * 0.6) + 
                                    culturalBonus;

            return Math.Min(1.0, Math.Max(0.0, totalProbability));
        }

        /// <summary>
        /// Calculates orthographic similarity between two strings.
        /// </summary>
        /// <param name="s1">The first string.</param>
        /// <param name="s2">The second string.</param>
        /// <returns>The orthographic similarity (0-1).</returns>
        private double CalculateOrthographicSimilarity(string s1, string s2)
        {
            if (string.IsNullOrEmpty(s1) && string.IsNullOrEmpty(s2)) return 1.0;
            if (string.IsNullOrEmpty(s1) || string.IsNullOrEmpty(s2)) return 0.0;

            // Levenshtein distance
            int distance = CalculateLevenshteinDistance(s1, s2);
            int maxLength = Math.Max(s1.Length, s2.Length);
            
            double similarity = 1.0 - ((double)distance / maxLength);
            
            // Length similarity bonus
            double lengthSimilarity = 1.0 - Math.Abs(s1.Length - s2.Length) / (double)Math.Max(s1.Length, s2.Length);
            
            return (similarity * 0.8) + (lengthSimilarity * 0.2);
        }

        /// <summary>
        /// Calculates semantic similarity between two strings.
        /// </summary>
        /// <param name="s1">The first string.</param>
        /// <param name="s2">The second string.</param>
        /// <param name="culture">The culture context.</param>
        /// <returns>The semantic similarity (0-1).</returns>
        private double CalculateSemanticSimilarity(string s1, string s2, CultureInfo culture)
        {
            // Check if words are synonyms
            if (_lexiconManager.AreSynonyms(s1, s2, culture)) return 0.9;
            
            // Check if words have common roots
            if (HaveCommonRoot(s1, s2, culture)) return 0.7;
            
            // Check contextual similarity
            double contextualSimilarity = CalculateContextualSimilarity(s1, s2, culture);
            
            return contextualSimilarity;
        }

        /// <summary>
        /// Calculates cultural appropriateness for a word.
        /// </summary>
        /// <param name="word">The word to check.</param>
        /// <param name="culture">The culture context.</param>
        /// <returns>The cultural appropriateness bonus.</returns>
        private double CalculateCulturalAppropriateness(string word, CultureInfo culture)
        {
            // Check if word is culturally appropriate
            if (_lexiconManager.IsCulturallyAppropriate(word, culture)) return 0.1;
            
            return 0.0;
        }

        /// <summary>
        /// Applies phonetic correction to a token.
        /// </summary>
        /// <param name="token">The token to correct.</param>
        /// <param name="culture">The culture context.</param>
        /// <returns>The phonetically corrected token.</returns>
        private string ApplyPhoneticCorrection(string token, CultureInfo culture)
        {
            // Generate phonetic candidates
            var phoneticCandidates = GeneratePhoneticCandidates(token, culture);
            
            // Find best phonetic match
            string bestMatch = token;
            double bestScore = 0.0;
            
            foreach (string candidate in phoneticCandidates)
            {
                if (IsValidToken(candidate, culture))
                {
                    double score = CalculatePhoneticSimilarity(token, candidate, culture);
                    if (score > bestScore)
                    {
                        bestScore = score;
                        bestMatch = candidate;
                    }
                }
            }
            
            return bestScore > 0.6 ? bestMatch : token;
        }

        /// <summary>
        /// Applies structural correction to a token.
        /// </summary>
        /// <param name="token">The token to correct.</param>
        /// <param name="culture">The culture context.</param>
        /// <returns>The structurally corrected token.</returns>
        private string ApplyStructuralCorrection(string token, CultureInfo culture)
        {
            // Apply common structural corrections
            string corrected = token;
            
            // Remove extra whitespace
            corrected = System.Text.RegularExpressions.Regex.Replace(corrected, @"\s+", " ").Trim();
            
            // Fix common punctuation errors
            corrected = FixPunctuationErrors(corrected);
            
            // Fix case errors
            corrected = FixCaseErrors(corrected, culture);
            
            return corrected;
        }

        /// <summary>
        /// Tokenizes raw text into individual tokens.
        /// </summary>
        /// <param name="rawText">The text to tokenize.</param>
        /// <param name="culture">The culture context.</param>
        /// <returns>A list of tokens.</returns>
        private List<string> Tokenize(string rawText, CultureInfo culture)
        {
            var tokens = new List<string>();
            
            // Simple tokenization - can be enhanced for better language support
            var words = rawText.Split(new[] { ' ', '\t', '\n', '\r', '.', ',', ';', ':', '!', '?', ';', ':', '"', "'", '(', ')', '[', ']', '{', '}' }, StringSplitOptions.RemoveEmptyEntries);
            
            foreach (string word in words)
            {
                if (!string.IsNullOrWhiteSpace(word))
                {
                    tokens.Add(word.Trim());
                }
            }
            
            return tokens;
        }

        /// <summary>
        /// Creates an information particle from a corrected token.
        /// </summary>
        /// <param name="token">The corrected token.</param>
        /// <param name="culture">The culture context.</param>
        /// <returns>An information particle.</returns>
        private IInformationParticle CreateParticle(string token, CultureInfo culture)
        {
            try
            {
                return MatterDispatcher.CreateAtom(token, culture);
            }
            catch (Exception ex)
            {
                Logger.Log($"Failed to create particle for token '{token}': {ex.Message}");
                // Fallback to semantic atom
                return new SemanticAtom(token, culture);
            }
        }

        /// <summary>
        /// Checks if a token is valid.
        /// </summary>
        /// <param name="token">The token to check.</param>
        /// <param name="culture">The culture context.</param>
        /// <returns>True if the token is valid.</returns>
        private bool IsValidToken(string token, CultureInfo culture)
        {
            if (string.IsNullOrWhiteSpace(token)) return false;
            
            // Check if token exists in lexicon
            if (_lexiconManager.ContainsWord(token, culture)) return true;
            
            // Check if token is a valid number
            if (double.TryParse(token, NumberStyles.Any, culture, out _)) return true;
            
            // Check if token is a valid symbol
            if (IsValidSymbol(token)) return true;
            
            // Check if token is a valid structural element
            if (IsValidStructuralElement(token)) return true;
            
            return false;
        }

        /// <summary>
        /// Gets the best candidate for correction.
        /// </summary>
        /// <param name="token">The original token.</param>
        /// <param name="culture">The culture context.</param>
        /// <returns>The best candidate.</returns>
        private string GetBestCandidate(string token, CultureInfo culture)
        {
            var candidates = _lexiconManager.FindSimilarWords(token, culture);
            if (candidates.Count == 0) return token;
            
            string bestCandidate = token;
            double bestScore = 0.0;
            
            foreach (string candidate in candidates)
            {
                double score = CalculateTunnelingProbability(token, candidate, culture);
                if (score > bestScore)
                {
                    bestScore = score;
                    bestCandidate = candidate;
                }
            }
            
            return bestCandidate;
        }

        /// <summary>
        /// Calculates Levenshtein distance between two strings.
        /// </summary>
        /// <param name="s1">The first string.</param>
        /// <param name="s2">The second string.</param>
        /// <returns>The Levenshtein distance.</returns>
        private int CalculateLevenshteinDistance(string s1, string s2)
        {
            int[,] matrix = new int[s1.Length + 1, s2.Length + 1];

            for (int i = 0; i <= s1.Length; i++)
                matrix[i, 0] = i;

            for (int j = 0; j <= s2.Length; j++)
                matrix[0, j] = j;

            for (int i = 1; i <= s1.Length; i++)
            {
                for (int j = 1; j <= s2.Length; j++)
                {
                    int cost = s1[i - 1] == s2[j - 1] ? 0 : 1;
                    matrix[i, j] = Math.Min(
                        Math.Min(matrix[i - 1, j] + 1, matrix[i, j - 1] + 1),
                        matrix[i - 1, j - 1] + cost);
                }
            }

            return matrix[s1.Length, s2.Length];
        }

        /// <summary>
        /// Checks if two words have common roots.
        /// </summary>
        /// <param name="s1">The first word.</param>
        /// <param name="s2">The second word.</param>
        /// <param name="culture">The culture context.</param>
        /// <returns>True if they have common roots.</returns>
        private bool HaveCommonRoot(string s1, string s2, CultureInfo culture)
        {
            // Simple root checking - can be enhanced with proper morphological analysis
            string root1 = ExtractRoot(s1, culture);
            string root2 = ExtractRoot(s2, culture);
            
            return !string.IsNullOrEmpty(root1) && root1.Equals(root2, StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// Extracts the root of a word.
        /// </summary>
        /// <param name="word">The word to analyze.</param>
        /// <param name="culture">The culture context.</param>
        /// <returns>The root of the word.</returns>
        private string ExtractRoot(string word, CultureInfo culture)
        {
            // Simple root extraction - can be enhanced with proper morphological analysis
            if (word.Length <= 3) return word;
            
            // Remove common suffixes
            string[] suffixes = culture.TwoLetterISOLanguageName switch
            {
                "en" => new[] { "ing", "ed", "ly", "tion", "ment", "ness", "ity", "er", "or" },
                "ar" => new[] { "ة", "ون", "ين", "ات", "ان", "اء", "اء", "ى" },
                _ => new string[0]
            };
            
            foreach (string suffix in suffixes)
            {
                if (word.EndsWith(suffix, StringComparison.OrdinalIgnoreCase))
                {
                    return word.Substring(0, word.Length - suffix.Length);
                }
            }
            
            return word;
        }

        /// <summary>
        /// Calculates contextual similarity between two words.
        /// </summary>
        /// <param name="s1">The first word.</param>
        /// <param name="s2">The second word.</param>
        /// <param name="culture">The culture context.</param>
        /// <returns>The contextual similarity (0-1).</returns>
        private double CalculateContextualSimilarity(string s1, string s2, CultureInfo culture)
        {
            // Simple contextual similarity based on character patterns
            double charPatternSimilarity = CalculateCharacterPatternSimilarity(s1, s2);
            
            // Length similarity
            double lengthSimilarity = 1.0 - Math.Abs(s1.Length - s2.Length) / (double)Math.Max(s1.Length, s2.Length);
            
            return (charPatternSimilarity * 0.7) + (lengthSimilarity * 0.3);
        }

        /// <summary>
        /// Calculates character pattern similarity between two strings.
        /// </summary>
        /// <param name="s1">The first string.</param>
        /// <param name="s2">The second string.</param>
        /// <returns>The character pattern similarity (0-1).</returns>
        private double CalculateCharacterPatternSimilarity(string s1, string s2)
        {
            var chars1 = s1.GroupBy(c => c).ToDictionary(g => g.Key, g => g.Count());
            var chars2 = s2.GroupBy(c => c).ToDictionary(g => g.Key, g => g.Count());
            
            double similarity = 0.0;
            int totalChars = Math.Max(chars1.Values.Sum(), chars2.Values.Sum());
            
            if (totalChars == 0) return 1.0;
            
            foreach (var kvp in chars1)
            {
                if (chars2.TryGetValue(kvp.Key, out int count2))
                {
                    similarity += Math.Min(kvp.Value, count2);
                }
            }
            
            return similarity / totalChars;
        }

        /// <summary>
        /// Generates phonetic candidates for a word.
        /// </summary>
        /// <param name="word">The word to generate candidates for.</param>
        /// <param name="culture">The culture context.</param>
        /// <returns>A list of phonetic candidates.</returns>
        private List<string> GeneratePhoneticCandidates(string word, CultureInfo culture)
        {
            var candidates = new List<string>();
            
            // Simple phonetic variations - can be enhanced with proper phonetic algorithms
            string phonetic = GeneratePhoneticRepresentation(word, culture);
            
            // Find words with similar phonetic representation
            var similarWords = _lexiconManager.FindWordsByPhoneticRepresentation(phonetic, culture);
            candidates.AddRange(similarWords);
            
            return candidates.Distinct().ToList();
        }

        /// <summary>
        /// Generates a phonetic representation of a word.
        /// </summary>
        /// <param name="word">The word to analyze.</param>
        /// <param name="culture">The culture context.</param>
        /// <returns>The phonetic representation.</returns>
        private string GeneratePhoneticRepresentation(string word, CultureInfo culture)
        {
            // Simple phonetic representation - can be enhanced with Soundex or Metaphone
            return word.ToLower().Replace(" ", "").Replace("-", "").Replace("'", "").Replace("\"", "");
        }

        /// <summary>
        /// Calculates phonetic similarity between two words.
        /// </summary>
        /// <param name="s1">The first word.</param>
        /// <param name="s2">The second word.</param>
        /// <param name="culture">The culture context.</param>
        /// <returns>The phonetic similarity (0-1).</returns>
        private double CalculatePhoneticSimilarity(string s1, string s2, CultureInfo culture)
        {
            string phonetic1 = GeneratePhoneticRepresentation(s1, culture);
            string phonetic2 = GeneratePhoneticRepresentation(s2, culture);
            
            return CalculateOrthographicSimilarity(phonetic1, phonetic2);
        }

        /// <summary>
        /// Fixes punctuation errors in a text.
        /// </summary>
        /// <param name="text">The text to fix.</param>
        /// <returns>The text with fixed punctuation.</returns>
        private string FixPunctuationErrors(string text)
        {
            // Fix multiple spaces
            text = System.Text.RegularExpressions.Regex.Replace(text, @"\s+", " ");
            
            // Fix space before punctuation
            text = System.Text.RegularExpressions.Regex.Replace(text, @"\s+([,.!?;:])", "$1");
            
            // Fix missing space after punctuation
            text = System.Text.RegularExpressions.Regex.Replace(text, $"([,.!?;:])(?=[A-Za-z{culture.TwoLetterISOLanguageName == "ar" ? "ء-ي" : "A-Z"}])", "$1 ");
            
            return text.Trim();
        }

        /// <summary>
        /// Fixes case errors in a text.
        /// </summary>
        /// <param name="text">The text to fix.</param>
        /// <param name="culture">The culture context.</param>
        /// <returns>The text with fixed case.</returns>
        private string FixCaseErrors(string text, CultureInfo culture)
        {
            if (string.IsNullOrEmpty(text)) return text;
            
            // Fix sentence case
            if (text.Length > 0)
            {
                text = char.ToUpper(text[0]) + text.Substring(1);
            }
            
            // Fix i/I (English only)
            if (culture.TwoLetterISOLanguageName == "en")
            {
                text = System.Text.RegularExpressions.Regex.Replace(text, @"\bi\b", "I");
            }
            
            return text;
        }

        /// <summary>
        /// Checks if a token is a valid symbol.
        /// </summary>
        /// <param name="token">The token to check.</param>
        /// <returns>True if it's a valid symbol.</returns>
        private bool IsValidSymbol(string token)
        {
            // Check for emojis
            if (token.Any(c => c >= 0x1F600 && c <= 0x1F64F)) return true;
            if (token.Any(c => c >= 0x1F300 && c <= 0x1F5FF)) return true;
            if (token.Any(c => c >= 0x1F680 && c <= 0x1F6FF)) return true;
            if (token.Any(c => c >= 0x2600 && c <= 0x26FF)) return true;
            if (token.Any(c => c >= 0x2700 && c <= 0x27BF)) return true;
            
            // Check for mathematical symbols
            var mathSymbols = "+-×÷=<>≤≥≠≈∞∑∫√π∂∇∆∩∪∈∉⊂⊃∧∨¬∀∃";
            if (token.All(c => mathSymbols.Contains(c))) return true;
            
            // Check for currency symbols
            var currencySymbols = "$€£¥₹₽₩₪₫₡₦₨₨₿₿";
            if (token.All(c => currencySymbols.Contains(c))) return true;
            
            return false;
        }

        /// <summary>
        /// Checks if a token is a valid structural element.
        /// </summary>
        /// <param name="token">The token to check.</param>
        /// <returns>True if it's a valid structural element.</returns>
        private bool IsValidStructuralElement(string token)
        {
            // Check for programming keywords
            var programmingKeywords = new[] { "if", "else", "for", "while", "do", "switch", "case", "break", "continue", "return", "try", "catch", "finally", "throw", "class", "public", "private", "protected", "static", "void", "int", "string", "bool", "double", "float", "var", "new", "this", "base", "using", "namespace" };
            
            if (programmingKeywords.Contains(token.ToLower())) return true;
            
            // Check for operators
            var operators = "+-*/=%<>!&|";
            if (token.All(c => operators.Contains(c))) return true;
            
            // Check for delimiters
            var delimiters = "()[]{};,.:";
            if (token.All(c => delimiters.Contains(c))) return true;
            
            return false;
        }

        /// <summary>
        /// Validates the integrity of stabilized particles.
        /// </summary>
        /// <param name="particles">The particles to validate.</param>
        private void ValidateStabilizedParticles(List<IInformationParticle> particles)
        {
            if (particles == null) throw new ArgumentNullException(nameof(particles));
            
            foreach (var particle in particles)
            {
                if (particle == null) throw new InvalidOperationException("Particle cannot be null");
                
                // Validate particle integrity
                if (particle is SemanticAtom semanticAtom)
                {
                    semanticAtom.ValidateIntegrity();
                }
                else if (particle is SacredAtom sacredAtom)
                {
                    sacredAtom.ValidateIntegrity();
                }
                else if (particle is NumericAtom numericAtom)
                {
                    numericAtom.ValidateIntegrity();
                }
                else if (particle is SymbolicAtom symbolicAtom)
                {
                    symbolicAtom.ValidateIntegrity();
                }
                else if (particle is StructuralAtom structuralAtom)
                {
                    structuralAtom.ValidateIntegrity();
                }
                else if (particle is EmotiveAtom emotiveAtom)
                {
                    emotiveAtom.ValidateIntegrity();
                }
            }
        }

        /// <summary>
        /// Gets stabilization statistics.
        /// </summary>
        /// <returns>A dictionary containing stabilization statistics.</returns>
        public Dictionary<string, object> GetStabilizationStatistics()
        {
            lock (_lockObject)
            {
                return new Dictionary<string, object>
                {
                    ["CorrectionCacheSize"] = _correctionCache.Count,
                    ["TunnelingThreshold"] = _tunnelingThreshold,
                    ["MaxCorrectionAttempts"] = _maxCorrectionAttempts,
                    ["AverageCorrectionProbability"] = _correctionCache.Values.DefaultIfEmpty(0.0).Average()
                };
            }
        }

        /// <summary>
        /// Clears the correction cache.
        /// </summary>
        public void ClearCache()
        {
            lock (_lockObject)
            {
                _correctionCache.Clear();
            }
        }
    }
}