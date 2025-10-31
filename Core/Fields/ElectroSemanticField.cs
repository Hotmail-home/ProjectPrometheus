using System.Globalization;
using System.Linq;
using ProjectPrometheus.Core.Interfaces;
using ProjectPrometheus.Core.Particles;

namespace ProjectPrometheus.Core.Fields
{
    /// <summary>
    /// Calculates and manages the electro-semantic field between information particles.
    /// Implements the field theory where particles interact through quantum entanglement.
    /// </summary>
    public class ElectroSemanticField
    {
        private readonly object _lockObject = new object();
        private List<IInformationParticle> _particles;
        private List<AtomicEdge> _edges;
        private IInformationParticle? _semanticBlackHole;
        private double _fieldStability;
        private Dictionary<Guid, double> _particleInfluence;

        public ElectroSemanticField()
        {
            _particles = new List<IInformationParticle>();
            _edges = new List<AtomicEdge>();
            _particleInfluence = new Dictionary<Guid, double>();
            _fieldStability = 0.0;
        }

        /// <summary>
        /// Calculates the electro-semantic field for a collection of particles.
        /// </summary>
        /// <param name="particles">The particles to include in the field calculation.</param>
        public void CalculateField(List<IInformationParticle> particles)
        {
            if (particles == null || particles.Count == 0)
                throw new ArgumentException("Particles list cannot be null or empty", nameof(particles));

            lock (_lockObject)
            {
                try
                {
                    _particles = new List<IInformationParticle>(particles);
                    _edges = new List<AtomicEdge>();
                    _particleInfluence = new Dictionary<Guid, double>();

                    // Calculate quantum entanglement between all particle pairs
                    CalculateQuantumEntanglement();

                    // Find the semantic black hole
                    _semanticBlackHole = FindSemanticBlackHole();

                    // Calculate field stability
                    _fieldStability = CalculateFieldStability();

                    // Calculate particle influence
                    CalculateParticleInfluence();

                    ValidateFieldIntegrity();
                }
                catch (Exception ex)
                {
                    Logger.Log($"Error calculating electro-semantic field: {ex.Message}");
                    throw;
                }
            }
        }

        /// <summary>
        /// Finds the semantic black hole - the particle with highest energy or centrality.
        /// </summary>
        /// <returns>The semantic black hole particle.</returns>
        public IInformationParticle? FindSemanticBlackHole()
        {
            if (_particles.Count == 0) return null;

            lock (_lockObject)
            {
                // Calculate both energy magnitude and betweenness centrality
                var particleScores = new Dictionary<IInformationParticle, double>();

                foreach (var particle in _particles)
                {
                    double energyScore = particle.TotalEnergy.Magnitude;
                    double centralityScore = CalculateBetweennessCentrality(particle);
                    
                    // Weighted combination of energy and centrality
                    double totalScore = (energyScore * 0.6) + (centralityScore * 0.4);
                    particleScores[particle] = totalScore;
                }

                // Return particle with highest score
                return particleScores.OrderByDescending(kvp => kvp.Value).First().Key;
            }
        }

        /// <summary>
        /// Gets the key particles with highest influence in the field.
        /// </summary>
        /// <param name="count">The number of key particles to return.</param>
        /// <returns>A list of key particles sorted by influence.</returns>
        public List<IInformationParticle> GetKeyParticles(int count)
        {
            if (count <= 0) return new List<IInformationParticle>();

            lock (_lockObject)
            {
                return _particles
                    .OrderByDescending(p => GetParticleInfluence(p.Id))
                    .Take(count)
                    .ToList();
            }
        }

        /// <summary>
        /// Calculates the stability score of the field.
        /// </summary>
        /// <returns>The field stability score.</returns>
        public double CalculateStability()
        {
            lock (_lockObject)
            {
                return _fieldStability;
            }
        }

        /// <summary>
        /// Gets the semantic black hole particle.
        /// </summary>
        /// <returns>The semantic black hole particle.</returns>
        public IInformationParticle? GetSemanticBlackHole()
        {
            lock (_lockObject)
            {
                return _semanticBlackHole;
            }
        }

        /// <summary>
        /// Gets all edges in the field.
        /// </summary>
        /// <returns>A list of atomic edges.</returns>
        public List<AtomicEdge> GetEdges()
        {
            lock (_lockObject)
            {
                return new List<AtomicEdge>(_edges);
            }
        }

        /// <summary>
        /// Gets the influence of a specific particle.
        /// </summary>
        /// <param name="particleId">The ID of the particle.</param>
        /// <returns>The influence score.</returns>
        public double GetParticleInfluence(Guid particleId)
        {
            lock (_lockObject)
            {
                return _particleInfluence.GetValueOrDefault(particleId, 0.0);
            }
        }

