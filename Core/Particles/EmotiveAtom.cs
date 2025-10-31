using System.Globalization;
using System.Linq;
using ProjectPrometheus.Core.Interfaces;

namespace ProjectPrometheus.Core.Particles
{
    /// <summary>
    /// Represents an emotive information particle containing emotions and feelings.
    /// </summary>
    public class EmotiveAtom : IInformationParticle
    {
        public Guid Id { get; }
        public string RawValue { get; }
        public ParticleType Type => ParticleType.Emotive;
        public CultureInfo Culture { get; }
        public EnergyVector TotalEnergy { get; private set; }
        public EmotionCategory Category { get; }
        public double Intensity { get; }
        public bool IsPositive { get; }
        public bool IsNegative { get; }
        public bool IsNeutral { get; }

        public EmotiveAtom(string rawValue, CultureInfo culture)
        {
            Id = Guid.NewGuid();
            RawValue = string.IsNullOrWhiteSpace(rawValue) ? throw new ArgumentException("Raw value cannot be null or empty", nameof(rawValue)) : rawValue.Trim();
            Culture = culture ?? throw new ArgumentNullException(nameof(culture));
            
            Category = ClassifyEmotion(RawValue, culture);
            Intensity = CalculateEmotionIntensity(RawValue, culture);
            IsPositive = IsPositiveEmotion(RawValue, culture);
            IsNegative = IsNegativeEmotion(RawValue, culture);
            IsNeutral = IsNeutralEmotion(RawValue, culture);
            
            TotalEnergy = CalculateEnergyVector();
            ValidateIntegrity();
        }

        private EnergyVector CalculateEnergyVector()
        {
            double semanticEnergy = CalculateEmotiveSemanticEnergy();
            double phoneticEnergy = CalculateEmotivePhoneticEnergy();
            double patternEnergy = CalculateEmotivePatternEnergy();

            return new EnergyVector(semanticEnergy, phoneticEnergy, patternEnergy);
        }

        private double CalculateEmotiveSemanticEnergy()
        {
            // Base semantic energy from emotion category
            double categoryEnergy = Category switch
            {
                EmotionCategory.Joy => 2.8,
                EmotionCategory.Love => 3.0,
                EmotionCategory.Anger => 2.6,
                EmotionCategory.Fear => 2.4,
                EmotionCategory.Sadness => 2.2,
                EmotionCategory.Surprise => 2.5,
                EmotionCategory.Disgust => 2.1,
                EmotionCategory.Trust => 2.7,
                EmotionCategory.Anticipation => 2.3,
                EmotionCategory.Calm => 1.8,
                EmotionCategory.Excitement => 2.9,
                EmotionCategory.Nostalgia => 2.0,
                EmotionCategory.Hope => 2.6,
                EmotionCategory.Despair => 2.2,
                _ => 1.5
            };
            
            // Intensity multiplier
            double intensityMultiplier = 0.5 + (Intensity * 0.5);
            
            // Cultural emotional weight
            double culturalWeight = CalculateCulturalEmotionalWeight();
            
            // Emotional complexity
            double complexityEnergy = CalculateEmotionalComplexity();
            
            return (categoryEnergy + complexityEnergy) * intensityMultiplier * culturalWeight;
        }

        private double CalculateEmotivePhoneticEnergy()
        {
            // Phonetic energy based on emotional expression
            double basePhonetic = RawValue.Length * 0.6;
            
            // Emotional intensity affects phonetic energy
            double intensityPhonetic = Intensity * RawValue.Length * 0.4;
            
            // Rhythmic patterns in emotional expression
            double rhythmicEnergy = CalculateEmotionalRhythm();
            
            // Vocal patterns (exclamation marks, question marks)
            double vocalEnergy = CalculateVocalPatterns();
            
            return basePhonetic + intensityPhonetic + rhythmicEnergy + vocalEnergy;
        }

        private double CalculateEmotivePatternEnergy()
        {
            // Pattern recognition in emotional expressions
            double patternScore = 0.0;
            
            // Repetition patterns (common in emotional expressions)
            if (HasEmotionalRepetition())
            {
                patternScore += 1.5;
            }
            
            // Exaggeration patterns
            if (HasExaggerationPattern())
            {
                patternScore += 1.2;
            }
            
            // Emotional punctuation patterns
            if (HasEmotionalPunctuation())
            {
                patternScore += 1.0;
            }
            
            // Cultural emotional patterns
            double culturalPatternScore = CalculateCulturalEmotionalPatterns();
            
            return (patternScore + culturalPatternScore) * RawValue.Length * 0.3;
        }

