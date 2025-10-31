using System.Globalization;
using System.Linq;

namespace ProjectPrometheus.Core.Utils
{
    /// <summary>
    /// Detects the language of text content.
    /// </summary>
    public class LanguageDetector
    {
        private readonly object _lockObject = new object();
        private readonly Dictionary<string, Dictionary<char, double>> _languageProfiles;
        private readonly Dictionary<string, List<string>> _commonWords;

        public LanguageDetector()
        {
            _languageProfiles = new Dictionary<string, Dictionary<char, double>>();
            _commonWords = new Dictionary<string, List<string>>();
            
            InitializeLanguageProfiles();
        }

        /// <summary>
        /// Detects the language of the given text.
        /// </summary>
        /// <param name="text">The text to analyze.</param>
        /// <returns>The detected CultureInfo.</returns>
        public CultureInfo DetectLanguage(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return CultureInfo.CurrentCulture;

            lock (_lockObject)
            {
                try
                {
                    // Method 1: Character frequency analysis
                    string languageByFrequency = DetectByCharacterFrequency(text);
                    
                    // Method 2: Common words analysis
                    string languageByWords = DetectByCommonWords(text);
                    
                    // Method 3: Unicode range analysis
                    string languageByUnicode = DetectByUnicodeRange(text);
                    
                    // Combine results with weighted voting
                    string detectedLanguage = CombineDetectionResults(
                        languageByFrequency, 
                        languageByWords, 
                        languageByUnicode);
                    
                    // Map to CultureInfo
                    return MapLanguageToCulture(detectedLanguage);
                }
                catch (Exception ex)
                {
                    Logger.LogException(ex, "Error detecting language");
                    return CultureInfo.CurrentCulture;
                }
            }

            CultureInfo MapLanguageToCulture(string language)
            {
                return language.ToLower() switch
                {
                    "ar" => new CultureInfo("ar-SA"),
                    "en" => new CultureInfo("en-US"),
                    "es" => new CultureInfo("es-ES"),
                    "fr" => new CultureInfo("fr-FR"),
                    "de" => new CultureInfo("de-DE"),
                    "zh" => new CultureInfo("zh-CN"),
                    "ja" => new CultureInfo("ja-JP"),
                    "ru" => new CultureInfo("ru-RU"),
                    "it" => new CultureInfo("it-IT"),
                    "pt" => new CultureInfo("pt-BR"),
                    _ => CultureInfo.CurrentCulture
                };
            }
        }

        /// <summary>
        /// Detects language by character frequency analysis.
        /// </summary>
        /// <param name="text">The text to analyze.</param>
        /// <returns>The detected language code.</returns>
        private string DetectByCharacterFrequency(string text)
        {
            var charFrequency = CalculateCharacterFrequency(text);
            double bestScore = 0.0;
            string bestLanguage = "unknown";

            foreach (var languageProfile in _languageProfiles)
            {
                double score = CalculateFrequencySimilarity(charFrequency, languageProfile.Value);
                if (score > bestScore)
                {
                    bestScore = score;
                    bestLanguage = languageProfile.Key;
                }
            }

            return bestScore > 0.3 ? bestLanguage : "unknown";
        }

        /// <summary>
        /// Detects language by common words analysis.
        /// </summary>
        /// <param name="text">The text to analyze.</param>
        /// <returns>The detected language code.</returns>
        private string DetectByCommonWords(string text)
        {
            var words = ExtractWords(text);
            var languageScores = new Dictionary<string, int>();

            foreach (var language in _commonWords)
            {
                int score = 0;
                foreach (var word in words)
                {
                    if (language.Value.Contains(word.ToLower()))
                    {
                        score++;
                    }
                }
                languageScores[language.Key] = score;
            }

            var bestLanguage = languageScores.OrderByDescending(kvp => kvp.Value).FirstOrDefault();
            return bestLanguage.Value > 0 ? bestLanguage.Key : "unknown";
        }

        /// <summary>
        /// Detects language by Unicode range analysis.
        /// </summary>
        /// <param name="text">The text to analyze.</param>
        /// <returns>The detected language code.</returns>
        private string DetectByUnicodeRange(string text)
        {
            var unicodeRanges = new Dictionary<string, int>();
            
            foreach (char c in text)
            {
                string range = GetUnicodeRange(c);
                if (unicodeRanges.ContainsKey(range))
                {
                    unicodeRanges[range]++;
                }
                else
                {
                    unicodeRanges[range] = 1;
                }
            }

            var dominantRange = unicodeRanges.OrderByDescending(kvp => kvp.Value).FirstOrDefault().Key;
            
            return dominantRange switch
            {
                "Arabic" => "ar",
                "Latin" => "en", // Default to English for Latin
                "CJK" => "zh", // Default to Chinese for CJK
                "Cyrillic" => "ru",
                "Hiragana" => "ja",
                "Katakana" => "ja",
                "Hangul" => "ko", // Korean
                _ => "unknown"
            };
        }

