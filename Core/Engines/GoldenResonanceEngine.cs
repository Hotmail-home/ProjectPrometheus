using System.Globalization;
using System.Linq;
using ProjectPrometheus.Core.Interfaces;
using ProjectPrometheus.Core.Particles;

namespace ProjectPrometheus.Core.Engines
{
    /// <summary>
    /// Implements the Golden Resonance Principle for evaluating text harmony and aesthetic quality.
    /// Calculates the golden ratio compliance and expressive harmony index.
    /// </summary>
    public class GoldenResonanceEngine
    {
        private const double GOLDEN_RATIO = 1.618033988749895; // φ (phi)
        private const double GOLDEN_TOLERANCE = 0.1; // Acceptable deviation from golden ratio
        
        private readonly object _lockObject = new object();
        private readonly Dictionary<string, double> _harmonyCache;

        public GoldenResonanceEngine()
        {
            _harmonyCache = new Dictionary<string, double>();
        }

        /// <summary>
        /// Calculates the expressive harmony index for a collection of particles.
        /// </summary>
        /// <param name="particles">The particles to analyze.</param>
        /// <returns>The expressive harmony index (0-1).</returns>
        public static double CalculateExpressiveHarmonyIndex(List<IInformationParticle> particles)
        {
            if (particles == null || particles.Count == 0)
                return 0.0;

            var engine = new GoldenResonanceEngine();
            return engine.CalculateHarmonyIndex(particles);
        }

        /// <summary>
        /// Calculates the harmony index for a collection of particles.
        /// </summary>
        /// <param name="particles">The particles to analyze.</param>
        /// <returns>The harmony index (0-1).</returns>
        public double CalculateHarmonyIndex(List<IInformationParticle> particles)
        {
            if (particles == null || particles.Count == 0)
                throw new ArgumentException("Particles list cannot be null or empty", nameof(particles));

            lock (_lockObject)
            {
                try
                {
                    string cacheKey = GenerateCacheKey(particles);
                    
                    if (_harmonyCache.TryGetValue(cacheKey, out double cachedIndex))
                    {
                        return cachedIndex;
                    }

                    double harmonyIndex = 0.0;
                    int componentCount = 0;

                    // Golden ratio compliance
                    double goldenRatioCompliance = CalculateGoldenRatioCompliance(particles);
                    harmonyIndex += goldenRatioCompliance * 0.3;
                    componentCount++;

                    // Rhythmic harmony
                    double rhythmicHarmony = CalculateRhythmicHarmony(particles);
                    harmonyIndex += rhythmicHarmony * 0.2;
                    componentCount++;

                    // Semantic harmony
                    double semanticHarmony = CalculateSemanticHarmony(particles);
                    harmonyIndex += semanticHarmony * 0.2;
                    componentCount++;

                    // Energy harmony
                    double energyHarmony = CalculateEnergyHarmony(particles);
                    harmonyIndex += energyHarmony * 0.15;
                    componentCount++;

                    // Cultural harmony
                    double culturalHarmony = CalculateCulturalHarmony(particles);
                    harmonyIndex += culturalHarmony * 0.15;
                    componentCount++;

                    double finalIndex = componentCount > 0 ? harmonyIndex / componentCount : 0.0;
                    finalIndex = Math.Max(0.0, Math.Min(1.0, finalIndex));

                    _harmonyCache[cacheKey] = finalIndex;
                    return finalIndex;
                }
                catch (Exception ex)
                {
                    Logger.Log($"Error calculating harmony index: {ex.Message}");
                    return 0.0;
                }
            }
        }

        /// <summary>
        /// Calculates golden ratio compliance for text structure.
        /// </summary>
        /// <param name="particles">The particles to analyze.</param>
        /// <returns>The golden ratio compliance (0-1).</returns>
        public double CalculateGoldenRatioCompliance(List<IInformationParticle> particles)
        {
            if (particles.Count < 2) return 0.0;

            double totalCompliance = 0.0;
            int complianceCount = 0;

            // Analyze different structural divisions
            var divisions = new List<Func<List<IInformationParticle>, double>>
            {
                AnalyzeIntroductionBodyConclusion,
                AnalyzeBeginningMiddleEnd,
                AnalyzeParagraphStructure,
                AnalyzeSentenceStructure,
                AnalyzeSyllableDistribution
            };

            foreach (var division in divisions)
            {
                try
                {
                    double compliance = division(particles);
                    totalCompliance += compliance;
                    complianceCount++;
                }
                catch (Exception ex)
                {
                    Logger.Log($"Error in golden ratio analysis: {ex.Message}");
                }
            }

            return complianceCount > 0 ? totalCompliance / complianceCount : 0.0;
        }