        private double CalculateCulturalEmotionalWeight()
        {
            // Cultural weight varies by language and culture
            return Culture.TwoLetterISOLanguageName switch
            {
                "ar" => 1.3, // Arabic has rich emotional expressions
                "es" => 1.2, // Spanish is emotionally expressive
                "it" => 1.2, // Italian is emotionally expressive
                "fr" => 1.1, // French has emotional nuance
                "en" => 1.0, // English baseline
                "de" => 0.9, // German is more reserved
                "ja" => 0.8, // Japanese is more subtle
                _ => 1.0
            };
        }

        private double CalculateEmotionalComplexity()
        {
            // Emotional complexity based on mixed emotions
            double complexity = 0.0;
            
            // Check for mixed emotions
            if (HasMixedEmotions())
            {
                complexity += 1.5;
            }
            
            // Check for nuanced emotions
            if (HasNuancedEmotions())
            {
                complexity += 1.2;
            }
            
            // Check for contextual emotions
            if (HasContextualEmotions())
            {
                complexity += 1.0;
            }
            
            return complexity;
        }

        private double CalculateEmotionalRhythm()
        {
            // Rhythmic patterns in emotional expression
            double rhythmScore = 0.0;
            
            // Syllable patterns
            int syllableCount = CountSyllables();
            double syllableRhythm = syllableCount > 0 ? (double)syllableCount / RawValue.Length : 0;
            rhythmScore += syllableRhythm * 2.0;
            
            // Stress patterns
            double stressPattern = CalculateStressPattern();
            rhythmScore += stressPattern;
            
            // Flow patterns
            double flowPattern = CalculateEmotionalFlow();
            rhythmScore += flowPattern;
            
            return rhythmScore;
        }

        private double CalculateVocalPatterns()
        {
            // Vocal patterns from punctuation
            double vocalScore = 0.0;
            
            // Exclamation marks indicate excitement/anger
            int exclamationCount = RawValue.Count(c => c == '!');
            vocalScore += exclamationCount * 0.8;
            
            // Question marks indicate confusion/surprise
            int questionCount = RawValue.Count(c => c == '?');
            vocalScore += questionCount * 0.6;
            
            // Ellipsis indicate hesitation/sadness
            int ellipsisCount = RawValue.Count(c => c == '.');
            if (ellipsisCount >= 3)
            {
                vocalScore += 0.5;
            }
            
            return vocalScore;
        }

        private double CalculateCulturalEmotionalPatterns()
        {
            // Cultural emotional expression patterns
            double culturalScore = 0.0;
            
            // Check for culture-specific emotional expressions
            if (HasCulturalEmotionalMarkers())
            {
                culturalScore += 1.0;
            }
            
            // Check for culturally appropriate emotional intensity
            if (HasCulturallyAppropriateIntensity())
            {
                culturalScore += 0.8;
            }
            
            return culturalScore;
        }

        private EmotionCategory ClassifyEmotion(string emotion, CultureInfo culture)
        {
            string lowerEmotion = emotion.ToLower();
            
            // Joy-related emotions
            if (ContainsAny(lowerEmotion, GetJoyWords(culture)))
                return EmotionCategory.Joy;
            
            // Love-related emotions
            if (ContainsAny(lowerEmotion, GetLoveWords(culture)))
                return EmotionCategory.Love;
            
            // Anger-related emotions
            if (ContainsAny(lowerEmotion, GetAngerWords(culture)))
                return EmotionCategory.Anger;
            
            // Fear-related emotions
            if (ContainsAny(lowerEmotion, GetFearWords(culture)))
                return EmotionCategory.Fear;
            
            // Sadness-related emotions
            if (ContainsAny(lowerEmotion, GetSadnessWords(culture)))
                return EmotionCategory.Sadness;
            
            // Surprise-related emotions
            if (ContainsAny(lowerEmotion, GetSurpriseWords(culture)))
                return EmotionCategory.Surprise;
            
            // Disgust-related emotions
            if (ContainsAny(lowerEmotion, GetDisgustWords(culture)))
                return EmotionCategory.Disgust;
            
            // Trust-related emotions
            if (ContainsAny(lowerEmotion, GetTrustWords(culture)))
                return EmotionCategory.Trust;
            
            // Anticipation-related emotions
            if (ContainsAny(lowerEmotion, GetAnticipationWords(culture)))
                return EmotionCategory.Anticipation;
            
            // Calm-related emotions
            if (ContainsAny(lowerEmotion, GetCalmWords(culture)))
                return EmotionCategory.Calm;
            
            // Excitement-related emotions
            if (ContainsAny(lowerEmotion, GetExcitementWords(culture)))
                return EmotionCategory.Excitement;
            
            // Nostalgia-related emotions
            if (ContainsAny(lowerEmotion, GetNostalgiaWords(culture)))
                return EmotionCategory.Nostalgia;
            
            // Hope-related emotions
            if (ContainsAny(lowerEmotion, GetHopeWords(culture)))
                return EmotionCategory.Hope;
            
            // Despair-related emotions
            if (ContainsAny(lowerEmotion, GetDespairWords(culture)))
                return EmotionCategory.Despair;
            
            return EmotionCategory.Neutral;
        }