        /// <summary>
        /// Calculates quantum entanglement between all particle pairs.
        /// </summary>
        private void CalculateQuantumEntanglement()
        {
            for (int i = 0; i < _particles.Count; i++)
            {
                for (int j = i + 1; j < _particles.Count; j++)
                {
                    var particle1 = _particles[i];
                    var particle2 = _particles[j];

                    double entanglement = CalculateEntanglementStrength(particle1, particle2);
                    double distance = CalculateSemanticDistance(particle1, particle2);

                    if (entanglement > 0.1) // Only create edges for significant entanglement
                    {
                        var edge = new AtomicEdge(particle1, particle2, entanglement, distance);
                        _edges.Add(edge);
                    }
                }
            }
        }

        /// <summary>
        /// Calculates the entanglement strength between two particles.
        /// </summary>
        /// <param name="particle1">The first particle.</param>
        /// <param name="particle2">The second particle.</param>
        /// <returns>The entanglement strength (0-1).</returns>
        private double CalculateEntanglementStrength(IInformationParticle particle1, IInformationParticle particle2)
        {
            // Type compatibility entanglement
            double typeEntanglement = CalculateTypeEntanglement(particle1.Type, particle2.Type);

            // Cultural entanglement
            double culturalEntanglement = particle1.Culture.Name == particle2.Culture.Name ? 1.0 : 0.3;

            // Semantic similarity entanglement
            double semanticEntanglement = CalculateSemanticSimilarity(particle1, particle2);

            // Energy resonance entanglement
            double energyEntanglement = CalculateEnergyResonance(particle1.TotalEnergy, particle2.TotalEnergy);

            // Weighted combination
            double totalEntanglement = (typeEntanglement * 0.2) + 
                                     (culturalEntanglement * 0.2) + 
                                     (semanticEntanglement * 0.4) + 
                                     (energyEntanglement * 0.2);

            return Math.Min(1.0, Math.Max(0.0, totalEntanglement));
        }

        /// <summary>
        /// Calculates type-based entanglement between particles.
        /// </summary>
        /// <param name="type1">The first particle type.</param>
        /// <param name="type2">The second particle type.</param>
        /// <returns>The type entanglement strength.</returns>
        private double CalculateTypeEntanglement(ParticleType type1, ParticleType type2)
        {
            // Same type has highest entanglement
            if (type1 == type2) return 0.9;

            // Type compatibility matrix
            var compatibilityMatrix = new Dictionary<(ParticleType, ParticleType), double>
            {
                {(ParticleType.Semantic, ParticleType.Emotive), 0.7},
                {(ParticleType.Emotive, ParticleType.Semantic), 0.7},
                {(ParticleType.Sacred, ParticleType.Semantic), 0.8},
                {(ParticleType.Semantic, ParticleType.Sacred), 0.8},
                {(ParticleType.Numeric, ParticleType.Structural), 0.6},
                {(ParticleType.Structural, ParticleType.Numeric), 0.6},
                {(ParticleType.Symbolic, ParticleType.Emotive), 0.5},
                {(ParticleType.Emotive, ParticleType.Symbolic), 0.5},
                {(ParticleType.Structural, ParticleType.Semantic), 0.4},
                {(ParticleType.Semantic, ParticleType.Structural), 0.4}
            };

            return compatibilityMatrix.GetValueOrDefault((type1, type2), 0.2);
        }

        /// <summary>
        /// Calculates semantic similarity between two particles.
        /// </summary>
        /// <param name="particle1">The first particle.</param>
        /// <param name="particle2">The second particle.</param>
        /// <returns>The semantic similarity (0-1).</returns>
        private double CalculateSemanticSimilarity(IInformationParticle particle1, IInformationParticle particle2)
        {
            // Simple string similarity for now - can be enhanced with NLP
            string text1 = particle1.RawValue.ToLower();
            string text2 = particle2.RawValue.ToLower();

            // Levenshtein distance
            int distance = CalculateLevenshteinDistance(text1, text2);
            int maxLength = Math.Max(text1.Length, text2.Length);
            
            if (maxLength == 0) return 1.0;
            
            double similarity = 1.0 - ((double)distance / maxLength);
            
            // Check for common substrings
            double commonSubstringScore = CalculateCommonSubstringScore(text1, text2);
            
            return (similarity * 0.7) + (commonSubstringScore * 0.3);
        }

