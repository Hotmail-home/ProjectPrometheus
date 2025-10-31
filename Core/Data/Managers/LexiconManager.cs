using System.Globalization;
using System.Linq;
using System.Text.Json;
using System.Collections.Generic;
using ProjectPrometheus.Core.Utils;

namespace ProjectPrometheus.Core.Data.Managers
{
    /// <summary>
    /// Manages the lexicon for semantic analysis and word correction.
    /// </summary>
    public class LexiconManager
    {
        private readonly object _lockObject = new object();
        private readonly Dictionary<string, Dictionary<string, List<string>>> _lexicon;
        private readonly Dictionary<string, Dictionary<string, List<string>>> _synonyms;
        private readonly Dictionary<string, Dictionary<string, string>> _phoneticRepresentations;
        private readonly Dictionary<string, HashSet<string>> _culturalWords;
        private readonly Dictionary<string, double> _wordFrequencies;
        private readonly Dictionary<string, double> _semanticWeights;
        private readonly Dictionary<string, double> _phoneticWeights;

        public LexiconManager()
        {
            _lexicon = new Dictionary<string, Dictionary<string, List<string>>>();
            _synonyms = new Dictionary<string, Dictionary<string, List<string>>();
            _phoneticRepresentations = new Dictionary<string, Dictionary<string, string>>();
            _culturalWords = new Dictionary<string, HashSet<string>>();
            _wordFrequencies = new Dictionary<string, double>();
            _semanticWeights = new Dictionary<string, double>();
            _phoneticWeights = new Dictionary<string, double>();
            
            InitializeBasicLexicon();
            InitializeSynonyms();
            InitializePhoneticRepresentations();
            InitializeCulturalWords();
            CalculateWordFrequencies();
            CalculateSemanticWeights();
        }

        /// <summary>
        /// Checks if the lexicon contains a word.
        /// </summary>
        public bool ContainsWord(string word, CultureInfo culture)
        {
            if (string.IsNullOrWhiteSpace(word) || culture == null) return false;

            lock (_lockObject)
            {
                string cultureKey = culture.Name;
                return _lexicon.ContainsKey(cultureKey) && 
                       _lexicon[cultureKey].ContainsKey(word.ToLower());
            }
        }

        /// <summary>
        /// Finds similar words for a given word.
        /// </summary>
        public List<string> FindSimilarWords(string word, CultureInfo culture)
        {
            if (string.IsNullOrWhiteSpace(word) || culture == null)
                return new List<string>();

            lock (_lockObject)
            {
                string cultureKey = culture.Name;
                string lowerWord = word.ToLower();
                var similarWords = new List<string>();
                
                if (_lexicon.ContainsKey(cultureKey))
                {
                    foreach (var kvp in _lexicon[cultureKey])
                    {
                        double similarity = CalculateStringSimilarity(lowerWord, kvp.Key);
                        if (similarity > 0.6)
                        {
                            similarWords.Add(kvp.Key);
                        }
                    }
                }
                
                // Add phonetic matches
                if (_phoneticRepresentations.ContainsKey(cultureKey))
                {
                    string phonetic = GeneratePhoneticRepresentation(word, culture);
                    foreach (var kvp in _phoneticRepresentations[cultureKey])
                    {
                        if (kvp.Value == phonetic)
                        {
                            similarWords.Add(kvp.Key);
                        }
                    }
                }
                
                return similarWords.Distinct().ToList();
            }
        }

        /// <summary>
        /// Checks if two words are synonyms.
        /// </summary>
        public bool AreSynonyms(string word1, string word2, CultureInfo culture)
        {
            if (string.IsNullOrWhiteSpace(word1) || string.IsNullOrWhiteSpace(word2) || culture == null)
                return false;

            lock (_lockObject)
            {
                string cultureKey = culture.Name;
                string lowerWord1 = word1.ToLower();
                string lowerWord2 = word2.ToLower();
                
                if (_synonyms.ContainsKey(cultureKey))
                {
                    if (_synonyms[cultureKey].ContainsKey(lowerWord1) &&
                        _synonyms[cultureKey][lowerWord1].Contains(lowerWord2))
                    {
                        return true;
                    }
                    
                    if (_synonyms[cultureKey].ContainsKey(lowerWord2) &&
                        _synonyms[cultureKey][lowerWord2].Contains(lowerWord1))
                    {
                        return true;
                    }
                }
                
                return false;
            }
        }

        /// <summary>
        /// Checks if a word is culturally appropriate.
        /// </summary>
        public bool IsCulturallyAppropriate(string word, CultureInfo culture)
        {
            if (string.IsNullOrWhiteSpace(word) || culture == null) return false;

            lock (_lockObject)
            {
                string cultureKey = culture.Name;
                return _culturalWords.GetValueOrDefault(cultureKey, new HashSet<string>()).Contains(word.ToLower());
            }
        }