        private double CalculateEmotionIntensity(string emotion, CultureInfo culture)
        {
            double intensity = 0.5; // Base intensity
            
            // Length-based intensity
            intensity += Math.Min(0.3, emotion.Length * 0.02);
            
            // Punctuation-based intensity
            intensity += emotion.Count(c => c == '!') * 0.1;
            intensity += emotion.Count(c => c == '?') * 0.05;
            
            // Capitalization-based intensity
            if (emotion.ToUpper() == emotion && emotion.Length > 1)
            {
                intensity += 0.2;
            }
            
            // Repetition-based intensity
            if (HasEmotionalRepetition())
            {
                intensity += 0.15;
            }
            
            // Cultural intensity modifiers
            intensity *= GetCulturalIntensityModifier(culture);
            
            return Math.Min(1.0, Math.Max(0.0, intensity));
        }

        private bool IsPositiveEmotion(string emotion, CultureInfo culture)
        {
            var positiveWords = GetPositiveWords(culture);
            return ContainsAny(emotion.ToLower(), positiveWords);
        }

        private bool IsNegativeEmotion(string emotion, CultureInfo culture)
        {
            var negativeWords = GetNegativeWords(culture);
            return ContainsAny(emotion.ToLower(), negativeWords);
        }

        private bool IsNeutralEmotion(string emotion, CultureInfo culture)
        {
            var neutralWords = GetNeutralWords(culture);
            return ContainsAny(emotion.ToLower(), neutralWords);
        }

        private bool HasEmotionalRepetition()
        {
            // Check for repeated characters or words
            return RawValue.GroupBy(c => c).Any(g => g.Count() > 2) ||
                   RawValue.Split(' ').GroupBy(w => w).Any(g => g.Count() > 1);
        }

        private bool HasExaggerationPattern()
        {
            // Check for exaggeration patterns
            return RawValue.Contains("very") || RawValue.Contains("so") || 
                   RawValue.Contains("really") || RawValue.Contains("extremely") ||
                   RawValue.Contains("تماما") || RawValue.Contains("جدا") ||
                   RawValue.Contains("بشدة") || RawValue.Contains("للغاية");
        }

        private bool HasEmotionalPunctuation()
        {
            // Check for emotional punctuation patterns
            return RawValue.Contains("!") || RawValue.Contains("?") || 
                   RawValue.Contains("...") || RawValue.Contains("!!!") ||
                   RawValue.Contains("!!!") || RawValue.Contains("???");
        }

        private bool HasMixedEmotions()
        {
            // Check for mixed emotional indicators
            bool hasPositive = IsPositiveEmotion(RawValue, Culture);
            bool hasNegative = IsNegativeEmotion(RawValue, Culture);
            return hasPositive && hasNegative;
        }

        private bool HasNuancedEmotions()
        {
            // Check for nuanced emotional expressions
            return RawValue.Contains("but") || RawValue.Contains("however") ||
                   RawValue.Contains("although") || RawValue.Contains("yet") ||
                   RawValue.Contains("لكن") || RawValue.Contains("مع ذلك") ||
                   RawValue.Contains("على الرغم من") || RawValue.Contains("بينما");
        }

