using System.Globalization;
using System.Linq;
using ProjectPrometheus.Core.Interfaces;
using ProjectPrometheus.Core.Particles;

namespace ProjectPrometheus.Core.Fields
{
    /// <summary>
    /// Implements relativistic effects in the information field, handling time dilation,
    /// length contraction, and mass-energy equivalence for information particles.
    /// </summary>
    public class RelativityEngine
    {
        private const double SPEED_OF_LIGHT = 299792458.0; // m/s (information analog)
        private const double PLANCK_CONSTANT = 6.62607015e-34; // J⋅s (information analog)
        private const double BOLTZMANN_CONSTANT = 1.380649e-23; // J/K (information analog)

        private readonly object _lockObject = new object();
        private Dictionary<Guid, RelativisticProperties> _particleProperties;
        private double _fieldTemperature;
        private double _fieldVelocity;
        private double _gravitationalFieldStrength;

        public RelativityEngine()
        {
            _particleProperties = new Dictionary<Guid, RelativisticProperties>();
            _fieldTemperature = 300.0; // Room temperature analog
            _fieldVelocity = 0.0;
            _gravitationalFieldStrength = 1.0;
        }

        /// <summary>
        /// Represents relativistic properties of an information particle.
        /// </summary>
        public class RelativisticProperties
        {
            public double RestMass { get; set; }
            public double RelativisticMass { get; set; }
            public double Velocity { get; set; }
            public double TimeDilationFactor { get; set; }
            public double LengthContractionFactor { get; set; }
            public double KineticEnergy { get; set; }
            public double PotentialEnergy { get; set; }
            public double TotalEnergy { get; set; }
            public double Momentum { get; set; }
            public double Frequency { get; set; }
            public double Wavelength { get; set; }
            public double Temperature { get; set; }
            public double Entropy { get; set; }

            public void ValidateIntegrity()
            {
                if (RestMass < 0) throw new InvalidOperationException("Rest mass cannot be negative");
                if (RelativisticMass < 0) throw new InvalidOperationException("Relativistic mass cannot be negative");
                if (Math.Abs(Velocity) >= SPEED_OF_LIGHT) throw new InvalidOperationException("Velocity cannot exceed speed of light");
                if (TimeDilationFactor < 1) throw new InvalidOperationException("Time dilation factor must be >= 1");
                if (LengthContractionFactor <= 0 || LengthContractionFactor > 1) throw new InvalidOperationException("Length contraction factor must be between 0 and 1");
                if (KineticEnergy < 0) throw new InvalidOperationException("Kinetic energy cannot be negative");
                if (Frequency < 0) throw new InvalidOperationException("Frequency cannot be negative");
                if (Wavelength <= 0) throw new InvalidOperationException("Wavelength must be positive");
                if (Temperature < 0) throw new InvalidOperationException("Temperature cannot be negative");
                if (Entropy < 0) throw new InvalidOperationException("Entropy cannot be negative");
            }
        }

        /// <summary>
        /// Applies relativistic transformations to a collection of particles.
        /// </summary>
        /// <param name="particles">The particles to transform.</param>
        /// <param name="fieldVelocity">The velocity of the reference frame.</param>
        /// <param name="gravitationalField">The gravitational field strength.</param>
        public void ApplyRelativisticTransformations(List<IInformationParticle> particles, double fieldVelocity = 0.0, double gravitationalField = 1.0)
        {
            if (particles == null || particles.Count == 0)
                throw new ArgumentException("Particles list cannot be null or empty", nameof(particles));

            lock (_lockObject)
            {
                try
                {
                    _fieldVelocity = Math.Max(-SPEED_OF_LIGHT * 0.99, Math.Min(SPEED_OF_LIGHT * 0.99, fieldVelocity));
                    _gravitationalFieldStrength = Math.Max(0.1, gravitationalField);

                    foreach (var particle in particles)
                    {
                        CalculateRelativisticProperties(particle);
                    }

                    ApplyFieldInteractions(particles);
                    ValidateSystemIntegrity();
                }
                catch (Exception ex)
                {
                    Logger.Log($"Error applying relativistic transformations: {ex.Message}");
                    throw;
                }
            }
        }