        /// <summary>
        /// Analyzes introduction-body-conclusion structure for golden ratio compliance.
        /// </summary>
        /// <param name="particles">The particles to analyze.</param>
        /// <returns>The golden ratio compliance (0-1).</returns>
        private double AnalyzeIntroductionBodyConclusion(List<IInformationParticle> particles)
        {
            if (particles.Count < 3) return 0.0;

            int third = particles.Count / 3;
            var introduction = particles.Take(third).ToList();
            var body = particles.Skip(third).Take(third).ToList();
            var conclusion = particles.Skip(2 * third).ToList();

            // Check if introduction:body follows golden ratio
            double introBodyRatio = (double)introduction.Count / body.Count;
            double introBodyCompliance = CalculateGoldenRatioConformance(introBodyRatio);

            // Check if body:conclusion follows golden ratio
            double bodyConclusionRatio = (double)body.Count / Math.Max(1, conclusion.Count);
            double bodyConclusionCompliance = CalculateGoldenRatioConformance(bodyConclusionRatio);

            return (introBodyCompliance + bodyConclusionCompliance) / 2.0;
        }

        /// <summary>
        /// Analyzes beginning-middle-end structure for golden ratio compliance.
        /// </summary>
        /// <param name="particles">The particles to analyze.</param>
        /// <returns>The golden ratio compliance (0-1).</returns>
        private double AnalyzeBeginningMiddleEnd(List<IInformationParticle> particles)
        {
            if (particles.Count < 3) return 0.0;

            // Find natural break points based on content
            int beginningEnd = FindNaturalBreakPoint(particles, 0.3);
            int middleEnd = FindNaturalBreakPoint(particles, 0.7);

            var beginning = particles.Take(beginningEnd).ToList();
            var middle = particles.Skip(beginningEnd).Take(middleEnd - beginningEnd).ToList();
            var end = particles.Skip(middleEnd).ToList();

            if (beginning.Count == 0 || middle.Count == 0 || end.Count == 0) return 0.0;

            // Calculate ratios
            double beginningMiddleRatio = (double)beginning.Count / middle.Count;
            double middleEndRatio = (double)middle.Count / end.Count;

            double beginningMiddleCompliance = CalculateGoldenRatioConformance(beginningMiddleRatio);
            double middleEndCompliance = CalculateGoldenRatioConformance(middleEndRatio);

            return (beginningMiddleCompliance + middleEndCompliance) / 2.0;
        }

        /// <summary>
        /// Analyzes paragraph structure for golden ratio compliance.
        /// </summary>
        /// <param name="particles">The particles to analyze.</param>
        /// <returns>The golden ratio compliance (0-1).</returns>
        private double AnalyzeParagraphStructure(List<IInformationParticle> particles)
        {
            // Group particles into paragraphs (simplified)
            var paragraphs = GroupIntoParagraphs(particles);
            if (paragraphs.Count < 2) return 0.0;

            double totalCompliance = 0.0;
            int complianceCount = 0;

            for (int i = 0; i < paragraphs.Count - 1; i++)
            {
                double ratio = (double)paragraphs[i].Count / paragraphs[i + 1].Count;
                double compliance = CalculateGoldenRatioConformance(ratio);
                totalCompliance += compliance;
                complianceCount++;
            }

            return complianceCount > 0 ? totalCompliance / complianceCount : 0.0;
        }

        /// <summary>
        /// Analyzes sentence structure for golden ratio compliance.
        /// </summary>
        /// <param name="particles">The particles to analyze.</param>
        /// <returns>The golden ratio compliance (0-1).</returns>
        private double AnalyzeSentenceStructure(List<IInformationParticle> particles)
        {
            // Group particles into sentences (simplified)
            var sentences = GroupIntoSentences(particles);
            if (sentences.Count < 2) return 0.0;

            double totalCompliance = 0.0;
            int complianceCount = 0;

            for (int i = 0; i < sentences.Count - 1; i++)
            {
                double ratio = (double)sentences[i].Count / sentences[i + 1].Count;
                double compliance = CalculateGoldenRatioConformance(ratio);
                totalCompliance += compliance;
                complianceCount++;
            }

            return complianceCount > 0 ? totalCompliance / complianceCount : 0.0;
        }

        /// <summary>
        /// Analyzes syllable distribution for golden ratio compliance.
        /// </summary>
        /// <param name="particles">The particles to analyze.</param>
        /// <returns>The golden ratio compliance (0-1).</returns>
        private double AnalyzeSyllableDistribution(List<IInformationParticle> particles)
        {
            var syllableCounts = particles.Select(p => CountSyllables(p.RawValue)).ToList();
            if (syllableCounts.Count < 2) return 0.0;

            double totalCompliance = 0.0;
            int complianceCount = 0;

            for (int i = 0; i < syllableCounts.Count - 1; i++)
            {
                if (syllableCounts[i] > 0 && syllableCounts[i + 1] > 0)
                {
                    double ratio = (double)syllableCounts[i] / syllableCounts[i + 1];
                    double compliance = CalculateGoldenRatioConformance(ratio);
                    totalCompliance += compliance;
                    complianceCount++;
                }
            }

            return complianceCount > 0 ? totalCompliance / complianceCount : 0.0;
        }