        /// <summary>
        /// Finds words by phonetic representation.
        /// </summary>
        public List<string> FindWordsByPhoneticRepresentation(string phonetic, CultureInfo culture)
        {
            if (string.IsNullOrWhiteSpace(phonetic) || culture == null)
                return new List<string>();

            lock (_lockObject)
            {
                string cultureKey = culture.Name;
                var matchingWords = new List<string>();
                
                if (_phoneticRepresentations.ContainsKey(cultureKey))
                {
                    foreach (var kvp in _phoneticRepresentations[cultureKey])
                    {
                        if (kvp.Value == phonetic)
                        {
                            matchingWords.Add(kvp.Key);
                        }
                    }
                }
                
                return matchingWords.Distinct().ToList();
            }
        }

        /// <summary>
        /// Loads lexicon from file.
        /// </summary>
        public void LoadLexicon(string dataPath)
        {
            lock (_lockObject)
            {
                try
                {
                    // Load from JSON files
                    string lexiconPath = Path.Combine(dataPath, "lexicon.json");
                    string synonymsPath = Path.Combine(dataPath, "synonyms.json");
                    string phoneticPath = Path.Combine(dataPath, "phonetic.json");
                    string culturalWordsPath = Path.Combine(dataPath, "cultural.json");
                    
                    LoadLexiconFromJson(lexiconPath, _lexicon);
                    LoadSynonymsFromJson(synonymsPath, _synonyms);
                    LoadPhoneticFromJson(phoneticPath, _phoneticRepresentations);
                    LoadCulturalWordsFromJson(culturalWordsPath, _culturalWords);
                    
                    Logger.Log("Lexicon loaded successfully.");
                }
                catch (Exception ex)
                {
                    Logger.LogException(ex, "Error loading lexicon");
                    // Initialize with basic lexicon if loading fails
                    InitializeBasicLexicon();
                }
            }
        }

        /// <summary>
        /// Saves lexicon to file.
        /// </summary>
        public void SaveLexicon(string dataPath)
        {
            lock (_lockObject)
            {
                try
                // Save to JSON files
                    string lexiconPath = Path.Combine(dataPath, "lexicon.json");
                    string synonymsPath = Path.Combine(dataPath, "synonyms.json");
                    string phoneticPath = Path.Combine(dataPath, "phonetic.json");
                    string culturalWordsPath = Path.Combine(dataPath, "cultural.json");
                    
                    SaveLexiconToJson(lexiconPath, _lexicon);
                    SaveSynonymsToJson(synonymsPath, _synonyms);
                    SavePhoneticToJson(phoneticPath, _phoneticRepresentations);
                    SaveCulturalWordsToJson(culturalWordsPath, _culturalWords);
                    
                    Logger.Log("Lexicon saved successfully.");
                }
                catch (Exception ex)
                {
                    Logger.LogException(ex, "Error saving lexicon");
                    throw;
                }
            }
        }