        /// <summary>
        /// Calculates relativistic properties for a single particle.
        /// </summary>
        /// <param name="particle">The particle to analyze.</param>
        /// <returns>The relativistic properties of the particle.</returns>
        public RelativisticProperties CalculateParticleProperties(IInformationParticle particle)
        {
            if (particle == null)
                throw new ArgumentNullException(nameof(particle));

            lock (_lockObject)
            {
                CalculateRelativisticProperties(particle);
                return _particleProperties[particle.Id];
            }
        }

        /// <summary>
        /// Calculates the time dilation factor for a given velocity.
        /// </summary>
        /// <param name="velocity">The velocity (m/s).</param>
        /// <returns>The time dilation factor.</returns>
        public double CalculateTimeDilation(double velocity)
        {
            double beta = velocity / SPEED_OF_LIGHT;
            if (Math.Abs(beta) >= 1.0) return double.MaxValue;
            
            return 1.0 / Math.Sqrt(1.0 - beta * beta);
        }

        /// <summary>
        /// Calculates the length contraction factor for a given velocity.
        /// </summary>
        /// <param name="velocity">The velocity (m/s).</param>
        /// <returns>The length contraction factor.</returns>
        public double CalculateLengthContraction(double velocity)
        {
            double beta = velocity / SPEED_OF_LIGHT;
            if (Math.Abs(beta) >= 1.0) return 0.0;
            
            return Math.Sqrt(1.0 - beta * beta);
        }

        /// <summary>
        /// Calculates the relativistic mass of a particle.
        /// </summary>
        /// <param name="restMass">The rest mass of the particle.</param>
        /// <param name="velocity">The velocity of the particle.</param>
        /// <returns>The relativistic mass.</returns>
        public double CalculateRelativisticMass(double restMass, double velocity)
        {
            double timeDilation = CalculateTimeDilation(velocity);
            return restMass * timeDilation;
        }

        /// <summary>
        /// Calculates the de Broglie wavelength of a particle.
        /// </summary>
        /// <param name="momentum">The momentum of the particle.</param>
        /// <returns>The de Broglie wavelength.</returns>
        public double CalculateDeBroglieWavelength(double momentum)
        {
            if (momentum <= 0) return double.MaxValue;
            return PLANCK_CONSTANT / momentum;
        }

        /// <summary>
        /// Calculates the relativistic kinetic energy of a particle.
        /// </summary>
        /// <param name="restMass">The rest mass of the particle.</param>
        /// <param name="velocity">The velocity of the particle.</param>
        /// <returns>The relativistic kinetic energy.</returns>
        public double CalculateRelativisticKineticEnergy(double restMass, double velocity)
        {
            double timeDilation = CalculateTimeDilation(velocity);
            return (timeDilation - 1.0) * restMass * SPEED_OF_LIGHT * SPEED_OF_LIGHT;
        }

        /// <summary>
        /// Gets the field temperature.
        /// </summary>
        /// <returns>The field temperature.</returns>
        public double GetFieldTemperature()
        {
            lock (_lockObject)
            {
                return _fieldTemperature;
            }
        }

        /// <summary>
        /// Sets the field temperature.
        /// </summary>
        /// <param name="temperature">The new field temperature.</param>
        public void SetFieldTemperature(double temperature)
        {
            lock (_lockObject)
            {
                _fieldTemperature = Math.Max(0.0, temperature);
            }
        }