        /// <summary>
        /// Calculates rhythmic harmony between particles.
        /// </summary>
        /// <param name="particles">The particles to analyze.</param>
        /// <returns>The rhythmic harmony (0-1).</returns>
        private double CalculateRhythmicHarmony(List<IInformationParticle> particles)
        {
            if (particles.Count < 2) return 0.0;

            double totalHarmony = 0.0;
            int harmonyCount = 0;

            // Analyze syllable rhythm
            double syllableRhythm = CalculateSyllableRhythm(particles);
            totalHarmony += syllableRhythm;
            harmonyCount++;

            // Analyze stress patterns
            double stressHarmony = CalculateStressHarmony(particles);
            totalHarmony += stressHarmony;
            harmonyCount++;

            // Analyze flow patterns
            double flowHarmony = CalculateFlowHarmony(particles);
            totalHarmony += flowHarmony;
            harmonyCount++;

            return harmonyCount > 0 ? totalHarmony / harmonyCount : 0.0;
        }

        /// <summary>
        /// Calculates semantic harmony between particles.
        /// </summary>
        /// <param name="particles">The particles to analyze.</param>
        /// <returns>The semantic harmony (0-1).</returns>
        private double CalculateSemanticHarmony(List<IInformationParticle> particles)
        {
            if (particles.Count < 2) return 0.0;

            double totalHarmony = 0.0;
            int harmonyCount = 0;

            // Analyze topic consistency
            double topicConsistency = CalculateTopicConsistency(particles);
            totalHarmony += topicConsistency;
            harmonyCount++;

            // Analyze semantic coherence
            double semanticCoherence = CalculateSemanticCoherence(particles);
            totalHarmony += semanticCoherence;
            harmonyCount++;

            // Analyze conceptual flow
            double conceptualFlow = CalculateConceptualFlow(particles);
            totalHarmony += conceptualFlow;
            harmonyCount++;

            return harmonyCount > 0 ? totalHarmony / harmonyCount : 0.0;
        }

        /// <summary>
        /// Calculates energy harmony between particles.
        /// </summary>
        /// <param name="particles">The particles to analyze.</param>
        /// <returns>The energy harmony (0-1).</returns>
        private double CalculateEnergyHarmony(List<IInformationParticle> particles)
        {
            if (particles.Count < 2) return 0.0;

            var energies = particles.Select(p => p.TotalEnergy.Magnitude).ToList();
            
            // Calculate energy variance (lower variance = higher harmony)
            double meanEnergy = energies.Average();
            double energyVariance = energies.Average(e => Math.Pow(e - meanEnergy, 2));
            double varianceHarmony = 1.0 / (1.0 + energyVariance);

            // Calculate energy progression harmony
            double progressionHarmony = CalculateEnergyProgressionHarmony(energies);

            // Calculate energy balance
            double balanceHarmony = CalculateEnergyBalance(energies);

            return (varianceHarmony + progressionHarmony + balanceHarmony) / 3.0;
        }

        /// <summary>
        /// Calculates cultural harmony between particles.
        /// </summary>
        /// <param name="particles">The particles to analyze.</param>
        /// <returns>The cultural harmony (0-1).</returns>
        private double CalculateCulturalHarmony(List<IInformationParticle> particles)
        {
            if (particles.Count < 2) return 0.0;

            // Group by culture
            var cultureGroups = particles.GroupBy(p => p.Culture.Name).ToList();
            
            // Cultural consistency
            double culturalConsistency = cultureGroups.Count == 1 ? 1.0 : 1.0 / cultureGroups.Count;

            // Cultural appropriateness
            double culturalAppropriateness = CalculateCulturalAppropriateness(particles);

            // Cultural integration
            double culturalIntegration = CalculateCulturalIntegration(particles);

            return (culturalConsistency + culturalAppropriateness + culturalIntegration) / 3.0;
        }

        /// <summary>
        /// Calculates how well a ratio conforms to the golden ratio.
        /// </summary>
        /// <param name="ratio">The ratio to test.</param>
        /// <returns>The conformance score (0-1).</returns>
        private double CalculateGoldenRatioConformance(double ratio)
        {
            if (ratio <= 0) return 0.0;

            double deviation = Math.Abs(ratio - GOLDEN_RATIO);
            double relativeDeviation = deviation / GOLDEN_RATIO;

            if (relativeDeviation <= GOLDEN_TOLERANCE)
            {
                return 1.0 - (relativeDeviation / GOLDEN_TOLERANCE);
            }

            return Math.Max(0.0, 1.0 - relativeDeviation);
        }

        /// <summary>
        /// Finds a natural break point in the particle sequence.
        /// </summary>
        /// <param name="particles">The particles to analyze.</param>
        /// <param name="targetPosition">The target position (0-1).</param>
        /// <returns>The index of the break point.</returns>
        private int FindNaturalBreakPoint(List<IInformationParticle> particles, double targetPosition)
        {
            int targetIndex = (int)(particles.Count * targetPosition);
            int searchRadius = Math.Max(1, particles.Count / 10);

            int bestBreakPoint = targetIndex;
            double bestScore = 0.0;

            for (int i = Math.Max(0, targetIndex - searchRadius); 
                 i <= Math.Min(particles.Count - 1, targetIndex + searchRadius); 
                 i++)
            {
                double score = CalculateBreakPointScore(particles, i);
                if (score > bestScore)
                {
                    bestScore = score;
                    bestBreakPoint = i;
                }
            }

            return bestBreakPoint;
        }

