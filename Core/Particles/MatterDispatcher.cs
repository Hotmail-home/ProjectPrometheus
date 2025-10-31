using System.Globalization;
using System.Linq;
using ProjectPrometheus.Core.Interfaces;
using ProjectPrometheus.Core.Particles;

namespace ProjectPrometheus.Core.Particles
{
    /// <summary>
    /// Dispatches raw text into appropriate information particles based on their characteristics.
    /// </summary>
    public static class MatterDispatcher
    {
        private static readonly object _lockObject = new object();
        private static readonly Dictionary<string, ParticleType> _particleCache = new Dictionary<string, ParticleType>();

        /// <summary>
        /// Creates the appropriate information particle based on the raw value and culture.
        /// </summary>
        /// <param name="rawValue">The raw text value to convert into a particle.</param>
        /// <param name="culture">The culture context for the particle.</param>
        /// <returns>An appropriate IInformationParticle instance.</returns>
        public static IInformationParticle CreateAtom(string rawValue, CultureInfo culture)
        {
            if (string.IsNullOrWhiteSpace(rawValue))
                throw new ArgumentException("Raw value cannot be null or empty", nameof(rawValue));
            
            if (culture == null)
                throw new ArgumentNullException(nameof(culture));

            ParticleType particleType;
            
            lock (_lockObject)
            {
                // Use cache for performance
                string cacheKey = $"{rawValue.ToLower()}_{culture.Name}";
                if (!_particleCache.TryGetValue(cacheKey, out particleType))
                {
                    particleType = ClassifyParticle(rawValue, culture);
                    _particleCache[cacheKey] = particleType;
                }
            }

            return CreateParticleByType(rawValue, culture, particleType);
        }

        /// <summary>
        /// Creates multiple particles from a text by splitting it into tokens.
        /// </summary>
        /// <param name="text">The text to split into particles.</param>
        /// <param name="culture">The culture context for the particles.</param>
        /// <returns>A list of IInformationParticle instances.</returns>
        public static List<IInformationParticle> CreateAtomsFromText(string text, CultureInfo culture)
        {
            if (string.IsNullOrWhiteSpace(text))
                throw new ArgumentException("Text cannot be null or empty", nameof(text));
            
            if (culture == null)
                throw new ArgumentNullException(nameof(culture));

            var particles = new List<IInformationParticle>();
            var tokens = TokenizeText(text, culture);

            foreach (string token in tokens)
            {
                try
                {
                    var particle = CreateAtom(token, culture);
                    particles.Add(particle);
                }
                catch (Exception ex)
                {
                    // Log error but continue processing other tokens
                    Logger.Log($"Failed to create particle for token '{token}': {ex.Message}");
                }
            }

            return particles;
        }

        /// <summary>
        /// Classifies the type of particle based on the raw value characteristics.
        /// </summary>
        /// <param name="rawValue">The raw value to classify.</param>
        /// <param name="culture">The culture context.</param>
        /// <returns>The appropriate ParticleType.</returns>
        private static ParticleType ClassifyParticle(string rawValue, CultureInfo culture)
        {
            // Priority-based classification
            
            // 1. Check for sacred texts first (highest priority)
            if (IsSacredText(rawValue, culture))
                return ParticleType.Sacred;
            
            // 2. Check for numeric values
            if (IsNumericValue(rawValue, culture))
                return ParticleType.Numeric;
            
            // 3. Check for symbolic content
            if (IsSymbolicContent(rawValue))
                return ParticleType.Symbolic;
            
            // 4. Check for structural content
            if (IsStructuralContent(rawValue))
                return ParticleType.Structural;
            
            // 5. Check for emotive content
            if (IsEmotiveContent(rawValue, culture))
                return ParticleType.Emotive;
            
            // 6. Default to semantic
            return ParticleType.Semantic;
        }