        /// <summary>
        /// Calculates relativistic properties for a particle.
        /// </summary>
        /// <param name="particle">The particle to analyze.</param>
        private void CalculateRelativisticProperties(IInformationParticle particle)
        {
            // Calculate rest mass from energy (E=mc²)
            double restMass = particle.TotalEnergy.Magnitude / (SPEED_OF_LIGHT * SPEED_OF_LIGHT);

            // Calculate particle velocity based on type and properties
            double particleVelocity = CalculateParticleVelocity(particle);

            // Calculate relativistic factors
            double timeDilation = CalculateTimeDilation(particleVelocity);
            double lengthContraction = CalculateLengthContraction(particleVelocity);
            double relativisticMass = CalculateRelativisticMass(restMass, particleVelocity);

            // Calculate energies
            double kineticEnergy = CalculateRelativisticKineticEnergy(restMass, particleVelocity);
            double potentialEnergy = CalculatePotentialEnergy(particle, relativisticMass);
            double totalEnergy = restMass * SPEED_OF_LIGHT * SPEED_OF_LIGHT + kineticEnergy + potentialEnergy;

            // Calculate momentum
            double momentum = relativisticMass * particleVelocity;

            // Calculate wave properties
            double frequency = totalEnergy / PLANCK_CONSTANT;
            double wavelength = CalculateDeBroglieWavelength(momentum);

            // Calculate temperature and entropy
            double particleTemperature = CalculateParticleTemperature(particle);
            double entropy = CalculateParticleEntropy(particle, particleTemperature);

            var properties = new RelativisticProperties
            {
                RestMass = restMass,
                RelativisticMass = relativisticMass,
                Velocity = particleVelocity,
                TimeDilationFactor = timeDilation,
                LengthContractionFactor = lengthContraction,
                KineticEnergy = kineticEnergy,
                PotentialEnergy = potentialEnergy,
                TotalEnergy = totalEnergy,
                Momentum = momentum,
                Frequency = frequency,
                Wavelength = wavelength,
                Temperature = particleTemperature,
                Entropy = entropy
            };

            properties.ValidateIntegrity();
            _particleProperties[particle.Id] = properties;
        }

        /// <summary>
        /// Calculates the velocity of a particle based on its properties.
        /// </summary>
        /// <param name="particle">The particle to analyze.</param>
        /// <returns>The particle velocity.</returns>
        private double CalculateParticleVelocity(IInformationParticle particle)
        {
            // Base velocity depends on particle type
            double baseVelocity = particle.Type switch
            {
                ParticleType.Semantic => SPEED_OF_LIGHT * 0.1,
                ParticleType.Sacred => SPEED_OF_LIGHT * 0.05, // Sacred particles move slower
                ParticleType.Numeric => SPEED_OF_LIGHT * 0.3,
                ParticleType.Symbolic => SPEED_OF_LIGHT * 0.2,
                ParticleType.Structural => SPEED_OF_LIGHT * 0.15,
                ParticleType.Emotive => SPEED_OF_LIGHT * 0.25,
                _ => SPEED_OF_LIGHT * 0.1
            };

            // Energy affects velocity
            double energyFactor = Math.Min(1.0, particle.TotalEnergy.Magnitude / 10.0);

            // Cultural factors affect velocity
            double culturalFactor = particle.Culture.TwoLetterISOLanguageName switch
            {
                "ar" => 1.1, // Arabic has higher information velocity
                "en" => 1.0,
                "zh" => 0.9, // Chinese has different information flow
                _ => 1.0
            };

            // Field velocity affects particle velocity
            double fieldInfluence = _fieldVelocity * 0.1;

            double totalVelocity = baseVelocity * energyFactor * culturalFactor + fieldInfluence;

            // Ensure velocity doesn't exceed speed of light
            return Math.Max(-SPEED_OF_LIGHT * 0.99, Math.Min(SPEED_OF_LIGHT * 0.99, totalVelocity));
        }

        /// <summary>
        /// Calculates the potential energy of a particle in the gravitational field.
        /// </summary>
        /// <param name="particle">The particle.</param>
        /// <param name="relativisticMass">The relativistic mass of the particle.</param>
        /// <returns>The potential energy.</returns>
        private double CalculatePotentialEnergy(IInformationParticle particle, double relativisticMass)
        {
            // Gravitational potential energy
            double gravitationalEnergy = relativisticMass * 9.81 * _gravitationalFieldStrength;

            // Information potential energy based on semantic depth
            double semanticDepth = particle.TotalEnergy.SemanticEnergy;
            double informationPotential = semanticDepth * _gravitationalFieldStrength;

            return gravitationalEnergy + informationPotential;
        }

        /// <summary>
        /// Calculates the temperature of a particle.
        /// </summary>
        /// <param name="particle">The particle to analyze.</param>
        /// <returns>The particle temperature.</returns>
        private double CalculateParticleTemperature(IInformationParticle particle)
        {
            // Base temperature from kinetic energy
            double baseTemperature = _fieldTemperature;

            // Temperature varies by particle type
            double typeTemperature = particle.Type switch
            {
                ParticleType.Semantic => 300.0,
                ParticleType.Sacred => 350.0, // Sacred texts have higher "temperature"
                ParticleType.Numeric => 250.0,
                ParticleType.Symbolic => 320.0,
                ParticleType.Structural => 280.0,
                ParticleType.Emotive => 400.0, // Emotions have highest temperature
                _ => 300.0
            };

            // Energy affects temperature
            double energyTemperature = particle.TotalEnergy.Magnitude * 10.0;

            return (baseTemperature + typeTemperature + energyTemperature) / 3.0;
        }