        private bool HasContextualEmotions()
        {
            // Check for contextual emotional markers
            return RawValue.Contains("because") || RawValue.Contains("since") ||
                   RawValue.Contains("due to") || RawValue.Contains("as a result") ||
                   RawValue.Contains("لأن") || RawValue.Contains("بسبب") ||
                   RawValue.Contains("نتيجة ل") || RawValue.Contains("كنتيجة");
        }

        private int CountSyllables()
        {
            // Simple syllable counting
            int syllableCount = 0;
            bool previousWasVowel = false;
            string vowels = "aeiouAEIOU";
            
            foreach (char c in RawValue)
            {
                bool isVowel = vowels.Contains(c);
                if (isVowel && !previousWasVowel)
                {
                    syllableCount++;
                }
                previousWasVowel = isVowel;
            }
            
            return Math.Max(1, syllableCount);
        }

        private double CalculateStressPattern()
        {
            // Calculate stress patterns in emotional expression
            double stressScore = 0.0;
            
            // Capitalization indicates stress
            int capitalCount = RawValue.Count(char.IsUpper);
            stressScore += capitalCount * 0.1;
            
            // Punctuation indicates stress
            stressScore += RawValue.Count(c => c == '!') * 0.2;
            stressScore += RawValue.Count(c => c == '?') * 0.15;
            
            return stressScore;
        }

        private double CalculateEmotionalFlow()
        {
            // Calculate emotional flow patterns
            double flowScore = 0.0;
            
            // Smooth flow (few interruptions)
            int interruptions = RawValue.Count(c => c == ',' || c == ';' || c == '-');
            flowScore += Math.Max(0, (RawValue.Length - interruptions) / (double)RawValue.Length);
            
            // Emotional progression
            if (HasEmotionalProgression())
            {
                flowScore += 0.5;
            }
            
            return flowScore;
        }

        private bool HasCulturalEmotionalMarkers()
        {
            // Check for culture-specific emotional markers
            return Culture.TwoLetterISOLanguageName switch
            {
                "ar" => RawValue.Contains("الحمد لله") || RawValue.Contains("سبحان الله") || RawValue.Contains("اللهم"),
                "es" => RawValue.Contains("Dios") || RawValue.Contains("Ay") || RawValue.Contains("Vaya"),
                "fr" => RawValue.Contains("Oh") || RawValue.Contains("Mon") || RawValue.Contains("Dieu"),
                "de" => RawValue.Contains("Oh") || RawValue.Contains("Gott") || RawValue.Contains("Mein"),
                "it" => RawValue.Contains("Oh") || RawValue.Contains("Dio") || RawValue.Contains("Mio"),
                _ => false
            };
        }

        private bool HasCulturallyAppropriateIntensity()
        {
            // Check if emotional intensity is culturally appropriate
            double culturalNorm = GetCulturalIntensityNorm(Culture);
            return Math.Abs(Intensity - culturalNorm) <= 0.3;
        }

        private bool HasEmotionalProgression()
        {
            // Check for emotional progression in the expression
            string[] words = RawValue.Split(' ');
            if (words.Length < 2) return false;
            
            // Simple check for emotional progression
            for (int i = 1; i < words.Length; i++)
            {
                if (GetEmotionalWeight(words[i]) > GetEmotionalWeight(words[i - 1]))
                {
                    return true;
                }
            }
            
            return false;
        }

        private double GetEmotionalWeight(string word)
        {
            // Get emotional weight of a word
            if (IsPositiveEmotion(word, Culture)) return 0.8;
            if (IsNegativeEmotion(word, Culture)) return 0.6;
            if (IsNeutralEmotion(word, Culture)) return 0.4;
            return 0.5;
        }

        private double GetCulturalIntensityModifier(CultureInfo culture)
        {
            // Get cultural intensity modifier
            return culture.TwoLetterISOLanguageName switch
            {
                "ar" => 1.2, // Arabic culture allows higher emotional expression
                "es" => 1.1, // Spanish culture is emotionally expressive
                "it" => 1.1, // Italian culture is emotionally expressive
                "fr" => 1.0, // French culture is moderately expressive
                "en" => 1.0, // English culture baseline
                "de" => 0.9, // German culture is more reserved
                "ja" => 0.8, // Japanese culture is more subtle
                _ => 1.0
            };
        }

        private double GetCulturalIntensityNorm(CultureInfo culture)
        {
            // Get cultural intensity norm
            return culture.TwoLetterISOLanguageName switch
            {
                "ar" => 0.7,
                "es" => 0.65,
                "it" => 0.65,
                "fr" => 0.6,
                "en" => 0.6,
                "de" => 0.5,
                "ja" => 0.4,
                _ => 0.6
            };
        }