        /// <summary>
        /// Creates a particle instance based on the specified type.
        /// </summary>
        /// <param name="rawValue">The raw value for the particle.</param>
        /// <param name="culture">The culture context.</param>
        /// <param name="particleType">The type of particle to create.</param>
        /// <returns>An IInformationParticle instance.</returns>
        private static IInformationParticle CreateParticleByType(string rawValue, CultureInfo culture, ParticleType particleType)
        {
            try
            {
                return particleType switch
                {
                    ParticleType.Semantic => new SemanticAtom(rawValue, culture),
                    ParticleType.Sacred => CreateSacredAtom(rawValue, culture),
                    ParticleType.Numeric => new NumericAtom(rawValue, culture),
                    ParticleType.Symbolic => new SymbolicAtom(rawValue, culture),
                    ParticleType.Structural => CreateStructuralAtom(rawValue, culture),
                    ParticleType.Emotive => new EmotiveAtom(rawValue, culture),
                    _ => new SemanticAtom(rawValue, culture) // Default fallback
                };
            }
            catch (Exception ex)
            {
                // Fallback to semantic atom if specific creation fails
                Logger.Log($"Failed to create {particleType} particle for '{rawValue}', falling back to Semantic: {ex.Message}");
                return new SemanticAtom(rawValue, culture);
            }
        }