        /// <summary>
        /// Calculates the score for a potential break point.
        /// </summary>
        /// <param name="particles">The particles to analyze.</param>
        /// <param name="index">The break point index.</param>
        /// <returns>The break point score.</returns>
        private double CalculateBreakPointScore(List<IInformationParticle> particles, int index)
        {
            if (index <= 0 || index >= particles.Count - 1) return 0.0;

            double score = 0.0;

            // Check for punctuation break
            if (particles[index].RawValue.EndsWith(".") || 
                particles[index].RawValue.EndsWith("!") || 
                particles[index].RawValue.EndsWith("?"))
            {
                score += 0.5;
            }

            // Check for topic change
            if (index > 0 && index < particles.Count - 1)
            {
                double semanticDistance = CalculateSemanticDistance(particles[index - 1], particles[index + 1]);
                score += semanticDistance * 0.3;
            }

            // Check for energy change
            if (index > 0 && index < particles.Count - 1)
            {
                double energyChange = Math.Abs(particles[index].TotalEnergy.Magnitude - particles[index - 1].TotalEnergy.Magnitude);
                score += Math.Min(0.2, energyChange * 0.1);
            }

            return score;
        }

        /// <summary>
        /// Groups particles into paragraphs.
        /// </summary>
        /// <param name="particles">The particles to group.</param>
        /// <returns>A list of paragraphs.</returns>
        private List<List<IInformationParticle>> GroupIntoParagraphs(List<IInformationParticle> particles)
        {
            var paragraphs = new List<List<IInformationParticle>>();
            var currentParagraph = new List<IInformationParticle>();

            foreach (var particle in particles)
            {
                currentParagraph.Add(particle);

                // Check for paragraph break
                if (particle.RawValue.EndsWith("\n\n") || 
                    (particle.RawValue.EndsWith(".") && currentParagraph.Count > 5))
                {
                    paragraphs.Add(currentParagraph);
                    currentParagraph = new List<IInformationParticle>();
                }
            }

            if (currentParagraph.Count > 0)
            {
                paragraphs.Add(currentParagraph);
            }

            return paragraphs;
        }

        /// <summary>
        /// Groups particles into sentences.
        /// </summary>
        /// <param name="particles">The particles to group.</param>
        /// <returns>A list of sentences.</returns>
        private List<List<IInformationParticle>> GroupIntoSentences(List<IInformationParticle> particles)
        {
            var sentences = new List<List<IInformationParticle>>();
            var currentSentence = new List<IInformationParticle>();

            foreach (var particle in particles)
            {
                currentSentence.Add(particle);

                // Check for sentence end
                if (particle.RawValue.EndsWith(".") || 
                    particle.RawValue.EndsWith("!") || 
                    particle.RawValue.EndsWith("?"))
                {
                    sentences.Add(currentSentence);
                    currentSentence = new List<IInformationParticle>();
                }
            }

            if (currentSentence.Count > 0)
            {
                sentences.Add(currentSentence);
            }

            return sentences;
        }

        /// <summary>
        /// Counts syllables in a word.
        /// </summary>
        /// <param name="word">The word to analyze.</param>
        /// <returns>The syllable count.</returns>
        private int CountSyllables(string word)
        {
            if (string.IsNullOrEmpty(word)) return 0;

            word = word.ToLower();
            int syllableCount = 0;
            bool previousWasVowel = false;
            string vowels = "aeiouy";

            foreach (char c in word)
            {
                bool isVowel = vowels.Contains(c);
                if (isVowel && !previousWasVowel)
                {
                    syllableCount++;
                }
                previousWasVowel = isVowel;
            }

            // Adjust for silent e
            if (word.EndsWith("e") && syllableCount > 1)
            {
                syllableCount--;
            }

            return Math.Max(1, syllableCount);
        }

        /// <summary>
        /// Calculates syllable rhythm harmony.
        /// </summary>
        /// <param name="particles">The particles to analyze.</param>
        /// <returns>The syllable rhythm harmony (0-1).</returns>
        private double CalculateSyllableRhythm(List<IInformationParticle> particles)
        {
            var syllableCounts = particles.Select(p => CountSyllables(p.RawValue)).ToList();
            if (syllableCounts.Count < 2) return 0.0;

            // Calculate rhythm patterns
            double rhythmScore = 0.0;
            int patternCount = 0;

            for (int i = 1; i < syllableCounts.Count; i++)
            {
                // Check for alternating patterns
                if (i > 1 && syllableCounts[i] == syllableCounts[i - 2])
                {
                    rhythmScore += 0.3;
                    patternCount++;
                }

                // Check for progression patterns
                if (syllableCounts[i] == syllableCounts[i - 1] + 1 ||
                    syllableCounts[i] == syllableCounts[i - 1] - 1)
                {
                    rhythmScore += 0.2;
                    patternCount++;
                }
            }

            return patternCount > 0 ? rhythmScore / patternCount : 0.0;
        }