        private bool ContainsAny(string text, IEnumerable<string> words)
        {
            return words.Any(word => text.Contains(word));
        }

        private string[] GetJoyWords(CultureInfo culture)
        {
            return culture.TwoLetterISOLanguageName switch
            {
                "ar" => new[] { "سعيد", "فرح", "بهجة", "سرور", "مبتهج", "مسرور" },
                "es" => new[] { "feliz", "alegre", "contento", "gozoso", "jubiloso" },
                "fr" => new[] { "heureux", "joyeux", "content", "ravi", "enchanté" },
                "de" => new[] { "glücklich", "froh", "erfreut", "lustig", "fröhlich" },
                "it" => new[] { "felice", "allegro", "contento", "gaio", "lieto" },
                _ => new[] { "happy", "joy", "glad", "cheerful", "delighted", "joyful" }
            };
        }

        private string[] GetLoveWords(CultureInfo culture)
        {
            return culture.TwoLetterISOLanguageName switch
            {
                "ar" => new[] { "حب", "عشق", "هوى", "شغف", "غرام", "وداد" },
                "es" => new[] { "amor", "querer", "amar", "afecto", "cariño" },
                "fr" => new[] { "amour", "aimer", "adorer", "tendresse", "affection" },
                "de" => new[] { "liebe", "lieben", "zuneigung", "herz", "gefühl" },
                "it" => new[] { "amore", "amare", "affetto", "tenerezza", "cuore" },
                _ => new[] { "love", "adore", "cherish", "affection", "devotion", "heart" }
            };
        }

        private string[] GetAngerWords(CultureInfo culture)
        {
            return culture.TwoLetterISOLanguageName switch
            {
                "ar" => new[] { "غضب", "غضبان", "سخط", "حنق", "غيظ", "استياء" },
                "es" => new[] { "enojado", "ira", "furioso", "rabia", "cólera" },
                "fr" => new[] { "colère", "fâché", "furieux", "rage", "irrité" },
                "de" => new[] { "wütend", "zorn", "ärger", "groll", "wut" },
                "it" => new[] { "arrabbiato", "rabbia", "ira", "furia", "sdegno" },
                _ => new[] { "angry", "rage", "furious", "mad", "irritated", "annoyed" }
            };
        }

        private string[] GetFearWords(CultureInfo culture)
        {
            return culture.TwoLetterISOLanguageName switch
            {
                "ar" => new[] { "خوف", "خائف", "رهبة", "فزع", "هلع", "قلق" },
                "es" => new[] { "miedo", "temor", "pánico", "terror", "angustia" },
                "fr" => new[] { "peur", "crainte", "terreur", "panique", "angoisse" },
                "de" => new[] { "angst", "furcht", "schreck", "panik", "sorge" },
                "it" => new[] { "paura", "timore", "terrore", "panico", "ansia" },
                _ => new[] { "fear", "afraid", "scared", "terror", "panic", "anxiety" }
            };
        }

        private string[] GetSadnessWords(CultureInfo culture)
        {
            return culture.TwoLetterISOLanguageName switch
            {
                "ar" => new[] { "حزن", "حزين", "أسى", "كآبة", "يأس", "أسف" },
                "es" => new[] { "triste", "tristeza", "pena", "dolor", "melancolía" },
                "fr" => new[] { "triste", "tristesse", "peine", "chagrin", "mélancolie" },
                "de" => new[] { "traurig", "traurigkeit", "schmerz", "kummer", "melancholie" },
                "it" => new[] { "triste", "tristezza", "dolore", "pena", "melanconia" },
                _ => new[] { "sad", "sadness", "sorrow", "grief", "melancholy", "depressed" }
            };
        }

        private string[] GetSurpriseWords(CultureInfo culture)
        {
            return culture.TwoLetterISOLanguageName switch
            {
                "ar" => new[] { "مفاجأة", "مندهش", "مستغرب", "مذهول", "متحير" },
                "es" => new[] { "sorpresa", "sorprendido", "asombro", "impactado" },
                "fr" => new[] { "surprise", "surpris", "étonné", "stupéfait", "étonnement" },
                "de" => new[] { "überraschung", "überrascht", "erstaunt", "bestürzt" },
                "it" => new[] { "sorpresa", "sorpreso", "stupore", "meravigliato" },
                _ => new[] { "surprise", "surprised", "amazed", "astonished", "shocked" }
            };
        }

