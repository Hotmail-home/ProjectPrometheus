using System;

namespace ProjectPrometheus.Core.Interfaces
{
    /// <summary>
    /// Enumeration of different types of information particles in the UIFT universe.
    /// </summary>
    public enum ParticleType
    {
        /// <summary>
        /// Semantic particles - carry meaning and concepts
        /// </summary>
        Semantic = 0,

        /// <summary>
        /// Sacred particles - represent sacred texts and divine knowledge
        /// </summary>
        Sacred = 1,

        /// <summary>
        /// Numeric particles - represent numbers and mathematical concepts
        /// </summary>
        Numeric = 2,

        /// <summary>
        /// Symbolic particles - represent symbols, emojis, and visual representations
        /// </summary>
        Symbolic = 3,

        /// <summary>
        /// Structural particles - represent code structure and syntax
        /// </summary>
        Structural = 4,

        /// <summary>
        /// Emotive particles - represent emotions and feelings
        /// </summary>
        Emotive = 5
    }
}