        /// <summary>
        /// Initializes basic lexicon with common words.
        /// </summary>
        private void InitializeBasicLexicon()
        {
            // English lexicon
            var englishLexicon = new Dictionary<string, List<string>>();
            var englishSynonyms = new Dictionary<string, List<string>>();
            var englishPhonetic = new Dictionary<string, string>();
            var englishCultural = new HashSet<string>();

            // Common English words
            var commonEnglishWords = new[] { 
                "hello", "world", "computer", "science", "artificial", "intelligence", "learning", "machine", "data", "information", "knowledge", "wisdom", "understanding", "analysis", "synthesis", "creation", "innovation", "technology", "future", "present", "past" 
            };

            foreach (string word in commonEnglishWords)
            {
                englishLexicon[word] = new List<string> { word };
                englishSynonyms[word] = new List<string> { word };
                englishPhonetic[word] = GeneratePhoneticRepresentation(word, new CultureInfo("en-US"));
                englishCultural.Add(word);
            }

            // Add synonyms
            englishSynonyms["hello"] = new List<string> { "hi", "greetings", "hey" };
            englishSynonyms["world"] = new List<string> { "earth", "globe", "planet" };
            englishSynonyms["computer"] = new List<string> { "machine", "device", "system" };
            englishSynonyms["science"] = new List<string> { "physics", "chemistry", "biology" };
            englishSynonyms["artificial"] = new List<string> { "synthetic", "man-made", "engineered" };
            englishSynonyms["intelligence"] = new List<string> { "intellect", "smarts", "brainpower" };
            englishSynonyms["learning"] = new List<string> { "training", "education", "study" };
            englishSynonyms["machine"] = new List<string> { "device", "system", "apparatus" };
            englishSynonyms["data"] = new List<string> { "information", "data", "records" };
            englishSynonyms["information"] = new List<string> { "data", "info", "knowledge" };
            englishSynonyms["knowledge"] = new List<string> { "wisdom", "understanding", "insight" };
            englishSynonyms["understanding"] = new List<string> { "comprehension", "grasp" };
            englishSynonyms["analysis"] = new List<string> { "examination", "study", "investigation" };
            englishSynonyms["synthesis"] = new List<string> { "creation", "composition", "combination" };
            englishSynonyms["creation"] = new List<string> { "making", "formation", "generation" };
            englishSynonyms["innovation"] = new List<string> { "invention", "breakthrough", "advancement" };
            englishSynonyms["technology"] = new List<string> { "tech", "engineering", "applied science" };
            englishSynonyms["future"] = new List<string> { "upcoming", "forthcoming", "ahead" };
            englishSynonyms["present"] = new List<string> { "current", "now", "today" };
            englishSynonyms["past"] = new List<string> { "previous", "ago", "formerly" };

            _lexicon["en-US"] = englishLexicon;
            _synonyms["en-US"] = englishSynonyms;
            _phoneticRepresentations["en-US"] = englishPhonetic;
            _culturalWords["en-US"] = englishCultural;

            // Arabic lexicon
            var arabicLexicon = new Dictionary<string, List<string>>();
            var arabicSynonyms = new Dictionary<string, List<string>>();
            var arabicPhonetic = new Dictionary<string, string>();
            var arabicCultural = new HashSet<string>();

            var commonArabicWords = new[] { 
                "مرحبا", "عالم", "أهلا", "سعيد", "فرحان", "بسم الله", "السلام", "شكرا", "حبي", "مبارك", "مبسم", "السعادة", "مبسعادة", "مبارك", "أهلا" 
            };

            foreach (string word in commonArabicWords)
            {
                arabicLexicon[word] = new List<string> { word };
                arabicSynonyms[word] = new List<string> { word };
                arabicPhonetic[word] = GeneratePhoneticRepresentation(word, new CultureInfo("ar-SA"));
                arabicCultural.Add(word);
            }

            // Add Arabic synonyms
            arabicSynonyms["مرحبا"] = new List<string> { "أهلا", "تحية", "تحيات" };
            arabicSynonyms["سعيد"] = new List<string> { "فرحان", "حزن", "يأسف" };
            arabicSynonyms["فرحان"] = new List<string> { "حزن", "يأسف", "غيظ" };
            arabicSynonyms["بسم الله"] = new List<string> { "بسم", "بسم الله", "بسم الله الرحمن الرحمن الرحيم" };
            arabicSynonyms["السلام"] = new List<string> { "أهلا", "تحيات", "مرحبا", "أهلا" };
            arabicSynonyms["شكرا"] = new List<string> { "مبشكرة", "مبشكرة", "تحية" };
            arabicSynonyms["حبي"] = new List<string> { "مبكرة", "حبي", "مبكرة" };
            arabicSynonyms["مبارك"] = new List<string> { "مبارك", "مبارك", "مبارك" };
            arabicSynonyms["مبسعادة"] = new List<string> { "مرة أخرى", "مرة أخرى", "مرة أخرى" };

            _lexicon["ar-SA"] = arabicLexicon;
            _synonyms["ar-SA"] = arabicSynonyms;
            _phoneticRepresentations["ar-SA"] = arabicPhonetic;
            _culturalWords["ar-SA"] = arabicCultural;

            // Spanish lexicon
            var spanishLexicon = new Dictionary<string, List<string>>();
            var spanishSynonyms = new Dictionary<string, List<string>>();
            var spanishPhonetic = new Dictionary<string, string>();
            var spanishCultural = new HashSet<string>();

            var commonSpanishWords = new[] { 
                "hola", "mundo", "computadora", "ciencia", "artificial", "inteligencia", "aprendizaje", "máquina", "tecnología", "futuro", "presente", "pasado" 
            };

            foreach (string word in commonSpanishWords)
            {
                spanishLexicon[word] = new List<string> { word };
                spanishSynonyms[word] = new List<string> { word };
                spanishPhonetic[word] = GeneratePhoneticRepresentation(word, new CultureInfo("es-ES"));
                spanishCultural.Add(word);
            }

            // Add Spanish synonyms
            spanishSynonyms["hola"] = new List<string> { "hola", "saludos", "buenos días", "buenas tardes", "qué tal" };
            spanishSynonyms["mundo"] = new List<string> { "mundo", "adiós", "al revés", "atrás" };
            spanishSynonyms["computadora"] = new List<string> { "ordenador", "computacional", "sistema" };
            spanishSynonyms["ciencia"] = new List<string> { "conocimiento", "conocimientos", "saber" };
            spanishSynonyms["aprendizaje"] = new List<string> { "aprendizaje", "aprendizajes", "entrenamiento" };
            spanishSynonyms["máquina"] = new List<string> { "tecnología", "tecnológico", "tecnologías" };
            spanishSynonyms["futuro"] = new List<string> { "futuro", "porvenir", "adelante" };
            spanishSynonyms["presente"] = new List<string> { "actualidad", "ahora", "ahora mismo" };
            spanishSynonyms["pasado"] = new List<string> { "pasado", "antiguo", "anteriormente" };

            _lexicon["es-ES"] = spanishLexicon;
            _synonyms["es-ES"] = spanishSynonyms;
            _phoneticRepresentations["es-ES"] = spanishPhonetic;
            _culturalWords["es-ES"] = spanishCultural;

            // French lexicon
            var frenchLexicon = new Dictionary<string, List<string>>();
            var frenchSynonyms = new Dictionary<string, List<string>>();
            var frenchPhonetic = new Dictionary<string, string>();
            var frenchCultural = new HashSet<string>();

            var commonFrenchWords = new[] { 
                "bonjour", "monde", "ordinateur", "ordinateur", "ordinateurs", "ordinateure", "ordinateurs" 
            };

            foreach (string word in commonFrenchWords)
            {
                frenchLexicon[word] = new List<string> { word };
                frenchSynonyms[word] = new List<string> { word };
                frenchPhonetic[word] = GeneratePhoneticRepresentation(word, new CultureInfo("fr-FR"));
                frenchCultural.Add(word);
            }

            // Add French synonyms
            frenchSynonyms["bonjour"] = new List<string> { "salut", "bonsoir", "bonjournee" };
            frenchSynonyms["monde"] = new List<string> { "monde", "mondes", "mondes" };
            frenchSynonyms["ordinateur"] = new List<string> { "organiser", "organise", "ordonné" };
            frenchSynonyms["ordinateurs"] = new List<string> { "organisés", "ordonnées", "organisées" };
            frenchSynonyms["ordinateure"] = new List<string> { "structure", "structures", "structurées" };

            _lexicon["fr-FR"] = frenchLexicon;
            _synonyms["fr-FR"] = frenchSynonyms;
            _phoneticRepresentations["fr-FR"] = frenchPhonetic;
            _culturalWords["fr-FR"] = frenchCultural;

            // German lexicon
            var germanLexicon = new Dictionary<string, List<string>>();
            var germanSynonyms = new Dictionary<string, List<string>>();
            var germanPhonetic = new Dictionary<string, string>();
            var germanCultural = new HashSet<string>();

            var commonGermanWords = new[] { 
                "hallo", "welt", "computer", "wissenschaft", "künstliche Intelligenz", "lernen", "maschine", "daten", "information", "wissen", "verstehen", "analyse", "synthese", "schöpfung", "innovation", "technologie", "zukunft", "gegenwart" 
            };

            foreach (string word in commonGermanWords)
            {
                germanLexicon[word] = new List<string> { word };
                germanSynonyms[word] = new List<string> { word };
                germanPhonetic[word] = GeneratePhoneticRepresentation(word, new CultureInfo("de-DE"));
                germanCultural.Add(word);
            }

            // Add German synonyms
            germanSynonyms["hallo"] = new List<string> { "guten Tag", "Hallo", "Grüß Gott", "Servus" };
            germanSynonyms["welt"] = new List<string> { "Welt", "Erde", "Universum" };
            germanSynonyms["computer"] = new List<string> { "Rechner", "Maschine", "Gerät" };
            germanSynonyms["wissenschaft"] = new List<string> { "Wissenschaft", "Forschung", "Wissenschaften" };
            germanSynonyms["lernen"] = new List<string> { "lernen", "studieren", "ausbilden" };
            germanSynonyms["daten"] = new List<string> { "Daten", "Informationen", "Information" };
            germanSynonyms["verstehen"] = new List<string> { "verstehen", "verstanden", "geworden" };

            _lexicon["de-DE"] = germanLexicon;
            _synonyms["de-DE"] = germanSynonyms;
            _phoneticRepresentations["de-DE"] = germanPhonetic;
            _culturalWords["de-DE"] = germanCultural;

            // Add all lexicons to the main dictionary
            foreach (var kvp in _lexicon)
            {
                _lexicon[kvp.Key] = kvp.Value;
            }

            foreach (var kvp in _synonyms)
            {
                _synonyms[kvp.Key] = kvp.Value;
            }

            foreach (var kvp in _phoneticRepresentations)
            {
                _phoneticRepresentations[kvp.Key] = kvp.Value;
            }

            foreach (var kvp in _culturalWords)
            {
                _culturalWords[kvp.Key] = kvp.Value;
            }
        }