        /// <summary>
        /// Calculates stress harmony between particles.
        /// </summary>
        /// <param name="particles">The particles to analyze.</param>
        /// <returns>The stress harmony (0-1).</returns>
        private double CalculateStressHarmony(List<IInformationParticle> particles)
        {
            double totalStressHarmony = 0.0;
            int stressCount = 0;

            for (int i = 0; i < particles.Count - 1; i++)
            {
                double stress1 = CalculateWordStress(particles[i].RawValue);
                double stress2 = CalculateWordStress(particles[i + 1].RawValue);

                // Complementary stress patterns
                if ((stress1 > 0.5 && stress2 < 0.5) || (stress1 < 0.5 && stress2 > 0.5))
                {
                    totalStressHarmony += 0.8;
                }
                // Similar stress patterns
                else if (Math.Abs(stress1 - stress2) < 0.2)
                {
                    totalStressHarmony += 0.6;
                }
                else
                {
                    totalStressHarmony += 0.3;
                }

                stressCount++;
            }

            return stressCount > 0 ? totalStressHarmony / stressCount : 0.0;
        }

        /// <summary>
        /// Calculates flow harmony between particles.
        /// </summary>
        /// <param name="particles">The particles to analyze.</param>
        /// <returns>The flow harmony (0-1).</returns>
        private double CalculateFlowHarmony(List<IInformationParticle> particles)
        {
            double totalFlow = 0.0;
            int flowCount = 0;

            for (int i = 0; i < particles.Count - 1; i++)
            {
                // Calculate transition smoothness
                double transitionScore = CalculateTransitionSmoothness(particles[i], particles[i + 1]);
                totalFlow += transitionScore;
                flowCount++;
            }

            return flowCount > 0 ? totalFlow / flowCount : 0.0;
        }

        /// <summary>
        /// Calculates topic consistency between particles.
        /// </summary>
        /// <param name="particles">The particles to analyze.</param>
        /// <returns>The topic consistency (0-1).</returns>
        private double CalculateTopicConsistency(List<IInformationParticle> particles)
        {
            if (particles.Count < 2) return 0.0;

            // Extract key topics from particles
            var topics = ExtractTopics(particles);
            if (topics.Count == 0) return 0.0;

            // Calculate topic consistency
            double consistency = 0.0;
            int consistencyCount = 0;

            for (int i = 0; i < particles.Count - 1; i++)
            {
                var topics1 = ExtractTopics(new List<IInformationParticle> { particles[i] });
                var topics2 = ExtractTopics(new List<IInformationParticle> { particles[i + 1] });

                double topicOverlap = CalculateTopicOverlap(topics1, topics2);
                consistency += topicOverlap;
                consistencyCount++;
            }

            return consistencyCount > 0 ? consistency / consistencyCount : 0.0;
        }

        /// <summary>
        /// Calculates semantic coherence between particles.
        /// </summary>
        /// <param name="particles">The particles to analyze.</param>
        /// <returns>The semantic coherence (0-1).</returns>
        private double CalculateSemanticCoherence(List<IInformationParticle> particles)
        {
            if (particles.Count < 2) return 0.0;

            double totalCoherence = 0.0;
            int coherenceCount = 0;

            for (int i = 0; i < particles.Count - 1; i++)
            {
                double coherence = CalculateSemanticDistance(particles[i], particles[i + 1]);
                totalCoherence += (1.0 - coherence); // Lower distance = higher coherence
                coherenceCount++;
            }

            return coherenceCount > 0 ? totalCoherence / coherenceCount : 0.0;
        }

        /// <summary>
        /// Calculates conceptual flow between particles.
        /// </summary>
        /// <param name="particles">The particles to analyze.</param>
        /// <returns>The conceptual flow (0-1).</returns>
        private double CalculateConceptualFlow(List<IInformationParticle> particles)
        {
            if (particles.Count < 3) return 0.0;

            double totalFlow = 0.0;
            int flowCount = 0;

            for (int i = 1; i < particles.Count - 1; i++)
            {
                // Check if particle fits conceptually between neighbors
                double beforeDistance = CalculateSemanticDistance(particles[i - 1], particles[i]);
                double afterDistance = CalculateSemanticDistance(particles[i], particles[i + 1]);
                double skipDistance = CalculateSemanticDistance(particles[i - 1], particles[i + 1]);

                // Good flow if particle bridges the gap
                double flowScore = (beforeDistance + afterDistance) / (skipDistance + 0.001);
                totalFlow += Math.Min(1.0, flowScore);
                flowCount++;
            }

            return flowCount > 0 ? totalFlow / flowCount : 0.0;
        }