        /// <summary>
        /// Calculates energy resonance between two energy vectors.
        /// </summary>
        /// <param name="energy1">The first energy vector.</param>
        /// <param name="energy2">The second energy vector.</param>
        /// <returns>The energy resonance (0-1).</returns>
        private double CalculateEnergyResonance(EnergyVector energy1, EnergyVector energy2)
        {
            // Normalize both vectors
            var normalized1 = new EnergyVector(energy1.SemanticEnergy, energy1.PhoneticEnergy, energy1.PatternEnergy);
            var normalized2 = new EnergyVector(energy2.SemanticEnergy, energy2.PhoneticEnergy, energy2.PatternEnergy);
            
            normalized1.Normalize();
            normalized2.Normalize();

            // Calculate dot product (cosine similarity)
            double dotProduct = (normalized1.SemanticEnergy * normalized2.SemanticEnergy) +
                               (normalized1.PhoneticEnergy * normalized2.PhoneticEnergy) +
                               (normalized1.PatternEnergy * normalized2.PatternEnergy);

            return Math.Max(0.0, dotProduct);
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
            double typeDistance = Math.Abs((int)particle1.Type - (int)particle2.Type);

            // Cultural distance
            double culturalDistance = particle1.Culture.Name == particle2.Culture.Name ? 0.0 : 1.0;

            // Combined distance
            return (energyDistance * 0.5) + (typeDistance * 0.3) + (culturalDistance * 0.2);
        }

        /// <summary>
        /// Calculates betweenness centrality for a particle.
        /// </summary>
        /// <param name="particle">The particle to analyze.</param>
        /// <returns>The betweenness centrality score.</returns>
        private double CalculateBetweennessCentrality(IInformationParticle particle)
        {
            if (_edges.Count == 0) return 0.0;

            int pathsThroughParticle = 0;
            int totalPaths = 0;

            // Count shortest paths that go through this particle
            for (int i = 0; i < _particles.Count; i++)
            {
                for (int j = i + 1; j < _particles.Count; j++)
                {
                    var startParticle = _particles[i];
                    var endParticle = _particles[j];

                    if (startParticle == particle || endParticle == particle) continue;

                    var path = FindShortestPath(startParticle, endParticle);
                    totalPaths++;

                    if (path != null && path.Contains(particle))
                    {
                        pathsThroughParticle++;
                    }
                }
            }

            return totalPaths > 0 ? (double)pathsThroughParticle / totalPaths : 0.0;
        }

        /// <summary>
        /// Finds the shortest path between two particles using Dijkstra's algorithm.
        /// </summary>
        /// <param name="start">The starting particle.</param>
        /// <param name="end">The ending particle.</param>
        /// <returns>The shortest path as a list of particles.</returns>
        private List<IInformationParticle>? FindShortestPath(IInformationParticle start, IInformationParticle end)
        {
            var distances = new Dictionary<IInformationParticle, double>();
            var previous = new Dictionary<IInformationParticle, IInformationParticle?>();
            var unvisited = new HashSet<IInformationParticle>(_particles);

            // Initialize distances
            foreach (var particle in _particles)
            {
                distances[particle] = particle == start ? 0.0 : double.MaxValue;
                previous[particle] = null;
            }

            while (unvisited.Count > 0)
            {
                // Find unvisited particle with minimum distance
                var current = unvisited.OrderBy(p => distances[p]).First();
                unvisited.Remove(current);

                if (current == end) break;

                // Update distances to neighbors
                var neighbors = GetNeighbors(current);
                foreach (var neighbor in neighbors)
                {
                    if (!unvisited.Contains(neighbor)) continue;

                    var edge = _edges.FirstOrDefault(e => 
                        (e.Source == current && e.Target == neighbor) ||
                        (e.Source == neighbor && e.Target == current));

                    if (edge != null)
                    {
                        double altDistance = distances[current] + edge.Distance;
                        if (altDistance < distances[neighbor])
                        {
                            distances[neighbor] = altDistance;
                            previous[neighbor] = current;
                        }
                    }
                }
            }

            // Reconstruct path
            var path = new List<IInformationParticle>();
            var currentParticle = end;

            while (currentParticle != null)
            {
                path.Insert(0, currentParticle);
                currentParticle = previous[currentParticle];
            }

            return path.Count > 1 && path[0] == start ? path : null;
        }

        /// <summary>
        /// Gets the neighbors of a particle in the field.
        /// </summary>
        /// <param name="particle">The particle to get neighbors for.</param>
        /// <returns>A list of neighboring particles.</returns>
        private List<IInformationParticle> GetNeighbors(IInformationParticle particle)
        {
            return _edges
                .Where(e => e.Source == particle || e.Target == particle)
                .Select(e => e.Source == particle ? e.Target : e.Source)
                .ToList();
        }