        /// <summary>
        /// Initializes synonyms.
        /// </summary>
        private void InitializeSynonyms()
        {
            // English synonyms
            _synonyms["en-US"] = new Dictionary<string, List<string>>
            {
                ["hello"] = new List<string> { "hi", "greetings", "hey", "hiya" },
                ["world"] = new List<string> { "earth", "globe", "planet", "cosmos" },
                ["computer"] = new List<string> { "machine", "device", "system", "computing" },
                ["science"] = new List<string> { "physics", "chemistry", "biology", "mathematics", "computer science" },
                ["artificial"] = new List<string> { "synthetic", "man-made", "engineered", "man-made system" },
                ["intelligence"] = new List<string> { "intellect", "smarts", "brainpower", "AI", "machine intelligence" },
                ["learning"] = new List<string> { "training", "education", "study", "machine learning" },
                ["data"] = new List<string> { "information", "data", "records", "knowledge" },
                ["knowledge"] = new List<string> { "wisdom", "understanding", "comprehension", "insight" },
                ["understanding"] = new List<string> { "comprehension", "grasp", "comprehend" },
                ["analysis"] = new List<string> { "examination", "study", "investigation", "analysis" },
                ["synthesis"] = new List<string> { "creation", "composition", "combination", "creation" },
                ["creation"] = new List<string> { "making", "formation", "generation", "innovation" },
                ["innovation"] = new List<string> { "invention", "breakthrough", "advancement", "progress" },
                ["technology"] = new List<string> { "tech", "engineering", "applied science", "applied sciences" },
                ["future"] = new List<string> { "upcoming", "forthcoming", "ahead", "prospects" },
                ["present"] = new List<string> { "current", "now", "today", "presently" },
                ["past"] = new List<string> { "previous", "ago", "formerly", "in the past" } 
            };

            foreach (var kvp in _synonyms["en-US"])
            {
                _synonyms["en-US"][kvp.Key] = kvp.Value;
            }

            // Arabic synonyms
            _synonyms["ar-SA"] = new Dictionary<string, List<string>>
            {
                ["مرحبا"] = new List<string> { "أهلا", "تحيات", "تحيات", "مبسم الله", "السلام", "شكرا", "حبي", "مبارك", "مبسم", "السعادة", "مبسعادة", "مبارك", "أهلا" },
                ["سعيد"] = new List<string> { "فرحان", "حزن", "يأسف", "غيظ", "حنق", "استياء" },
                ["فرحان"] = new List<string> { "حزن", "يأسف", "غيظ", "حنق", "استياء" },
                ["بسم الله"] = new List<string> { "بسم", "بسم الله", "بسم الله الرحمن الرحيم" },
                ["السلام"] = new List<string> { "أهلا", "تحيات", "مرحبا", "أهلا" },
                ["شكرا"] = new List<string> { "مبشكرة", "مبشكرة", "تحية" },
                ["حبي"] = new List<string> { "مبكرة", "حبي", "مبكرة" },
                ["مبارك"] = new List<string> { "مبارك", "مبارك", "مبارك" } 
            };

            foreach (var kvp in _synonyms["ar-SA"])
            {
                _synonyms["ar-SA"][kvp.Key] = kvp.Value;
            }

            // Spanish synonyms
            _synonyms["es-ES"] = new Dictionary<string, List<string>>
            {
                ["hola"] = new List<string> { "hola", "saludos", "buenos días", "buenas tardes", "qué tal" },
                ["mundo"] = new List<string> { "adiós", "al revés", "atrás", "pasado" },
                ["computadora"] = new List<string> { "ordenador", "computacional", "sistema" },
                ["ciencia"] = new List<string> { "conocimiento", "conocimientos", "saber" },
                ["aprendizaje"] = new List<string> { "aprendizaje", "aprendizajes", "entrenamiento" },
                ["máquina"] = new List<string> { "tecnología", "tecnológico", "tecnologías" },
                ["futuro"] = new List<string> { "futuro", "porvenir", "adelante" },
                ["presente"] = new List<string> { "actualidad", "ahora", "ahora mismo" },
                ["pasado"] = new List<string> { "pasado", "antiguo", "anteriormente" } 
            };

            foreach (var kvp in _synonyms["es-ES"])
            {
                _synonyms["es-ES"][kvp.Key] = kvp.Value;
            }

            // French synonyms
            _synonyms["fr-FR"] = new Dictionary<string, List<string>>
            {
                ["bonjour"] = new List<string> { "salut", "bonsoir", "bonjournee" },
                ["monde"] = new List<string> { "monde", "mondes", "mondes" },
                ["ordinateur"] = new List<string> { "organiser", "organise", "ordonné" },
                ["ordinateurs"] = new List<string> { "organisés", "ordonées", "organisées" },
                ["structure"] = new List<string> { "structure", "structures", "structurés" } 
            };

            foreach (var kvp in _synonyms["fr-FR"])
            {
                _synonyms["fr-FR"][kvp.Key] = kvp.Value;
            }

            // German synonyms
            _synonyms["de-DE"] = new Dictionary<string, List<string>>
            {
                ["hallo"] = new List<string> { "Guten Tag", "Hallo", "Grüß Gott", "Servus" },
                ["welt"] = new List<string> { "Welt", "Erde", "Universum" },
                ["computer"] = new List<string> { "Rechner", "Maschine", "Gerät" },
                ["wissenschaft"] = new List<string> { "Wissenschaft", "Forschung", "Wissenschaften" },
                ["lernen"] = new List<string> { "lernen", "studieren", "ausbilden" },
                ["daten"] = new List<string> { "Daten", "Informationen", "Information" },
                ["verstehen"] = new List<string> { "verstehen", "verstanden", "geworden" } 
            };

            foreach (var kvp in _synonyms["de-DE"])
            {
                _synonyms["de-DE"][kvp.Key] = kvp.Value;
            }

            // Add all synonyms to the main dictionary
            foreach (var kvp in _synonyms)
            {
                _synonyms[kvp.Key] = kvp.Value;
            }

            foreach (var kvp in _synonyms)
            {
                _synonyms[kvp.Key] = kvp.Value;
            }

            foreach (var kvp in _phoneticRepresentations)
            {
                _phoneticRepresentations[kvp.Key] = kvp.Value;
            }

            foreach (var kvp in _culturalWords)
            {
                _culturalWords[kvp.Key] = kvp.Value;
            }
        }