        /// <summary>
        /// Calculates the entropy of a particle.
        /// </summary>
        /// <param name="particle">The particle to analyze.</param>
        /// <param name="temperature">The particle temperature.</param>
        /// <returns>The particle entropy.</returns>
        private double CalculateParticleEntropy(IInformationParticle particle, double temperature)
        {
            if (temperature <= 0) return 0.0;

            // Information entropy based on complexity
            double complexityEntropy = CalculateInformationEntropy(particle);

            // Thermal entropy
            double thermalEntropy = particle.TotalEnergy.Magnitude / temperature;

            // Cultural entropy
            double culturalEntropy = CalculateCulturalEntropy(particle);

            return complexityEntropy + thermalEntropy + culturalEntropy;
        }

        /// <summary>
        /// Calculates the information entropy of a particle.
        /// </summary>
        /// <param name="particle">The particle to analyze.</param>
        /// <returns>The information entropy.</returns>
        private double CalculateInformationEntropy(IInformationParticle particle)
        {
            // Shannon entropy based on character distribution
            var charGroups = particle.RawValue.GroupBy(c => c).ToList();
            if (charGroups.Count == 0) return 0.0;

            double entropy = 0.0;
            int totalChars = particle.RawValue.Length;

            foreach (var group in charGroups)
            {
                double probability = (double)group.Count() / totalChars;
                entropy -= probability * Math.Log(probability);
            }

            return entropy;
        }

        /// <summary>
        /// Calculates the cultural entropy of a particle.
        /// </summary>
        /// <param name="particle">The particle to analyze.</param>
        /// <returns>The cultural entropy.</returns>
        private double CalculateCulturalEntropy(IInformationParticle particle)
        {
            // Cultural entropy based on language complexity
            return particle.Culture.TwoLetterISOLanguageName switch
            {
                "ar" => 2.5, // Arabic has high entropy
                "en" => 2.0,
                "zh" => 3.0, // Chinese has highest entropy
                "ja" => 2.8,
                "ko" => 2.6,
                "ru" => 2.3,
                "es" => 2.1,
                "fr" => 2.0,
                "de" => 1.9,
                _ => 2.0
            };
        }

        /// <summary>
        /// Applies field interactions between particles.
        /// </summary>
        /// <param name="particles">The particles in the field.</param>
        private void ApplyFieldInteractions(List<IInformationParticle> particles)
        {
            // Apply gravitational interactions
            ApplyGravitationalInteractions(particles);

            // Apply electromagnetic interactions
            ApplyElectromagneticInteractions(particles);

            // Apply quantum mechanical effects
            ApplyQuantumEffects(particles);
        }

        /// <summary>
        /// Applies gravitational interactions between particles.
        /// </summary>
        /// <param name="particles">The particles to interact.</param>
        private void ApplyGravitationalInteractions(List<IInformationParticle> particles)
        {
            for (int i = 0; i < particles.Count; i++)
            {
                for (int j = i + 1; j < particles.Count; j++)
                {
                    var particle1 = particles[i];
                    var particle2 = particles[j];

                    if (_particleProperties.TryGetValue(particle1.Id, out var prop1) &&
                        _particleProperties.TryGetValue(particle2.Id, out var prop2))
                    {
                        // Calculate gravitational force
                        double distance = CalculateSemanticDistance(particle1, particle2);
                        double force = CalculateGravitationalForce(prop1.RelativisticMass, prop2.RelativisticMass, distance);

                        // Apply force to modify velocities
                        double acceleration1 = force / prop1.RelativisticMass;
                        double acceleration2 = force / prop2.RelativisticMass;

                        // Update velocities (simplified)
                        prop1.Velocity += acceleration1 * 0.001; // Small time step
                        prop2.Velocity -= acceleration2 * 0.001;

                        // Recalculate affected properties
                        RecalculateRelativisticProperties(particle1, prop1);
                        RecalculateRelativisticProperties(particle2, prop2);
                    }
                }
            }
        }