        private string[] GetDisgustWords(CultureInfo culture)
        {
            return culture.TwoLetterISOLanguageName switch
            {
                "ar" => new[] { "اشمئزاز", "قرف", "تنفير", "اشمئز", "مقرف" },
                "es" => new[] { "asco", "repugnancia", "disgusto", "asqueado" },
                "fr" => new[] { "dégoût", "répulsion", "dégouté", "écœuré" },
                "de" => new[] { "ekel", "widerwillen", "angeekelt", "widerlich" },
                "it" => new[] { "disgusto", "repulsione", "schifo", "nausea" },
                _ => new[] { "disgust", "revulsion", "repulsed", "sickened", "nausea" }
            };
        }

        private string[] GetTrustWords(CultureInfo culture)
        {
            return culture.TwoLetterISOLanguageName switch
            {
                "ar" => new[] { "ثقة", "موثوق", "ائتمان", "اطمئنان", "يقين" },
                "es" => new[] { "confianza", "fiar", "creer", "seguridad" },
                "fr" => new[] { "confiance", "croire", "sécurité", "assurance" },
                "de" => new[] { "vertrauen", "glauben", "sicherheit", "zuversicht" },
                "it" => new[] { "fiducia", "credere", "sicurezza", "affidamento" },
                _ => new[] { "trust", "believe", "confidence", "faith", "reliance" }
            };
        }

        private string[] GetAnticipationWords(CultureInfo culture)
        {
            return culture.TwoLetterISOLanguageName switch
            {
                "ar" => new[] { "توقع", "ترقب", "انتظار", "تطلع", "أمل" },
                "es" => new[] { "anticipación", "esperar", "prever", "aguardar" },
                "fr" => new[] { "anticipation", "attendre", "prévoir", "espérer" },
                "de" => new[] { "erwartung", "warten", "vorhersehen", "hoffen" },
                "it" => new[] { "anticipazione", "aspettare", "prevedere", "sperare" },
                _ => new[] { "anticipation", "expect", "await", "foresee", "hope" }
            };
        }

        private string[] GetCalmWords(CultureInfo culture)
        {
            return culture.TwoLetterISOLanguageName switch
            {
                "ar" => new[] { "هدوء", "هادئ", "سكينة", "طمأنينة", "راحة" },
                "es" => new[] { "calma", "tranquilo", "paz", "serenidad" },
                "fr" => new[] { "calme", "tranquille", "paix", "sérénité" },
                "de" => new[] { "ruhe", "ruhig", "frieden", "gelassenheit" },
                "it" => new[] { "calma", "tranquillo", "pace", "serenità" },
                _ => new[] { "calm", "peaceful", "serene", "tranquil", "composed" }
            };
        }

        private string[] GetExcitementWords(CultureInfo culture)
        {
            return culture.TwoLetterISOLanguageName switch
            {
                "ar" => new[] { "حماس", "متحمس", "إثارة", "شغف", "نشوة" },
                "es" => new[] { "emoción", "emocionado", "entusiasmo", "excitado" },
                "fr" => new[] { "excitation", "excité", "enthousiasme", "passion" },
                "de" => new[] { "erregung", "erregt", "begeisterung", "leidenschaft" },
                "it" => new[] { "eccitazione", "eccitato", "entusiasmo", "passione" },
                _ => new[] { "excitement", "excited", "enthusiasm", "passion", "thrill" }
            };
        }

        private string[] GetNostalgiaWords(CultureInfo culture)
        {
            return culture.TwoLetterISOLanguageName switch
            {
                "ar" => new[] { "حنين", "شوق", "ذكريات", "ماضي", "تراث" },
                "es" => new[] { "nostalgia", "añoranza", "recuerdos", "pasado" },
                "fr" => new[] { "nostalgie", "souvenirs", "passé", "retrouver" },
                "de" => new[] { "nostalgie", "sehnsucht", "erinnerungen", "vergangenheit" },
                "it" => new[] { "nostalgia", "rimpianto", "ricordi", "passato" },
                _ => new[] { "nostalgia", "longing", "memories", "past", "reminisce" }
            };
        }