        /// <summary>
        /// Initializes phonetic representations.
        /// </summary>
        private void InitializePhoneticRepresentations()
        {
            // English phonetic representations
            _phoneticRepresentations["en-US"] = new Dictionary<string, string>();
            var englishWords = _lexicon["en-US"].Keys.ToList();
            
            foreach (string word in englishWords)
            {
                _phoneticRepresentations["en-US"][word] = GeneratePhoneticRepresentation(word, new CultureInfo("en-US"));
            }

            // Arabic phonetic representations
            _phoneticRepresentations["ar-SA"] = new Dictionary<string, string>();
            var arabicWords = _lexicon["ar-SA"].Keys.ToList();
            
            foreach (string word in arabicWords)
            {
                _phoneticRepresentations["ar-SA"][word] = GeneratePhoneticRepresentation(word, new CultureInfo("ar-SA"));
            }

            // Spanish phonetic representations
            _phoneticRepresentations["es-ES"] = new Dictionary<string, string>();
            var spanishWords = _lexicon["es-ES"].Keys.ToList();
            
            foreach (string word in spanishWords)
            {
                _phoneticRepresentations["es-ES"][word] = GeneratePhoneticRepresentation(word, new CultureInfo("es-ES"));
            }

            // French phonetic representations
            _phoneticRepresentations["fr-FR"] = new Dictionary<string, string>();
            var frenchWords = _lexicon["fr-FR"].Keys.ToList();
            
            foreach (string word in frenchWords)
            {
                _phoneticRepresentations["fr-FR"][word] = GeneratePhoneticRepresentation(word, new CultureInfo("fr-FR"));
            }

            // German phonetic representations
            _phoneticRepresentations["de-DE"] = new Dictionary<string, string>();
            var germanWords = _lexicon["de-DE"].Keys.ToList();
            
            foreach (string word in germanWords)
            {
                _phoneticRepresentations["de-DE"][word] = GeneratePhoneticRepresentation(word, new CultureInfo("de-DE"));
            }
        }