        /// <summary>
        /// Combines detection results with weighted voting.
        /// </summary>
        /// <param name="frequencyResult">Result from frequency analysis.</param>
        /// <param name="wordsResult">Result from words analysis.</param>
        /// <param name="unicodeResult">Result from Unicode analysis.</param>
        /// <returns>The combined language detection result.</returns>
        private string CombineDetectionResults(string frequencyResult, string wordsResult, string unicodeResult)
        {
            var votes = new Dictionary<string, double>
            {
                [frequencyResult] = 0.4,
                [wordsResult] = 0.4,
                [unicodeResult] = 0.2
            };

            var combinedScores = new Dictionary<string, double>();
            
            foreach (var vote in votes)
            {
                if (vote.Key != "unknown")
                {
                    if (combinedScores.ContainsKey(vote.Key))
                    {
                        combinedScores[vote.Key] += vote.Value;
                    }
                    else
                    {
                        combinedScores[vote.Key] = vote.Value;
                    }
                }
            }

            var bestLanguage = combinedScores.OrderByDescending(kvp => kvp.Value).FirstOrDefault();
            return bestLanguage.Key != null ? bestLanguage.Key : "en";
        }

        /// <summary>
        /// Calculates character frequency for the given text.
        /// </summary>
        /// <param name="text">The text to analyze.</param>
        /// <returns>Character frequency dictionary.</returns>
        private Dictionary<char, double> CalculateCharacterFrequency(string text)
        {
            var frequency = new Dictionary<char, double>();
            int totalChars = 0;

            foreach (char c in text.ToLower())
            {
                if (char.IsLetter(c))
                {
                    if (frequency.ContainsKey(c))
                    {
                        frequency[c]++;
                    }
                    else
                    {
                        frequency[c] = 1;
                    }
                    totalChars++;
                }
            }

            // Normalize frequencies
            foreach (var key in frequency.Keys.ToList())
            {
                frequency[key] = frequency[key] / totalChars;
            }

            return frequency;
        }

        /// <summary>
        /// Calculates similarity between two character frequency distributions.
        /// </summary>
        /// <param name="freq1">First frequency distribution.</param>
        /// <param name="freq2">Second frequency distribution.</param>
        /// <returns>Similarity score (0-1).</returns>
        private double CalculateFrequencySimilarity(Dictionary<char, double> freq1, Dictionary<char, double> freq2)
        {
            double similarity = 0.0;
            var allChars = freq1.Keys.Union(freq2.Keys).ToList();

            foreach (char c in allChars)
            {
                double f1 = freq1.GetValueOrDefault(c, 0.0);
                double f2 = freq2.GetValueOrDefault(c, 0.0);
                similarity += Math.Min(f1, f2);
            }

            return similarity;
        }

        /// <summary>
        /// Extracts words from text.
        /// </summary>
        /// <param name="text">The text to process.</param>
        /// <returns>List of words.</returns>
        private List<string> ExtractWords(string text)
        {
            var words = new List<string>();
            var wordChars = new List<char>();

            foreach (char c in text.ToLower())
            {
                if (char.IsLetter(c))
                {
                    wordChars.Add(c);
                }
                else if (wordChars.Count > 0)
                {
                    words.Add(new string(wordChars.ToArray()));
                    wordChars.Clear();
                }
            }

            if (wordChars.Count > 0)
            {
                words.Add(new string(wordChars.ToArray()));
            }

            return words;
        }

        /// <summary>
        /// Gets the Unicode range for a character.
        /// </summary>
        /// <param name="c">The character to analyze.</param>
        /// <returns>The Unicode range name.</returns>
        private string GetUnicodeRange(char c)
        {
            uint codePoint = c;

            if (codePoint >= 0x0600 && codePoint <= 0x06FF)
                return "Arabic";
            else if (codePoint >= 0x4E00 && codePoint <= 0x9FFF)
                return "CJK";
            else if (codePoint >= 0x3040 && codePoint <= 0x309F)
                return "Hiragana";
            else if (codePoint >= 0x30A0 && codePoint <= 0x30FF)
                return "Katakana";
            else if (codePoint >= 0xAC00 && codePoint <= 0xD7AF)
                return "Hangul";
            else if (codePoint >= 0x0400 && codePoint <= 0x04FF)
                return "Cyrillic";
            else if ((codePoint >= 0x0041 && codePoint <= 0x005A) || (codePoint >= 0x0061 && codePoint <= 0x007A))
                return "Latin";
            else
                return "Other";
        }