        /// <summary>
        /// Calculates energy progression harmony.
        /// </summary>
        /// <param name="energies">The energy values to analyze.</param>
        /// <returns>The energy progression harmony (0-1).</returns>
        private double CalculateEnergyProgressionHarmony(List<double> energies)
        {
            if (energies.Count < 2) return 0.0;

            double totalProgression = 0.0;
            int progressionCount = 0;

            for (int i = 1; i < energies.Count; i++)
            {
                // Check for smooth energy transitions
                double energyChange = Math.Abs(energies[i] - energies[i - 1]);
                double maxEnergy = energies.Max();
                
                if (maxEnergy > 0)
                {
                    double normalizedChange = energyChange / maxEnergy;
                    double progressionScore = Math.Max(0.0, 1.0 - normalizedChange);
                    totalProgression += progressionScore;
                    progressionCount++;
                }
            }

            return progressionCount > 0 ? totalProgression / progressionCount : 0.0;
        }

        /// <summary>
        /// Calculates energy balance.
        /// </summary>
        /// <param name="energies">The energy values to analyze.</param>
        /// <returns>The energy balance (0-1).</returns>
        private double CalculateEnergyBalance(List<double> energies)
        {
            if (energies.Count == 0) return 0.0;

            double meanEnergy = energies.Average();
            double positiveEnergy = energies.Where(e => e > meanEnergy).Sum();
            double negativeEnergy = energies.Where(e => e < meanEnergy).Sum();

            double totalEnergy = Math.Abs(positiveEnergy) + Math.Abs(negativeEnergy);
            
            if (totalEnergy == 0) return 1.0;

            double balance = 1.0 - Math.Abs(positiveEnergy + negativeEnergy) / totalEnergy;
            return Math.Max(0.0, balance);
        }

        /// <summary>
        /// Calculates cultural appropriateness.
        /// </summary>
        /// <param name="particles">The particles to analyze.</param>
        /// <returns>The cultural appropriateness (0-1).</returns>
        private double CalculateCulturalAppropriateness(List<IInformationParticle> particles)
        {
            double totalAppropriateness = 0.0;
            int appropriatenessCount = 0;

            foreach (var particle in particles)
            {
                // Check if particle is culturally appropriate
                double appropriateness = CalculateParticleCulturalAppropriateness(particle);
                totalAppropriateness += appropriateness;
                appropriatenessCount++;
            }

            return appropriatenessCount > 0 ? totalAppropriateness / appropriatenessCount : 0.0;
        }

        /// <summary>
        /// Calculates cultural integration.
        /// </summary>
        /// <param name="particles">The particles to analyze.</param>
        /// <returns>The cultural integration (0-1).</returns>
        private double CalculateCulturalIntegration(List<IInformationParticle> particles)
        {
            var cultureGroups = particles.GroupBy(p => p.Culture.Name).ToList();
            
            if (cultureGroups.Count <= 1) return 1.0;

            double totalIntegration = 0.0;
            int integrationCount = 0;

            // Calculate integration between different cultures
            for (int i = 0; i < cultureGroups.Count - 1; i++)
            {
                for (int j = i + 1; j < cultureGroups.Count; j++)
                {
                    double integration = CalculateCulturalGroupIntegration(
                        cultureGroups[i].ToList(), 
                        cultureGroups[j].ToList());
                    totalIntegration += integration;
                    integrationCount++;
                }
            }

            return integrationCount > 0 ? totalIntegration / integrationCount : 0.0;
        }

        /// <summary>
        /// Calculates word stress.
        /// </summary>
        /// <param name="word">The word to analyze.</param>
        /// <returns>The stress score (0-1).</returns>
        private double CalculateWordStress(string word)
        {
            if (string.IsNullOrEmpty(word)) return 0.0;

            // Simple stress calculation based on capitalization and length
            double stress = 0.0;

            // Capitalization indicates stress
            if (char.IsUpper(word[0])) stress += 0.3;

            // Word length affects stress
            if (word.Length > 6) stress += 0.2;
            else if (word.Length > 3) stress += 0.1;

            // Punctuation indicates stress
            if (word.EndsWith("!")) stress += 0.4;
            else if (word.EndsWith("?")) stress += 0.3;
            else if (word.EndsWith(".")) stress += 0.2;

            return Math.Min(1.0, stress);
        }

        /// <summary>
        /// Calculates transition smoothness between two particles.
        /// </summary>
        /// <param name="particle1">The first particle.</param>
        /// <param name="particle2">The second particle.</param>
        /// <returns>The transition smoothness (0-1).</returns>
        private double CalculateTransitionSmoothness(IInformationParticle particle1, IInformationParticle particle2)
        {
            // Semantic transition
            double semanticTransition = 1.0 - CalculateSemanticDistance(particle1, particle2);
            
            // Type transition
            double typeTransition = particle1.Type == particle2.Type ? 0.8 : 0.4;
            
            // Energy transition
            double energyDifference = Math.Abs(particle1.TotalEnergy.Magnitude - particle2.TotalEnergy.Magnitude);
            double maxEnergy = Math.Max(particle1.TotalEnergy.Magnitude, particle2.TotalEnergy.Magnitude);
            double energyTransition = maxEnergy > 0 ? 1.0 - (energyDifference / maxEnergy) : 1.0;

            return (semanticTransition * 0.5) + (typeTransition * 0.3) + (energyTransition * 0.2);
        }