        private string[] GetHopeWords(CultureInfo culture)
        {
            return culture.TwoLetterISOLanguageName switch
            {
                "ar" => new[] { "أمل", "متفائل", "رجاء", "تطلع", "أماني" },
                "es" => new[] { "esperanza", "esperar", "optimismo", "deseo" },
                "fr" => new[] { "espoir", "attendre", "optimisme", "désir" },
                "de" => new[] { "hoffnung", "hoffen", "optimismus", "wunsch" },
                "it" => new[] { "speranza", "sperare", "ottimismo", "desiderio" },
                _ => new[] { "hope", "wish", "optimism", "desire", "expectation" }
            };
        }

        private string[] GetDespairWords(CultureInfo culture)
        {
            return culture.TwoLetterISOLanguageName switch
            {
                "ar" => new[] { "يأس", "ميؤوس", "قنوط", "إحباط", "انكسار" },
                "es" => new[] { "desesperación", "desesperado", "desánimo" },
                "fr" => new[] { "désespoir", "désespéré", "abattement" },
                "de" => new[] { "verzweiflung", "verzweifelt", "mutlosigkeit" },
                "it" => new[] { "disperazione", "disperato", "abbattimento" },
                _ => new[] { "despair", "hopeless", "despondent", "dejection", "desperation" }
            };
        }

        private string[] GetPositiveWords(CultureInfo culture)
        {
            return GetJoyWords(culture).Concat(GetLoveWords(culture)).Concat(GetTrustWords(culture))
                .Concat(GetAnticipationWords(culture)).Concat(GetCalmWords(culture))
                .Concat(GetExcitementWords(culture)).Concat(GetHopeWords(culture)).ToArray();
        }

        private string[] GetNegativeWords(CultureInfo culture)
        {
            return GetAngerWords(culture).Concat(GetFearWords(culture)).Concat(GetSadnessWords(culture))
                .Concat(GetDisgustWords(culture)).Concat(GetDespairWords(culture)).ToArray();
        }

        private string[] GetNeutralWords(CultureInfo culture)
        {
            return culture.TwoLetterISOLanguageName switch
            {
                "ar" => new[] { "طبيعي", "عادي", "معتدل", "متوازن", "محايد" },
                "es" => new[] { "normal", "regular", "moderado", "equilibrado", "neutral" },
                "fr" => new[] { "normal", "ordinaire", "modéré", "équilibré", "neutre" },
                "de" => new[] { "normal", "gewöhnlich", "mäßig", "ausgeglichen", "neutral" },
                "it" => new[] { "normale", "ordinario", "moderato", "equilibrato", "neutrale" },
                _ => new[] { "normal", "ordinary", "moderate", "balanced", "neutral" }
            };
        }

        public void ValidateIntegrity()
        {
            if (string.IsNullOrWhiteSpace(RawValue))
                throw new InvalidOperationException("Raw value cannot be null or empty");
            
            if (Culture == null)
                throw new InvalidOperationException("Culture cannot be null");
            
            if (TotalEnergy == null)
                throw new InvalidOperationException("Total energy cannot be null");
            
            if (!Enum.IsDefined(typeof(EmotionCategory), Category))
                throw new InvalidOperationException("Invalid emotion category");
            
            if (Intensity < 0 || Intensity > 1)
                throw new InvalidOperationException("Intensity must be between 0 and 1");
            
            TotalEnergy.ValidateIntegrity();
        }

        public override string ToString()
        {
            return $"EmotiveAtom: {RawValue} [{Category}] Intensity: {Intensity:F2} Energy: {TotalEnergy.Magnitude:F3}";
        }

        public override bool Equals(object? obj)
        {
            return obj is EmotiveAtom other && 
                   Id.Equals(other.Id) && 
                   RawValue.Equals(other.RawValue, StringComparison.OrdinalIgnoreCase) && 
                   Culture.Equals(other.Culture);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Id, RawValue, Culture);
        }
    }

    /// <summary>
    /// Enumeration of emotion categories.
    /// </summary>
    public enum EmotionCategory
    {
        Unknown = 0,
        Joy = 1,
        Love = 2,
        Anger = 3,
        Fear = 4,
        Sadness = 5,
        Surprise = 6,
        Disgust = 7,
        Trust = 8,
        Anticipation = 9,
        Calm = 10,
        Excitement = 11,
        Nostalgia = 12,
        Hope = 13,
        Despair = 14,
        Neutral = 15
    }
}