        /// <summary>
        /// Tokenizes text into individual units for particle creation.
        /// </summary>
        /// <param name="text">The text to tokenize.</param>
        /// <param name="culture">The culture context.</param>
        /// <returns>A list of tokens.</returns>
        private static List<string> TokenizeText(string text, CultureInfo culture)
        {
            var tokens = new List<string>();
            
            // Simple tokenization - can be enhanced for better language support
            var words = text.Split(new[] { ' ', '\t', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);
            
            foreach (string word in words)
            {
                if (string.IsNullOrWhiteSpace(word)) continue;
                
                // Handle multi-character tokens (like emojis, symbols)
                if (IsMultiCharacterToken(word))
                {
                    tokens.Add(word);
                }
                else
                {
                    // Split into individual characters for single-character tokens
                    foreach (char c in word)
                    {
                        tokens.Add(c.ToString());
                    }
                }
            }
            
            return tokens.Where(t => !string.IsNullOrWhiteSpace(t)).ToList();
        }

        /// <summary>
        /// Determines if the text represents sacred content.
        /// </summary>
        /// <param name="rawValue">The text to check.</param>
        /// <param name="culture">The culture context.</param>
        /// <returns>True if the text is sacred content.</returns>
        private static bool IsSacredText(string rawValue, CultureInfo culture)
        {
            if (string.IsNullOrWhiteSpace(rawValue)) return false;
            
            string lowerValue = rawValue.ToLower();
            
            // Check for sacred text markers
            var sacredMarkers = GetSacredMarkers(culture);
            return sacredMarkers.Any(marker => lowerValue.Contains(marker));
        }

        /// <summary>
        /// Determines if the text represents a numeric value.
        /// </summary>
        /// <param name="rawValue">The text to check.</param>
        /// <param name="culture">The culture context.</param>
        /// <returns>True if the text is numeric.</returns>
        private static bool IsNumericValue(string rawValue, CultureInfo culture)
        {
            if (string.IsNullOrWhiteSpace(rawValue)) return false;
            
            // Try to parse as number
            return double.TryParse(rawValue, NumberStyles.Any, culture, out _) ||
                   IsRomanNumeral(rawValue) ||
                   IsFraction(rawValue);
        }

        /// <summary>
        /// Determines if the text contains symbolic content.
        /// </summary>
        /// <param name="rawValue">The text to check.</param>
        /// <returns>True if the text is symbolic.</returns>
        private static bool IsSymbolicContent(string rawValue)
        {
            if (string.IsNullOrWhiteSpace(rawValue)) return false;
            
            // Check for emojis
            if (rawValue.Any(c => c >= 0x1F600 && c <= 0x1F64F) || // Emoticons
                rawValue.Any(c => c >= 0x1F300 && c <= 0x1F5FF) || // Misc Symbols
                rawValue.Any(c => c >= 0x1F680 && c <= 0x1F6FF) || // Transport
                rawValue.Any(c => c >= 0x2600 && c <= 0x26FF) ||   // Misc symbols
                rawValue.Any(c => c >= 0x2700 && c <= 0x27BF))     // Dingbats
            {
                return true;
            }
            
            // Check for mathematical symbols
            var mathSymbols = "+-×÷=<>≤≥≠≈∞∑∫√π∂∇∆∩∪∈∉⊂⊃∧∨¬∀∃";
            if (rawValue.Any(c => mathSymbols.Contains(c)))
                return true;
            
            // Check for currency symbols
            var currencySymbols = "$€£¥₹₽₩₪₫₡₦₨₱₲₴₸₼₾₿";
            if (rawValue.Any(c => currencySymbols.Contains(c)))
                return true;
            
            // Check for other symbols
            var symbols = "■□●○◆△▽☆★♠♣♥♦←→↑↓↔↕↖↗↘↙⇐⇒⇑⇓⇔⇕⇖⇗⇘⇙♪♫♬♭♮♯";
            if (rawValue.Any(c => symbols.Contains(c)))
                return true;
            
            return false;
        }

        /// <summary>
        /// Determines if the text represents structural content.
        /// </summary>
        /// <param name="rawValue">The text to check.</param>
        /// <returns>True if the text is structural.</returns>
        private static bool IsStructuralContent(string rawValue)
        {
            if (string.IsNullOrWhiteSpace(rawValue)) return false;
            
            // Check for programming language keywords and symbols
            var programmingKeywords = new[] { "if", "else", "for", "while", "do", "switch", "case", "break", "continue", "return", "try", "catch", "finally", "throw", "class", "public", "private", "protected", "static", "void", "int", "string", "bool", "double", "float", "var", "new", "this", "base", "using", "namespace", "function", "def", "import", "from", "as", "global", "nonlocal", "lambda", "yield", "with", "pass" };
            
            if (programmingKeywords.Contains(rawValue.ToLower()))
                return true;
            
            // Check for programming operators
            var operators = "+-*/=%<>!&|";
            if (rawValue.Any(c => operators.Contains(c)) && rawValue.Length <= 3)
                return true;
            
            // Check for delimiters
            var delimiters = "()[]{};,.:";
            if (rawValue.All(c => delimiters.Contains(c)))
                return true;
            
            // Check for common programming patterns
            if (rawValue.EndsWith("()") || rawValue.Contains(";") || rawValue.Contains("{") || rawValue.Contains("}"))
                return true;
            
            return false;
        }

        /// <summary>
        /// Determines if the text contains emotive content.
        /// </summary>
        /// <param name="rawValue">The text to check.</param>
        /// <param name="culture">The culture context.</param>
        /// <returns>True if the text is emotive.</returns>
        private static bool IsEmotiveContent(string rawValue, CultureInfo culture)
        {
            if (string.IsNullOrWhiteSpace(rawValue)) return false;
            
            string lowerValue = rawValue.ToLower();
            
            // Check for emotional words
            var emotionalWords = GetEmotionalWords(culture);
            return emotionalWords.Any(word => lowerValue.Contains(word));
        }

        /// <summary>
        /// Determines if the token is a multi-character token.
        /// </summary>
        /// <param name="token">The token to check.</param>
        /// <returns>True if it's a multi-character token.</returns>
        private static bool IsMultiCharacterToken(string token)
        {
            if (string.IsNullOrWhiteSpace(token)) return false;
            
            // Emojis and symbols are typically multi-character
            return IsSymbolicContent(token) || token.Length > 1;
        }

        /// <summary>
        /// Creates a sacred atom with appropriate source detection.
        /// </summary>
        /// <param name="rawValue">The raw value.</param>
        /// <param name="culture">The culture context.</param>
        /// <returns>A SacredAtom instance.</returns>
        private static SacredAtom CreateSacredAtom(string rawValue, CultureInfo culture)
        {
            // Detect sacred source
            SacredSource source = DetectSacredSource(rawValue, culture);
            
            // Extract chapter and verse if possible
            var (chapter, verse) = ExtractChapterVerse(rawValue);
            
            return new SacredAtom(rawValue, culture, source, chapter, verse);
        }

        /// <summary>
        /// Creates a structural atom with language detection.
        /// </summary>
        /// <param name="rawValue">The raw value.</param>
        /// <param name="culture">The culture context.</param>
        /// <returns>A StructuralAtom instance.</returns>
        private static StructuralAtom CreateStructuralAtom(string rawValue, CultureInfo culture)
        {
            // Detect programming language
            string language = DetectProgrammingLanguage(rawValue);
            
            return new StructuralAtom(rawValue, culture, language);
        }

        /// <summary>
        /// Detects the sacred source of the text.
        /// </summary>
        /// <param name="rawValue">The text to analyze.</param>
        /// <param name="culture">The culture context.</param>
        /// <returns>The detected SacredSource.</returns>
        private static SacredSource DetectSacredSource(string rawValue, CultureInfo culture)
        {
            string lowerValue = rawValue.ToLower();
            
            if (culture.TwoLetterISOLanguageName == "ar" || 
                lowerValue.Contains("قرآن") || lowerValue.Contains("quran") ||
                lowerValue.Contains("سورة") || lowerValue.Contains("آية"))
                return SacredSource.Quran;
            
            if (lowerValue.Contains("bible") || lowerValue.Contains("jesus") || 
                lowerValue.Contains("christ") || lowerValue.Contains("god"))
                return SacredSource.Bible;
            
            if (lowerValue.Contains("torah") || lowerValue.Contains("moses") ||
                lowerValue.Contains("jewish") || lowerValue.Contains("hebrew"))
                return SacredSource.Torah;
            
            if (lowerValue.Contains("veda") || lowerValue.Contains("upanishad") ||
                lowerValue.Contains("hindu") || lowerValue.Contains("brahman"))
                return SacredSource.Vedas;
            
            if (lowerValue.Contains("buddha") || lowerValue.Contains("dharma") ||
                lowerValue.Contains("tripitaka") || lowerValue.Contains("sutra"))
                return SacredSource.Tripitaka;
            
            return SacredSource.Other;
        }

        /// <summary>
        /// Extracts chapter and verse information from sacred text.
        /// </summary>
        /// <param name="rawValue">The text to analyze.</param>
        /// <returns>A tuple containing chapter and verse numbers.</returns>
        private static (int chapter, int verse) ExtractChapterVerse(string rawValue)
        {
            // Simple pattern matching for chapter:verse format
            var pattern = @"(\d+):(\d+)";
            var match = System.Text.RegularExpressions.Regex.Match(rawValue, pattern);
            
            if (match.Success)
            {
                int chapter = int.Parse(match.Groups[1].Value);
                int verse = int.Parse(match.Groups[2].Value);
                return (chapter, verse);
            }
            
            return (0, 0);
        }

        /// <summary>
        /// Detects the programming language of structural content.
        /// </summary>
        /// <param name="rawValue">The text to analyze.</param>
        /// <returns>The detected programming language.</returns>
        private static string DetectProgrammingLanguage(string rawValue)
        {
            string lowerValue = rawValue.ToLower();
            
            if (lowerValue.Contains("public") || lowerValue.Contains("private") || 
                lowerValue.Contains("namespace") || lowerValue.Contains("using"))
                return "C#";
            
            if (lowerValue.Contains("import") || lowerValue.Contains("package") ||
                lowerValue.Contains("class") && lowerValue.Contains("extends"))
                return "Java";
            
            if (lowerValue.Contains("def") || lowerValue.Contains("import") ||
                lowerValue.Contains("from") || lowerValue.Contains("lambda"))
                return "Python";
            
            if (lowerValue.Contains("function") || lowerValue.Contains("var") ||
                lowerValue.Contains("const") || lowerValue.Contains("let"))
                return "JavaScript";
            
            if (lowerValue.Contains("include") || lowerValue.Contains("std::") ||
                lowerValue.Contains("cout") || lowerValue.Contains("cin"))
                return "C++";
            
            return "Unknown";
        }

        /// <summary>
        /// Checks if the text is a Roman numeral.
        /// </summary>
        /// <param name="rawValue">The text to check.</param>
        /// <returns>True if it's a Roman numeral.</returns>
        private static bool IsRomanNumeral(string rawValue)
        {
            var romanNumerals = "IVXLCDM";
            return rawValue.All(c => romanNumerals.Contains(char.ToUpper(c))) && rawValue.Length > 0;
        }

        /// <summary>
        /// Checks if the text is a fraction.
        /// </summary>
        /// <param name="rawValue">The text to check.</param>
        /// <returns>True if it's a fraction.</returns>
        private static bool IsFraction(string rawValue)
        {
            return rawValue.Contains("/") && rawValue.Split('/').Length == 2 &&
                   rawValue.Split('/').All(part => int.TryParse(part, out _));
        }

        /// <summary>
        /// Gets sacred text markers for a specific culture.
        /// </summary>
        /// <param name="culture">The culture context.</param>
        /// <returns>A list of sacred markers.</returns>
        private static List<string> GetSacredMarkers(CultureInfo culture)
        {
            return culture.TwoLetterISOLanguageName switch
            {
                "ar" => new List<string> { "بسم الله", "الحمد لله", "سبحان الله", "اللهم", "قرآن", "سورة", "آية", "رسول الله", "السلام عليكم" },
                "en" => new List<string> { "in the name of god", "amen", "hallelujah", "bible", "quran", "verse", "chapter", "lord", "god", "jesus", "christ", "allah" },
                "es" => new List<string> { "en el nombre de dios", "amén", "aleluya", "biblia", "corán", "verso", "capítulo", "señor", "dios", "jesús", "cristo" },
                "fr" => new List<string> { "au nom de dieu", "amen", "alléluia", "bible", "coran", "verset", "chapitre", "seigneur", "dieu", "jésus", "christ" },
                _ => new List<string> { "god", "lord", "amen", "holy", "sacred", "divine", "bible", "quran", "verse", "chapter" }
            };
        }

        /// <summary>
        /// Gets emotional words for a specific culture.
        /// </summary>
        /// <param name="culture">The culture context.</param>
        /// <returns>A list of emotional words.</returns>
        private static List<string> GetEmotionalWords(CultureInfo culture)
        {
            return culture.TwoLetterISOLanguageName switch
            {
                "ar" => new List<string> { "سعيد", "حزين", "غاضب", "خائف", "محب", "مبتهج", "متحمس", "قلق", "مطمئن", "مندهش", "متفائل", "يائس" },
                "en" => new List<string> { "happy", "sad", "angry", "afraid", "love", "excited", "worried", "calm", "surprised", "hopeful", "desperate", "joyful" },
                "es" => new List<string> { "feliz", "triste", "enojado", "temeroso", "amor", "emocionado", "preocupado", "calma", "sorprendido", "esperanzado", "desesperado" },
                "fr" => new List<string> { "heureux", "triste", "en colère", "peureux", "amour", "excité", "inquiet", "calme", "surpris", "plein d'espoir", "désespéré" },
                _ => new List<string> { "happy", "sad", "angry", "afraid", "love", "excited", "worried", "calm", "surprised", "hopeful", "desperate" }
            };
        }

        /// <summary>
        /// Clears the particle cache.
        /// </summary>
        public static void ClearCache()
        {
            lock (_lockObject)
            {
                _particleCache.Clear();
            }
        }

        /// <summary>
        /// Gets cache statistics.
        /// </summary>
        /// <returns>A tuple with cache count and memory usage information.</returns>
        public static (int CacheCount, long MemoryUsage) GetCacheStats()
        {
            lock (_lockObject)
            {
                return (_particleCache.Count, GC.GetTotalMemory(false));
            }
        }
    }
}