        /// <summary>
        /// Calculates the overall field stability.
        /// </summary>
        /// <returns>The field stability score.</returns>
        private double CalculateFieldStability()
        {
            if (_edges.Count == 0) return 0.0;

            // Calculate average binding energy
            double averageBindingEnergy = _edges.Average(e => e.BindingEnergy);

            // Calculate connectivity
            double connectivity = (double)_edges.Count / (_particles.Count * (_particles.Count - 1) / 2);

            // Calculate energy distribution variance
            var energies = _particles.Select(p => p.TotalEnergy.Magnitude).ToList();
            double meanEnergy = energies.Average();
            double energyVariance = energies.Average(e => Math.Pow(e - meanEnergy, 2));

            // Normalize and combine
            double stabilityScore = (averageBindingEnergy * 0.4) + 
                                  (connectivity * 0.3) + 
                                  (1.0 / (1.0 + energyVariance) * 0.3);

            return Math.Min(1.0, Math.Max(0.0, stabilityScore));
        }

        /// <summary>
        /// Calculates influence scores for all particles.
        /// </summary>
        private void CalculateParticleInfluence()
        {
            foreach (var particle in _particles)
            {
                double influence = 0.0;

                // Energy contribution
                influence += particle.TotalEnergy.Magnitude * 0.3;

                // Centrality contribution
                influence += CalculateBetweennessCentrality(particle) * 0.4;

                // Connection strength contribution
                var connectedEdges = _edges.Where(e => e.Source == particle || e.Target == particle);
                double connectionStrength = connectedEdges.Sum(e => e.Entanglement);
                influence += connectionStrength * 0.3;

                _particleInfluence[particle.Id] = influence;
            }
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
        /// Calculates common substring score between two strings.
        /// </summary>
        /// <param name="s1">The first string.</param>
        /// <param name="s2">The second string.</param>
        /// <returns>The common substring score.</returns>
        private double CalculateCommonSubstringScore(string s1, string s2)
        {
            int maxLength = 0;
            int[,] lengths = new int[s1.Length + 1, s2.Length + 1];

            for (int i = 1; i <= s1.Length; i++)
            {
                for (int j = 1; j <= s2.Length; j++)
                {
                    if (s1[i - 1] == s2[j - 1])
                    {
                        lengths[i, j] = lengths[i - 1, j - 1] + 1;
                        maxLength = Math.Max(maxLength, lengths[i, j]);
                    }
                }
            }

            int maxPossibleLength = Math.Min(s1.Length, s2.Length);
            return maxPossibleLength > 0 ? (double)maxLength / maxPossibleLength : 0.0;
        }

        /// <summary>
        /// Validates the integrity of the field.
        /// </summary>
        private void ValidateFieldIntegrity()
        {
            if (_particles.Count == 0)
                throw new InvalidOperationException("Field must contain at least one particle");

            if (_semanticBlackHole != null && !_particles.Contains(_semanticBlackHole))
                throw new InvalidOperationException("Semantic black hole must be in the particle list");

            if (_edges.Any(e => !_particles.Contains(e.Source) || !_particles.Contains(e.Target)))
                throw new InvalidOperationException("All edges must connect to valid particles");

            if (_fieldStability < 0 || _fieldStability > 1)
                throw new InvalidOperationException("Field stability must be between 0 and 1");

            if (_particleInfluence.Count != _particles.Count)
                throw new InvalidOperationException("Influence must be calculated for all particles");
        }

        /// <summary>
        /// Gets field statistics.
        /// </summary>
        /// <returns>A dictionary containing field statistics.</returns>
        public Dictionary<string, object> GetFieldStatistics()
        {
            lock (_lockObject)
            {
                return new Dictionary<string, object>
                {
                    ["ParticleCount"] = _particles.Count,
                    ["EdgeCount"] = _edges.Count,
                    ["FieldStability"] = _fieldStability,
                    ["SemanticBlackHoleId"] = _semanticBlackHole?.Id.ToString() ?? "None",
                    ["AverageBindingEnergy"] = _edges.Count > 0 ? _edges.Average(e => e.BindingEnergy) : 0.0,
                    ["AverageEntanglement"] = _edges.Count > 0 ? _edges.Average(e => e.Entanglement) : 0.0,
                    ["ParticleTypeDistribution"] = _particles.GroupBy(p => p.Type)
                        .ToDictionary(g => g.Key.ToString(), g => g.Count()),
                    ["CulturalDistribution"] = _particles.GroupBy(p => p.Culture.Name)
                        .ToDictionary(g => g.Key, g => g.Count())
                };
            }
        }

        /// <summary>
        /// Clears the field.
        /// </summary>
        public void ClearField()
        {
            lock (_lockObject)
            {
                _particles.Clear();
                _edges.Clear();
                _semanticBlackHole = null;
                _fieldStability = 0.0;
                _particleInfluence.Clear();
            }
        }
    }
}