        /// <summary>
        /// Extracts topics from particles.
        /// </summary>
        /// <param name="particles">The particles to analyze.</param>
        /// <returns>A list of topics.</returns>
        private List<string> ExtractTopics(List<IInformationParticle> particles)
        {
            var topics = new List<string>();
            
            foreach (var particle in particles)
            {
                // Simple topic extraction based on keywords
                string[] keywords = ExtractKeywords(particle.RawValue);
                topics.AddRange(keywords);
            }

            return topics.Distinct().ToList();
        }

        /// <summary>
        /// Extracts keywords from a text.
        /// </summary>
        /// <param name="text">The text to analyze.</param>
        /// <returns>A list of keywords.</returns>
        private string[] ExtractKeywords(string text)
        {
            if (string.IsNullOrEmpty(text)) return new string[0];

            // Simple keyword extraction
            var words = text.Split(new[] { ' ', '\t', '\n', '\r', '.', ',', ';', ':', '!', '?', '"', "'", '(', ')', '[', ']', '{', '}' }, StringSplitOptions.RemoveEmptyEntries);
            
            // Filter out common words
            var stopWords = new HashSet<string> { "the", "a", "an", "and", "or", "but", "in", "on", "at", "to", "for", "of", "with", "by", "is", "are", "was", "were", "be", "been", "have", "has", "had", "do", "does", "did", "will", "would", "could", "should", "may", "might", "must", "can", "this", "that", "these", "those", "i", "you", "he", "she", "it", "we", "they" };
            
            return words.Where(w => w.Length > 2 && !stopWords.Contains(w.ToLower())).Distinct().ToArray();
        }

        /// <summary>
        /// Calculates topic overlap between two topic lists.
        /// </summary>
        /// <param name="topics1">The first topic list.</param>
        /// <param name="topics2">The second topic list.</param>
        /// <returns>The topic overlap (0-1).</returns>
        private double CalculateTopicOverlap(List<string> topics1, List<string> topics2)
        {
            if (topics1.Count == 0 && topics2.Count == 0) return 1.0;
            if (topics1.Count == 0 || topics2.Count == 0) return 0.0;

            var commonTopics = topics1.Intersect(topics2).ToList();
            double overlap = (double)commonTopics.Count / Math.Max(topics1.Count, topics2.Count);

            return overlap;
        }

        /// <summary>
        /// Calculates semantic distance between two particles.
        /// </summary>
        /// <param name="particle1">The first particle.</param>
        /// <param name="particle2">The second particle.</param>
        /// <returns>The semantic distance.</returns>
        private double CalculateSemanticDistance(IInformationParticle particle1, IInformationParticle particle2)
        {
            // Energy vector distance
            double energyDistance = particle1.TotalEnergy.CalculateDistance(particle2.TotalEnergy);

            // Type distance
            double typeDistance = Math.Abs((int)particle1.Type - (int)particle2.Type) / (double)Enum.GetValues(typeof(ParticleType)).Length;

            // Text similarity
            double textSimilarity = CalculateTextSimilarity(particle1.RawValue, particle2.RawValue);
            double textDistance = 1.0 - textSimilarity;

            return (energyDistance * 0.4) + (typeDistance * 0.3) + (textDistance * 0.3);
        }

        /// <summary>
        /// Calculates text similarity between two strings.
        /// </summary>
        /// <param name="s1">The first string.</param>
        /// <param name="s2">The second string.</param>
        /// <returns>The text similarity (0-1).</returns>
        private double CalculateTextSimilarity(string s1, string s2)
        {
            if (string.IsNullOrEmpty(s1) && string.IsNullOrEmpty(s2)) return 1.0;
            if (string.IsNullOrEmpty(s1) || string.IsNullOrEmpty(s2)) return 0.0;

            // Simple character-based similarity
            var chars1 = s1.ToLower().ToHashSet();
            var chars2 = s2.ToLower().ToHashSet();
            
            var intersection = chars1.Intersect(chars2).ToList();
            var union = chars1.Union(chars2).ToList();

            return union.Count > 0 ? (double)intersection.Count / union.Count : 0.0;
        }

        /// <summary>
        /// Calculates cultural appropriateness for a single particle.
        /// </summary>
        /// <param name="particle">The particle to analyze.</param>
        /// <returns>The cultural appropriateness (0-1).</returns>
        private double CalculateParticleCulturalAppropriateness(IInformationParticle particle)
        {
            // Check if particle is appropriate for its culture
            switch (particle.Culture.TwoLetterISOLanguageName)
            {
                case "ar":
                    return CalculateArabicAppropriateness(particle);
                case "en":
                    return CalculateEnglishAppropriateness(particle);
                case "es":
                    return CalculateSpanishAppropriateness(particle);
                case "fr":
                    return CalculateFrenchAppropriateness(particle);
                default:
                    return 0.8; // Default appropriateness
            }
        }