        /// <summary>
        /// Applies electromagnetic interactions between particles.
        /// </summary>
        /// <param name="particles">The particles to interact.</param>
        private void ApplyElectromagneticInteractions(List<IInformationParticle> particles)
        {
            // Simplified electromagnetic interactions based on particle types
            for (int i = 0; i < particles.Count; i++)
            {
                for (int j = i + 1; j < particles.Count; j++)
                {
                    var particle1 = particles[i];
                    var particle2 = particles[j];

                    if (_particleProperties.TryGetValue(particle1.Id, out var prop1) &&
                        _particleProperties.TryGetValue(particle2.Id, out var prop2))
                    {
                        // Calculate electromagnetic interaction based on type compatibility
                        double interaction = CalculateElectromagneticInteraction(particle1, particle2);

                        // Modify energies based on interaction
                        prop1.TotalEnergy += interaction * 0.1;
                        prop2.TotalEnergy += interaction * 0.1;

                        // Recalculate frequencies
                        prop1.Frequency = prop1.TotalEnergy / PLANCK_CONSTANT;
                        prop2.Frequency = prop2.TotalEnergy / PLANCK_CONSTANT;
                    }
                }
            }
        }

        /// <summary>
        /// Applies quantum mechanical effects to particles.
        /// </summary>
        /// <param name="particles">The particles to affect.</param>
        private void ApplyQuantumEffects(List<IInformationParticle> particles)
        {
            foreach (var particle in particles)
            {
                if (_particleProperties.TryGetValue(particle.Id, out var prop))
                {
                    // Apply quantum uncertainty
                    ApplyQuantumUncertainty(prop);

                    // Apply wave-particle duality effects
                    ApplyWaveParticleDuality(prop);
                }
            }
        }

        /// <summary>
        /// Calculates the semantic distance between two particles.
        /// </summary>
        /// <param name="particle1">The first particle.</param>
        /// <param name="particle2">The second particle.</param>
        /// <returns>The semantic distance.</returns>
        private double CalculateSemanticDistance(IInformationParticle particle1, IInformationParticle particle2)
        {
            // Simple semantic distance based on energy vector difference
            return particle1.TotalEnergy.CalculateDistance(particle2.TotalEnergy);
        }

        /// <summary>
        /// Calculates gravitational force between two particles.
        /// </summary>
        /// <param name="mass1">The mass of the first particle.</param>
        /// <param name="mass2">The mass of the second particle.</param>
        /// <param name="distance">The distance between particles.</param>
        /// <returns>The gravitational force.</returns>
        private double CalculateGravitationalForce(double mass1, double mass2, double distance)
        {
            if (distance <= 0) return 0.0;
            
            // F = G * m1 * m2 / r²
            const double G = 6.67430e-11; // Gravitational constant
            return G * mass1 * mass2 / (distance * distance);
        }

        /// <summary>
        /// Calculates electromagnetic interaction between two particles.
        /// </summary>
        /// <param name="particle1">The first particle.</param>
        /// <param name="particle2">The second particle.</param>
        /// <returns>The electromagnetic interaction strength.</returns>
        private double CalculateElectromagneticInteraction(IInformationParticle particle1, IInformationParticle particle2)
        {
            // Interaction strength based on particle types
            return (particle1.Type, particle2.Type) switch
            {
                (ParticleType.Semantic, ParticleType.Emotive) => 0.8,
                (ParticleType.Emotive, ParticleType.Semantic) => 0.8,
                (ParticleType.Sacred, ParticleType.Semantic) => 0.9,
                (ParticleType.Semantic, ParticleType.Sacred) => 0.9,
                (ParticleType.Numeric, ParticleType.Structural) => 0.7,
                (ParticleType.Structural, ParticleType.Numeric) => 0.7,
                (ParticleType.Symbolic, ParticleType.Emotive) => 0.6,
                (ParticleType.Emotive, ParticleType.Symbolic) => 0.6,
                _ => 0.3
            };
        }