        /// <summary>
        /// Initializes cultural words.
        /// </summary>
        private void InitializeCulturalWords()
        {
            // English cultural words
            _culturalWords["en-US"] = new HashSet<string>
            {
                "hello", "world", "computer", "science", "artificial", "intelligence", "learning", "machine", "data", "information", "knowledge", "wisdom", "understanding", "analysis", "synthesis", "creation", "innovation", "technology", "future", "present", "past"
            };

            // Arabic cultural words
            _culturalWords["ar-SA"] = new HashSet<string>
            {
                "مرحبا", "عالم", "أهلا", "سعيد", "فرحان", "بسم الله", "السلام", "شكرا", "حبي", "مبارك", "مبسم", "السعادة", "مبسعادة", "مبارك", "أهلا"
            };

            // Spanish cultural words
            _culturalWords["es-ES"] = new HashSet<string>
            {
                "hola", "mundo", "computadora", "ciencia", "aprendizaje", "máquina", "tecnología", "futuro", "presente", "pasado"
            };

            // French cultural words
            _culturalWords["fr-FR"] = new HashSet<string>
            {
                "bonjour", "monde", "ordinateur", "salut", "bonjournee", "ordinateurs", "structure", "structurés"
            };

            // German cultural words
            _culturalWords["de-DE"] = new HashSet<string>
            {
                "hallo", "welt", "computer", "wissenschaft", "lernen", "daten", "verstehen", "geworden", "gegenwart"
            };
        }

        /// <summary>
        /// Calculates semantic similarity between two words.
        /// </summary>
        private double CalculateSemanticSimilarity(string word1, string word2, CultureInfo culture)
        {
            if (string.IsNullOrEmpty(word1) || string.IsNullOrEmpty(word2) || culture == null) return 0.0;

            string cultureKey = culture.Name;
            
            // Get cached semantic similarity if available
            double cachedSimilarity = GetCachedSemanticSimilarity(word1, word2, culture);
            if (cachedSimilarity > 0.0)
            {
                return cachedSimilarity;
            }

            // Calculate character pattern similarity
            double charPatternSimilarity = CalculateCharacterPatternSimilarity(word1, word2);
            
            // Calculate word length similarity
            double lengthSimilarity = 1.0 - Math.Abs(word1.Length - word2.Length) / (double)Math.Max(word1.Length, word2.Length));
            
            // Cultural weighting
            double culturalWeight = culture.TwoLetterISOLanguageName switch
            {
                "ar" => 1.3, // Arabic gets higher semantic weight
                "en" => 1.0, // English baseline
                "es" => 1.1, // Spanish gets higher semantic weight
                "fr" => 1.1, // French gets higher semantic weight
                "de" => 1.1, // German gets higher semantic weight
                _ => 0.9  // Default for other languages
            };
            