        /// <summary>
        /// Initializes language profiles for detection.
        /// </summary>
        private void InitializeLanguageProfiles()
        {
            // English character frequency profile
            _languageProfiles["en"] = new Dictionary<char, double>
            {
                {'e', 0.1270}, {'t', 0.0906}, {'a', 0.0817}, {'o', 0.0751}, {'i', 0.0697},
                {'n', 0.0675}, {'s', 0.0633}, {'h', 0.0609}, {'r', 0.0599}, {'d', 0.0425},
                {'l', 0.0403}, {'c', 0.0278}, {'u', 0.0276}, {'m', 0.0241}, {'w', 0.0236},
                {'f', 0.0223}, {'g', 0.0202}, {'y', 0.0197}, {'p', 0.0193}, {'b', 0.0129}
            };

            // Arabic character frequency profile
            _languageProfiles["ar"] = new Dictionary<char, double>
            {
                {'ا', 0.1234}, {'ل', 0.1089}, {'ي', 0.0876}, {'م', 0.0821}, {'ن', 0.0765},
                {'و', 0.0698}, {'ر', 0.0654}, {'ت', 0.0632}, {'ب', 0.0456}, {'د', 0.0432},
                {'ك', 0.0387}, {'س', 0.0321}, {'ف', 0.0289}, {'ع', 0.0276}, {'ح', 0.0254},
                {'ق', 0.0231}, {'ش', 0.0219}, {'غ', 0.0198}, {'ص', 0.0187}, {'ض', 0.0165}
            };

            // Common words for each language
            _commonWords["en"] = new List<string> { "the", "be", "to", "of", "and", "a", "in", "that", "have", "i", "it", "for", "not", "on", "with", "he", "as", "you", "do", "at" };
            _commonWords["ar"] = new List<string> { "في", "من", "إلى", "على", "أن", "هذا", "تكون", "التي", "كان", "له", "كل", "بعد", "بها", "كانت", "لهذه", "بعض", "حتى", "كما", "هناك", "وقال" };
            _commonWords["es"] = new List<string> { "de", "la", "que", "el", "en", "y", "a", "los", "del", "se", "las", "por", "un", "con", "para", "como", "fue", "una", "pero", "sus" };
            _commonWords["fr"] = new List<string> { "de", "le", "et", "à", "un", "il", "être", "et", "en", "avoir", "que", "pour", "dans", "ce", "son", "une", "sur", "avec", "ne", "se" };
        }

        /// <summary>
        /// Gets supported languages.
        /// </summary>
        /// <returns>List of supported language codes.</returns>
        public List<string> GetSupportedLanguages()
        {
            lock (_lockObject)
            {
                return _languageProfiles.Keys.ToList();
            }
        }

        /// <summary>
        /// Adds a custom language profile.
        /// </summary>
        /// <param name="languageCode">The language code.</param>
        /// <param name="characterFrequency">The character frequency profile.</param>
        /// <param name="commonWords">The common words list.</param>
        public void AddLanguageProfile(string languageCode, Dictionary<char, double> characterFrequency, List<string> commonWords)
        {
            if (string.IsNullOrWhiteSpace(languageCode))
                throw new ArgumentException("Language code cannot be null or empty", nameof(languageCode));
            
            if (characterFrequency == null)
                throw new ArgumentNullException(nameof(characterFrequency));
            
            if (commonWords == null)
                throw new ArgumentNullException(nameof(commonWords));

            lock (_lockObject)
            {
                _languageProfiles[languageCode] = characterFrequency;
                _commonWords[languageCode] = commonWords;
                
                Logger.Log($"Added language profile for: {languageCode}");
            }
        }

        /// <summary>
        /// Gets detection confidence for a text.
        /// </summary>
        /// <param name="text">The text to analyze.</param>
        /// <returns>Confidence score (0-1).</returns>
        public double GetDetectionConfidence(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return 0.0;

            lock (_lockObject)
            {
                try
                {
                    var charFrequency = CalculateCharacterFrequency(text);
                    double bestScore = 0.0;

                    foreach (var languageProfile in _languageProfiles)
                    {
                        double score = CalculateFrequencySimilarity(charFrequency, languageProfile.Value);
                        bestScore = Math.Max(bestScore, score);
                    }

                    return Math.Min(1.0, bestScore * 2); // Scale to 0-1 range
                }
                catch (Exception ex)
                {
                    Logger.LogException(ex, "Error calculating detection confidence");
                    return 0.0;
                }
            }
        }
    }
}