        /// <summary>
        /// Applies quantum uncertainty to particle properties.
        /// </summary>
        /// <param name="properties">The particle properties to modify.</param>
        private void ApplyQuantumUncertainty(RelativisticProperties properties)
        {
            // Heisenberg uncertainty principle
            double uncertaintyFactor = 0.01; // Small uncertainty

            // Add uncertainty to position and momentum
            properties.Momentum *= (1.0 + (Random.Shared.NextDouble() - 0.5) * uncertaintyFactor);
            properties.Wavelength *= (1.0 + (Random.Shared.NextDouble() - 0.5) * uncertaintyFactor);
        }

        /// <summary>
        /// Applies wave-particle duality effects.
        /// </summary>
        /// <param name="properties">The particle properties to modify.</param>
        private void ApplyWaveParticleDuality(RelativisticProperties properties)
        {
            // Wave-particle duality affects energy distribution
            double waveFactor = Math.Sin(2 * Math.PI * properties.Frequency * 0.001);
            properties.TotalEnergy *= (1.0 + waveFactor * 0.05);
        }

        /// <summary>
        /// Recalculates relativistic properties after modifications.
        /// </summary>
        /// <param name="particle">The particle.</param>
        /// <param name="properties">The properties to recalculate.</param>
        private void RecalculateRelativisticProperties(IInformationParticle particle, RelativisticProperties properties)
        {
            // Recalculate time dilation and length contraction
            properties.TimeDilationFactor = CalculateTimeDilation(properties.Velocity);
            properties.LengthContractionFactor = CalculateLengthContraction(properties.Velocity);

            // Recalculate kinetic energy
            properties.KineticEnergy = CalculateRelativisticKineticEnergy(properties.RestMass, properties.Velocity);

            // Recalculate total energy
            properties.TotalEnergy = properties.RestMass * SPEED_OF_LIGHT * SPEED_OF_LIGHT + properties.KineticEnergy + properties.PotentialEnergy;

            // Recalculate momentum
            properties.Momentum = properties.RelativisticMass * properties.Velocity;

            // Recalculate wave properties
            properties.Frequency = properties.TotalEnergy / PLANCK_CONSTANT;
            properties.Wavelength = CalculateDeBroglieWavelength(properties.Momentum);

            properties.ValidateIntegrity();
        }

        /// <summary>
        /// Validates the integrity of the entire system.
        /// </summary>
        private void ValidateSystemIntegrity()
        {
            foreach (var properties in _particleProperties.Values)
            {
                properties.ValidateIntegrity();
            }

            if (_fieldTemperature < 0)
                throw new InvalidOperationException("Field temperature cannot be negative");

            if (Math.Abs(_fieldVelocity) >= SPEED_OF_LIGHT)
                throw new InvalidOperationException("Field velocity cannot exceed speed of light");

            if (_gravitationalFieldStrength <= 0)
                throw new InvalidOperationException("Gravitational field strength must be positive");
        }

        /// <summary>
        /// Gets system statistics.
        /// </summary>
        /// <returns>A dictionary containing system statistics.</returns>
        public Dictionary<string, object> GetSystemStatistics()
        {
            lock (_lockObject)
            {
                var stats = new Dictionary<string, object>
                {
                    ["ParticleCount"] = _particleProperties.Count,
                    ["FieldTemperature"] = _fieldTemperature,
                    ["FieldVelocity"] = _fieldVelocity,
                    ["GravitationalFieldStrength"] = _gravitationalFieldStrength,
                    ["AverageVelocity"] = _particleProperties.Values.Average(p => Math.Abs(p.Velocity)),
                    ["AverageTimeDilation"] = _particleProperties.Values.Average(p => p.TimeDilationFactor),
                    ["AverageLengthContraction"] = _particleProperties.Values.Average(p => p.LengthContractionFactor),
                    ["TotalSystemEnergy"] = _particleProperties.Values.Sum(p => p.TotalEnergy),
                    ["TotalSystemMomentum"] = _particleProperties.Values.Sum(p => Math.Abs(p.Momentum)),
                    ["AverageFrequency"] = _particleProperties.Values.Average(p => p.Frequency),
                    ["AverageWavelength"] = _particleProperties.Values.Average(p => p.Wavelength),
                    ["AverageEntropy"] = _particleProperties.Values.Average(p => p.Entropy)
                };

                return stats;
            }
        }

        /// <summary>
        /// Clears all relativistic properties.
        /// </summary>
        public void ClearProperties()
        {
            lock (_lockObject)
            {
                _particleProperties.Clear();
            }
        }
    }
}