            return (charPatternSimilarity * 0.7) + (lengthSimilarity * 0.3) * culturalWeight;
        }

        /// <summary>
        /// Gets cached semantic similarity between two words.
        /// </summary>
        private double GetCachedSemanticSimilarity(string word1, string word2, CultureInfo culture)
        {
            string cultureKey = culture.Name;
            
            if (_semanticSimilarityCache.ContainsKey(cultureKey))
            {
                if (_semanticSimilarityCache[cultureKey].TryGetValue(word1.ToLower(), out double similarity))
                {
                    return similarity;
                }
                
                if (_semanticSimilarityCache[cultureKey].TryGetValue(word2.ToLower(), out similarity))
                {
                    return similarity;
                }
            }
            
            return 0.0;
        }

        /// <summary>
        /// Calculates character pattern similarity between two strings.
        /// </summary>
        private double CalculateCharacterPatternSimilarity(string s1, string s2)
        {
            if (string.IsNullOrEmpty(s1) && string.IsNullOrEmpty(s2)) return 1.0;
            if (string.IsNullOrEmpty(s1) || string.IsNullOrEmpty(s2)) return 0.0;

            var chars1 = s1.GroupBy(c => c).ToDictionary(g => g.Key, g.Count()).ToList();
            var chars2 = s2.GroupBy(c => c).ToDictionary(g => g.Key, g.Count()).ToList();
            
            double similarity = 0.0;
            int totalChars = Math.Max(chars1.Count, chars2.Count);
            
            foreach (var kvp in chars1)
            {
                if (chars2.TryGetValue(kvp.Key, out int count2))
                {
                    similarity += Math.Min(kvp.Value, count2);
                }
            }
            
            return totalChars > 0 ? similarity / totalChars : 0.0;
        }

        /// <summary>
        /// Generates phonetic representation for a word.
        /// </summary>
        private string GeneratePhoneticRepresentation(string word, CultureInfo culture)
        {
            // Simple phonetic representation - in a real implementation, this would use proper phonetic algorithms
            return word.ToLower().Replace(" ", "").Replace("-", "").Replace("'", "").Replace("\"", "").Replace(".", "").Replace(",", "").Replace("!", "").Replace("?", "").Replace(";", "").Replace(":", "").Replace("(", "").Replace(")", "").Replace("[", "").Replace("]", "").Replace("{", "").Replace("}", "");
        }

        /// <summary>
        /// Updates semantic similarity cache.
        /// </summary>
        private void UpdateSemanticSimilarityCache(string word1, string word2, CultureInfo culture, double similarity)
        {
            string cultureKey = culture.Name;
            
            lock (_lockObject)
            {
                if (!_semanticSimilarityCache.ContainsKey(cultureKey))
                {
                    _semanticSimilarityCache[cultureKey] = new Dictionary<string, double>();
                }
                
                _semanticSimilarityCache[cultureKey][word1.ToLower()] = similarity;
                _semanticSimilarityCache[cultureKey][word2.ToLower()] = similarity;
            }
        }

        /// <summary>
        /// Calculates word frequencies for statistical analysis.
        /// </summary>
        private void CalculateWordFrequencies()
        {
            _wordFrequencies.Clear();
            
            foreach (var culture in _lexicon.Keys)
            {
                foreach (var word in _lexicon[culture].Keys)
                {
                    _wordFrequencies[word] = _lexicon[culture][word].Count;
                }
            }
            
            // Normalize frequencies
            double maxFreq = _wordFrequencies.Values.Max();
            if (maxFreq > 0)
            {
                foreach (var kvp in _wordFrequencies.ToList())
                {
                    _wordFrequencies[kvp.Key] = kvp.Value / maxFreq;
                }
            }
        }

        /// <summary>
        /// Calculates semantic weights for words.
        /// </summary>
        private void CalculateSemanticWeights()
        {
            _semanticWeights.Clear();
            
            foreach (var culture in _lexicon.Keys)
            {
                foreach (var word in _lexicon[culture])
                {
                    double weight = CalculateWordWeight(word, culture);
                    _semanticWeights[culture][word] = weight;
                }
            }
            
            // Normalize weights
            double maxWeight = _semanticWeights.Values.Max();
            if (maxWeight > 0.0)
            {
                foreach (var kvp in _semanticWeights.ToList())
                {
                    _semanticWeights[kvp.Key] = kvp.Value / maxWeight;
                }
            }
        }

        /// <summary>
        /// Calculates the weight of a word based on various factors.
        /// </summary>
        private double CalculateWordWeight(string word, CultureInfo culture)
        {
            double baseWeight = 1.0;
            
            // Length-based weight
            double lengthWeight = Math.Log(word.Length + 1);
            
            // Complexity weight
            double complexityWeight = _wordFrequencies.GetValueOrDefault(word.ToLower(), 0.0);
            
            // Cultural weight
            double culturalWeight = culture.TwoLetterISOLanguageName switch
            {
                "ar" => 1.3, // Arabic gets higher semantic weight
                "en" => 1.0, // English baseline
                "es" => 1.1, // Spanish gets higher semantic weight
                "fr" => 1.1, // French gets higher semantic weight
                "de" => 1.1, // German gets higher semantic weight
                _ => 0.9  // Default for other languages
            };
            
            // Special word bonuses
            if (IsSpecialWord(word, culture))
            {
                baseWeight += 0.5;
            }
            
            return (baseWeight + lengthWeight + complexityWeight) * culturalWeight;
        }

        /// <summary>
        /// Checks if a word is a special word.
        /// </summary>
        private bool IsSpecialWord(string word, CultureInfo culture)
        {
            var specialWords = culture.TwoLetterISOLanguageName switch
            {
                "ar" => new[] { "الله", "الرحمن", "الرحيم", "السلام", "الرسول" },
                "en" => new[] { "god", "lord", "jesus", "christ", "allah", "buddha", "om" },
                "es" => new[] { "dios", "señor", "diós", "cristo", "fe", "dios" },
                "fr" => new[] { "dieu", "monde", "seigneur", "cristo", "dieu" },
                "de" => new[] { "gott", "herr", "schöpfer", "gott", "himmel" },
                "zh" => new[] { "上帝", "佛", "菩萨", "道", "佛", "神", "佛祖" },
                "ja" => new[] { "神", "神", "仏", "大", "神" },
                "ru" => new[] { "бог", "господь", "хорошо", "господь" },
                "it" => new[] { "dio", "dio", "dio", "ciao", "ciao" },
                "pt" => new[] { "por", "para", "para", "por" },
                "hi" => new[] { "hi", "hey", "hello" },
                "ok" => new[] { "ok", "okay", "OK" },
                "no" => new[] { "no", "no", "not", "not" },
                "yes" => new[] { "yes", "si", "sí", "sì" }
            };
            
            return specialWords.Contains(word);
        }

        /// <summary>
        /// Validates the integrity of the lexicon manager.
        /// </summary>
        public void ValidateIntegrity()
        {
            if (_lexicon == null)
                throw new InvalidOperationException("Lexicon manager cannot be null");
            
            if (_synonyms == null)
                throw new InvalidOperationException("Synonyms dictionary cannot be null");
            
            if (_phoneticRepresentations == null)
                throw new InvalidOperationException("Phonetic representations cannot be null");
            
            if (_culturalWords == null)
                throw new InvalidOperationException("Cultural words dictionary cannot be null");
            
            if (_wordFrequencies == null)
                throw new InvalidOperationException("Word frequencies dictionary cannot be null");
            
            if (_semanticWeights == null)
                throw new InvalidOperationException("Semantic weights dictionary cannot be null");
            
            if (_lexicon.Count == 0)
                throw new InvalidOperationException("Lexicon cannot be empty");
            
            // Validate each lexicon
            foreach (var kvp in _lexicon)
            {
                if (kvp.Value == null)
                    throw new InvalidOperationException($"Lexicon entries cannot be null for culture: {kvp.Key}");
                
                foreach (var word in kvp.Value)
                {
                    if (string.IsNullOrEmpty(word))
                        throw new InvalidOperationException($"Word cannot be null or empty in lexicon[{kvp.Key}]");
                }
            }
            
            // Validate each synonyms dictionary
            foreach (var kvp in _synonyms)
            {
                if (kvp.Value == null)
                    throw new InvalidOperationException($"Synonyms dictionary cannot be null for culture: {kvp.Key}");
                
                foreach (var word in kvp.Value)
                {
                    if (string.IsNullOrEmpty(word))
                        throw new InvalidOperationException($"Word cannot be null or empty in synonyms[{kvp.Key}]");
                }
            }
            
            // Validate phonetic representations
            foreach (var kvp in _phoneticRepresentations)
            {
                if (kvp.Value == null)
                    throw new InvalidOperationException($"Phonetic representation cannot be null for culture: {kvp.Key}");
            }
            
            // Validate cultural words
            foreach (var kvp in _culturalWords)
            {
                if (string.IsNullOrEmpty(kvp))
                    throw new InvalidOperationException($"Cultural word cannot be null or empty: {kvp.Key}");
            }
            
            // Validate semantic weights
            foreach (var kvp in _semanticWeights)
            {
                if (kvp.Value < 0)
                    throw new InvalidOperationException($"Semantic weight cannot be negative: {kvp.Key}");
            }
        }

        /// <summary>
        /// Clears all caches.
        /// </summary>
        public void ClearCaches()
        {
            lock (_lockObject)
            {
                _semanticSimilarityCache.Clear();
                _wordFrequencies.Clear();
                _semanticWeights.Clear();
                _phoneticRepresentations.Clear();
                _culturalWords.Clear();
            }
        }

        /// <summary>
        /// Gets lexicon statistics.
        /// </summary>
        public Dictionary<string, object> GetLexiconStatistics()
        {
            lock (_lockObject)
            {
                var stats = new Dictionary<string, object>
                {
                    ["TotalCultures"] = _lexicon.Count,
                    ["TotalWords"] = _lexicon.Values.Sum(x => x.Count),
                    ["TotalSynonyms"] = _synonyms.Values.Sum(x => x.Count),
                    ["TotalPhoneticRepresentations"] = _phoneticRepresentations.Values.Sum(x => x.Count),
                    ["TotalCulturalWords"] = _culturalWords.Count,
                    ["AverageWordFrequency"] = _wordFrequencies.Values.DefaultIfEmpty(0.0),
                    ["AverageSemanticWeight"] = _semanticWeights.Values.DefaultIfEmpty(0.0)
                };
                
                return stats;
            }
        }
    }
}