        /// <summary>
        /// Calculates Arabic appropriateness.
        /// </summary>
        /// <param name="particle">The particle to analyze.</param>
        /// <returns>The Arabic appropriateness (0-1).</returns>
        private double CalculateArabicAppropriateness(IInformationParticle particle)
        {
            string text = particle.RawValue;
            double appropriateness = 0.8; // Base score

            // Check for Arabic characters
            if (text.Any(c => c >= 0x0600 && c <= 0x06FF))
            {
                appropriateness += 0.2;
            }

            // Check for appropriate Arabic structure
            if (text.Contains(" ") && text.Split(' ').Length > 1)
            {
                appropriateness += 0.1;
            }

            return Math.Min(1.0, appropriateness);
        }

        /// <summary>
        /// Calculates English appropriateness.
        /// </summary>
        /// <param name="particle">The particle to analyze.</param>
        /// <returns>The English appropriateness (0-1).</returns>
        private double CalculateEnglishAppropriateness(IInformationParticle particle)
        {
            string text = particle.RawValue;
            double appropriateness = 0.8; // Base score

            // Check for English characters
            if (text.All(c => char.IsLetterOrDigit(c) || char.IsWhiteSpace(c) || ".,!?;:'\"()-".Contains(c)))
            {
                appropriateness += 0.2;
            }

            return Math.Min(1.0, appropriateness);
        }

        /// <summary>
        /// Calculates Spanish appropriateness.
        /// </summary>
        /// <param name="particle">The particle to analyze.</param>
        /// <returns>The Spanish appropriateness (0-1).</returns>
        private double CalculateSpanishAppropriateness(IInformationParticle particle)
        {
            string text = particle.RawValue;
            double appropriateness = 0.8; // Base score

            // Check for Spanish characters
            if (text.Any(c => "ñáéíóúü¿¡".Contains(c)))
            {
                appropriateness += 0.2;
            }

            return Math.Min(1.0, appropriateness);
        }

        /// <summary>
        /// Calculates French appropriateness.
        /// </summary>
        /// <param name="particle">The particle to analyze.</param>
        /// <returns>The French appropriateness (0-1).</returns>
        private double CalculateFrenchAppropriateness(IInformationParticle particle)
        {
            string text = particle.RawValue;
            double appropriateness = 0.8; // Base score

            // Check for French characters
            if (text.Any(c => "àâäéèêëïîôöùûüÿç".Contains(c)))
            {
                appropriateness += 0.2;
            }

            return Math.Min(1.0, appropriateness);
        }

        /// <summary>
        /// Calculates cultural group integration.
        /// </summary>
        /// <param name="group1">The first cultural group.</param>
        /// <param name="group2">The second cultural group.</param>
        /// <returns>The cultural integration (0-1).</returns>
        private double CalculateCulturalGroupIntegration(List<IInformationParticle> group1, List<IInformationParticle> group2)
        {
            if (group1.Count == 0 || group2.Count == 0) return 0.0;

            double totalIntegration = 0.0;
            int integrationCount = 0;

            foreach (var particle1 in group1)
            {
                foreach (var particle2 in group2)
                {
                    double semanticSimilarity = 1.0 - CalculateSemanticDistance(particle1, particle2);
                    totalIntegration += semanticSimilarity;
                    integrationCount++;
                }
            }

            return integrationCount > 0 ? totalIntegration / integrationCount : 0.0;
        }

        /// <summary>
        /// Generates a cache key for a collection of particles.
        /// </summary>
        /// <param name="particles">The particles to generate a key for.</param>
        /// <returns>The cache key.</returns>
        private string GenerateCacheKey(List<IInformationParticle> particles)
        {
            var keyBuilder = new StringBuilder();
            
            foreach (var particle in particles.Take(10)) // Limit to first 10 for performance
            {
                keyBuilder.Append(particle.RawValue.GetHashCode());
                keyBuilder.Append("|");
            }
            
            return keyBuilder.ToString();
        }

        /// <summary>
        /// Gets engine statistics.
        /// </summary>
        /// <returns>A dictionary containing engine statistics.</returns>
        public Dictionary<string, object> GetEngineStatistics()
        {
            lock (_lockObject)
            {
                return new Dictionary<string, object>
                {
                    ["HarmonyCacheSize"] = _harmonyCache.Count,
                    ["GoldenRatio"] = GOLDEN_RATIO,
                    ["GoldenTolerance"] = GOLDEN_TOLERANCE,
                    ["AverageHarmonyScore"] = _harmonyCache.Values.DefaultIfEmpty(0.0).Average()
                };
            }
        }

        /// <summary>
        /// Clears the harmony cache.
        /// </summary>
        public void ClearCache()
        {
            lock (_lockObject)
            {
                _harmonyCache.Clear();
            }
        }
    }
}