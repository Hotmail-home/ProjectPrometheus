using System.Globalization;
using System.Linq;
using ProjectPrometheus.Core.Interfaces;

namespace ProjectPrometheus.Core.Particles
{
    /// <summary>
    /// Represents a structural information particle containing code structure and syntax elements.
    /// </summary>
    public class StructuralAtom : IInformationParticle
    {
        public Guid Id { get; }
        public string RawValue { get; }
        public ParticleType Type => ParticleType.Structural;
        public CultureInfo Culture { get; }
        public EnergyVector TotalEnergy { get; private set; }
        public StructuralType StructuralType { get; }
        public string Language { get; }
        public int NestingLevel { get; }
        public bool IsKeyword { get; }
        public bool IsOperator { get; }
        public bool IsDelimiter { get; }

        public StructuralAtom(string rawValue, CultureInfo culture, string language = "Unknown")
        {
            Id = Guid.NewGuid();
            RawValue = string.IsNullOrWhiteSpace(rawValue) ? throw new ArgumentException("Raw value cannot be null or empty", nameof(rawValue)) : rawValue.Trim();
            Culture = culture ?? throw new ArgumentNullException(nameof(culture));
            Language = language ?? "Unknown";
            
            StructuralType = ClassifyStructuralElement(RawValue, Language);
            NestingLevel = CalculateNestingLevel(RawValue);
            IsKeyword = IsKeywordElement(RawValue, Language);
            IsOperator = IsOperatorElement(RawValue, Language);
            IsDelimiter = IsDelimiterElement(RawValue, Language);
            
            TotalEnergy = CalculateEnergyVector();
            ValidateIntegrity();
        }

        private EnergyVector CalculateEnergyVector()
        {
            double semanticEnergy = CalculateStructuralSemanticEnergy();
            double phoneticEnergy = CalculateStructuralPhoneticEnergy();
            double patternEnergy = CalculateStructuralPatternEnergy();

            return new EnergyVector(semanticEnergy, phoneticEnergy, patternEnergy);
        }

        private double CalculateStructuralSemanticEnergy()
        {
            // Base semantic energy from structural type
            double typeEnergy = StructuralType switch
            {
                StructuralType.Keyword => 2.5,
                StructuralType.Operator => 1.8,
                StructuralType.Delimiter => 1.2,
                StructuralType.Identifier => 2.0,
                StructuralType.Literal => 1.6,
                StructuralType.Comment => 1.4,
                StructuralType.Whitespace => 0.5,
                StructuralType.Function => 2.8,
                StructuralType.Variable => 2.2,
                StructuralType.Class => 3.0,
                StructuralType.Method => 2.6,
                _ => 1.0
            };
            
            // Language complexity factor
            double languageFactor = Language switch
            {
                "C#" => 1.5,
                "Java" => 1.4,
                "Python" => 1.2,
                "JavaScript" => 1.3,
                "C++" => 1.6,
                "Rust" => 1.7,
                "Go" => 1.1,
                _ => 1.0
            };
            
            // Structural significance
            double structuralSignificance = CalculateStructuralSignificance();
            
            // Nesting complexity
            double nestingEnergy = NestingLevel * 0.3;
            
            return (typeEnergy + structuralSignificance + nestingEnergy) * languageFactor;
        }

        private double CalculateStructuralPhoneticEnergy()
        {
            // Phonetic energy based on code pronunciation
            double basePhonetic = 0.0;
            
            if (IsKeyword)
            {
                basePhonetic = GetKeywordPronunciationLength() * 0.7;
            }
            else if (IsOperator)
            {
                basePhonetic = GetOperatorPronunciationLength() * 0.6;
            }
            else
            {
                basePhonetic = RawValue.Length * 0.5;
            }
            
            // Rhythmic patterns in code structure
            double rhythmicEnergy = CalculateCodeRhythm();
            
            // Syntactic flow
            double flowEnergy = CalculateSyntacticFlow();
            
            return basePhonetic + rhythmicEnergy + flowEnergy;
        }

        private double CalculateStructuralPatternEnergy()
        {
            // Pattern recognition in code structure
            double patternScore = 0.0;
            
            // Bracket matching patterns
            if (IsBracketPattern())
            {
                patternScore += 1.5;
            }
            
            // Indentation patterns
            if (HasIndentationPattern())
            {
                patternScore += 1.2;
            }
            
            // Naming convention patterns
            if (FollowsNamingConvention())
            {
                patternScore += 1.0;
            }
            
            // Structural symmetry
            double symmetryScore = CalculateStructuralSymmetry();
            
            return (patternScore + symmetryScore) * RawValue.Length * 0.3;
        }

        private double CalculateStructuralSignificance()
        {
            // Structural significance based on role in code
            double significance = 0.0;
            
            // Control flow significance
            if (IsControlFlowElement())
            {
                significance += 2.0;
            }
            
            // Data type significance
            if (IsDataTypeElement())
            {
                significance += 1.5;
            }
            
            // Access modifier significance
            if (IsAccessModifier())
            {
                significance += 1.2;
            }
            
            // Exception handling significance
            if (IsExceptionHandlingElement())
            {
                significance += 1.8;
            }
            
            return significance;
        }

        private double GetKeywordPronunciationLength()
        {
            // Average pronunciation length for keywords
            var keywordLengths = new Dictionary<string, double>
            {
                {"if", 2.0}, {"else", 3.0}, {"for", 3.0}, {"while", 5.0}, {"do", 2.0},
                {"switch", 6.0}, {"case", 4.0}, {"break", 5.0}, {"continue", 8.0},
                {"return", 6.0}, {"throw", 5.0}, {"try", 3.0}, {"catch", 5.0},
                {"finally", 7.0}, {"class", 5.0}, {"public", 6.0}, {"private", 7.0},
                {"protected", 9.0}, {"static", 6.0}, {"void", 4.0}, {"int", 3.0},
                {"string", 6.0}, {"bool", 4.0}, {"double", 6.0}, {"float", 5.0}
            };
            
            return keywordLengths.GetValueOrDefault(RawValue.ToLower(), RawValue.Length * 0.8);
        }

        private double GetOperatorPronunciationLength()
        {
            // Operator pronunciation lengths
            var operatorLengths = new Dictionary<string, double>
            {
                {"+", 4.0}, // "plus"
                {"-", 5.0}, // "minus"
                {"*", 8.0}, // "multiply"
                {"/", 6.0}, // "divide"
                {"=", 5.0}, // "equals"
                {"==", 7.0}, // "equals"
                {"!=", 8.0}, // "not equal"
                {"<", 4.0}, // "less"
                {">", 4.0}, // "greater"
                {"<=", 7.0}, // "less equal"
                {">=", 8.0}, // "greater equal"
                {"&&", 7.0}, // "and"
                {"||", 6.0}, // "or"
                {"!", 3.0}, // "not"
                {"++", 8.0}, // "increment"
                {"--", 8.0}, // "decrement"
            };
            
            return operatorLengths.GetValueOrDefault(RawValue, RawValue.Length * 0.6);
        }

        private double CalculateCodeRhythm()
        {
            // Rhythmic patterns in code structure
            double rhythmScore = 0.0;
            
            // Character transitions
            for (int i = 1; i < RawValue.Length; i++)
            {
                char prev = RawValue[i - 1];
                char curr = RawValue[i];
                
                // Similar character types create rhythm
                if (GetCharacterType(prev) == GetCharacterType(curr))
                {
                    rhythmScore += 0.2;
                }
                
                // Alternating patterns
                if (i > 1 && GetCharacterType(curr) == GetCharacterType(RawValue[i - 2]))
                {
                    rhythmScore += 0.1;
                }
            }
            
            return rhythmScore;
        }

        private double CalculateSyntacticFlow()
        {
            // Syntactic flow based on language patterns
            double flowScore = 0.0;
            
            // Check for common syntactic patterns
            if (StartsWithCapitalLetter() && IsIdentifier)
            {
                flowScore += 0.5; // Class name pattern
            }
            
            if (StartsWithLowerCase() && IsIdentifier)
            {
                flowScore += 0.3; // Variable/method name pattern
            }
            
            if (IsCamelCase())
            {
                flowScore += 0.4;
            }
            
            if (IsPascalCase())
            {
                flowScore += 0.4;
            }
            
            if (IsSnakeCase())
            {
                flowScore += 0.3;
            }
            
            return flowScore;
        }

        private double CalculateStructuralSymmetry()
        {
            // Structural symmetry in code elements
            double symmetryScore = 0.0;
            
            // Bracket symmetry
            if (IsBracketPair())
            {
                symmetryScore += 1.5;
            }
            
            // Character symmetry
            if (RawValue.SequenceEqual(RawValue.Reverse()))
            {
                symmetryScore += 1.0;
            }
            
            // Pattern symmetry
            if (HasSymmetricPattern())
            {
                symmetryScore += 0.8;
            }
            
            return symmetryScore;
        }

        private StructuralType ClassifyStructuralElement(string element, string language)
        {
            element = element.Trim();
            
            // Keywords
            if (IsKeywordElement(element, language))
            {
                if (IsControlFlowElement()) return StructuralType.Keyword;
                if (IsDataTypeElement()) return StructuralType.Keyword;
                if (IsAccessModifier()) return StructuralType.Keyword;
                return StructuralType.Keyword;
            }
            
            // Operators
            if (IsOperatorElement(element, language))
            {
                return StructuralType.Operator;
            }
            
            // Delimiters
            if (IsDelimiterElement(element, language))
            {
                return StructuralType.Delimiter;
            }
            
            // Literals
            if (IsLiteralElement(element))
            {
                return StructuralType.Literal;
            }
            
            // Comments
            if (IsCommentElement(element))
            {
                return StructuralType.Comment;
            }
            
            // Whitespace
            if (string.IsNullOrWhiteSpace(element))
            {
                return StructuralType.Whitespace;
            }
            
            // Functions
            if (IsFunctionElement(element))
            {
                return StructuralType.Function;
            }
            
            // Classes
            if (IsClassElement(element))
            {
                return StructuralType.Class;
            }
            
            // Methods
            if (IsMethodElement(element))
            {
                return StructuralType.Method;
            }
            
            // Variables
            if (IsVariableElement(element))
            {
                return StructuralType.Variable;
            }
            
            // Default to identifier
            return StructuralType.Identifier;
        }

        private int CalculateNestingLevel(string element)
        {
            // Calculate nesting level based on brackets
            int level = 0;
            foreach (char c in element)
            {
                if (c == '{' || c == '[' || c == '(') level++;
                if (c == '}' || c == ']' || c == ')') level--;
            }
            return Math.Max(0, level);
        }

        private bool IsKeywordElement(string element, string language)
        {
            var keywords = GetLanguageKeywords(language);
            return keywords.Contains(element.ToLower());
        }

        private bool IsOperatorElement(string element, string language)
        {
            var operators = GetLanguageOperators(language);
            return operators.Contains(element);
        }

        private bool IsDelimiterElement(string element, string language)
        {
            var delimiters = GetLanguageDelimiters(language);
            return delimiters.Contains(element);
        }

        private bool IsLiteralElement(string element)
        {
            return element.StartsWith("\"") && element.EndsWith("\"") || // String
                   element.StartsWith("'") && element.EndsWith("'") || // Char
                   double.TryParse(element, out _) || // Number
                   element == "true" || element == "false" || // Boolean
                   element == "null"; // Null
        }

        private bool IsCommentElement(string element)
        {
            return element.StartsWith("//") || element.StartsWith("/*") || element.EndsWith("*/");
        }

        private bool IsFunctionElement(string element)
        {
            return element.EndsWith("()") || element.Contains("(");
        }

        private bool IsClassElement(string element)
        {
            return char.IsUpper(element[0]) && !element.Contains("(") && !element.Contains(")");
        }

        private bool IsMethodElement(string element)
        {
            return char.IsLower(element[0]) && element.Contains("(");
        }

        private bool IsVariableElement(string element)
        {
            return char.IsLower(element[0]) && !element.Contains("(") && !element.Contains(")");
        }

        private bool IsControlFlowElement()
        {
            var controlFlow = new[] { "if", "else", "for", "while", "do", "switch", "case", "break", "continue", "return", "goto" };
            return controlFlow.Contains(RawValue.ToLower());
        }

        private bool IsDataTypeElement()
        {
            var dataTypes = new[] { "int", "string", "bool", "double", "float", "char", "long", "short", "byte", "decimal", "var", "object" };
            return dataTypes.Contains(RawValue.ToLower());
        }

        private bool IsAccessModifier()
        {
            var accessModifiers = new[] { "public", "private", "protected", "internal", "static", "readonly", "const" };
            return accessModifiers.Contains(RawValue.ToLower());
        }

        private bool IsExceptionHandlingElement()
        {
            var exceptionKeywords = new[] { "try", "catch", "finally", "throw", "throws" };
            return exceptionKeywords.Contains(RawValue.ToLower());
        }

        private bool IsBracketPattern()
        {
            return RawValue.Contains("()") || RawValue.Contains("[]") || RawValue.Contains("{}");
        }

        private bool HasIndentationPattern()
        {
            return RawValue.StartsWith("\t") || RawValue.StartsWith("    ");
        }

        private bool FollowsNamingConvention()
        {
            return IsCamelCase() || IsPascalCase() || IsSnakeCase();
        }

        private bool IsCamelCase()
        {
            return char.IsLower(RawValue[0]) && RawValue.Skip(1).Any(char.IsUpper);
        }

        private bool IsPascalCase()
        {
            return char.IsUpper(RawValue[0]) && RawValue.Skip(1).Any(char.IsUpper);
        }

        private bool IsSnakeCase()
        {
            return RawValue.Contains("_") && RawValue.All(c => char.IsLetterOrDigit(c) || c == '_');
        }

        private bool StartsWithCapitalLetter()
        {
            return RawValue.Length > 0 && char.IsUpper(RawValue[0]);
        }

        private bool StartsWithLowerCase()
        {
            return RawValue.Length > 0 && char.IsLower(RawValue[0]);
        }

        private bool IsIdentifier => char.IsLetter(RawValue[0]) && RawValue.All(c => char.IsLetterOrDigit(c) || c == '_');

        private bool IsBracketPair()
        {
            return (RawValue == "()" || RawValue == "[]" || RawValue == "{}") ||
                   (RawValue.Length == 2 && 
                    ((RawValue[0] == '(' && RawValue[1] == ')') ||
                     (RawValue[0] == '[' && RawValue[1] == ']') ||
                     (RawValue[0] == '{' && RawValue[1] == '}')));
        }

        private bool HasSymmetricPattern()
        {
            if (RawValue.Length < 2) return false;
            
            for (int i = 0; i < RawValue.Length / 2; i++)
            {
                if (RawValue[i] != RawValue[RawValue.Length - 1 - i])
                {
                    return false;
                }
            }
            return true;
        }

        private CharacterType GetCharacterType(char c)
        {
            if (char.IsLetter(c)) return CharacterType.Letter;
            if (char.IsDigit(c)) return CharacterType.Digit;
            if (char.IsWhiteSpace(c)) return CharacterType.Whitespace;
            if ("()[]{}".Contains(c)) return CharacterType.Bracket;
            if ("+-*/=%<>!&|".Contains(c)) return CharacterType.Operator;
            return CharacterType.Other;
        }

        private HashSet<string> GetLanguageKeywords(string language)
        {
            return language.ToLower() switch
            {
                "c#" => new HashSet<string> { "if", "else", "for", "while", "do", "switch", "case", "break", "continue", "return", "try", "catch", "finally", "throw", "class", "public", "private", "protected", "static", "void", "int", "string", "bool", "double", "float", "var", "new", "this", "base", "using", "namespace" },
                "java" => new HashSet<string> { "if", "else", "for", "while", "do", "switch", "case", "break", "continue", "return", "try", "catch", "finally", "throw", "class", "public", "private", "protected", "static", "void", "int", "String", "boolean", "double", "float", "new", "this", "super", "import", "package" },
                "python" => new HashSet<string> { "if", "else", "elif", "for", "while", "break", "continue", "return", "try", "except", "finally", "raise", "class", "def", "import", "from", "as", "global", "nonlocal", "lambda", "yield", "with", "pass" },
                _ => new HashSet<string>()
            };
        }

        private HashSet<string> GetLanguageOperators(string language)
        {
            return new HashSet<string> { "+", "-", "*", "/", "=", "==", "!=", "<", ">", "<=", ">=", "&&", "||", "!", "++", "--", "+=", "-=", "*=", "/=", "%", "&", "|", "^", "~", "<<", ">>" };
        }

        private HashSet<string> GetLanguageDelimiters(string language)
        {
            return new HashSet<string> { "(", ")", "[", "]", "{", "}", ";", ",", ".", ":", "::" };
        }

        public void ValidateIntegrity()
        {
            if (string.IsNullOrWhiteSpace(RawValue))
                throw new InvalidOperationException("Raw value cannot be null or empty");
            
            if (Culture == null)
                throw new InvalidOperationException("Culture cannot be null");
            
            if (TotalEnergy == null)
                throw new InvalidOperationException("Total energy cannot be null");
            
            if (string.IsNullOrWhiteSpace(Language))
                throw new InvalidOperationException("Language cannot be null or empty");
            
            if (!Enum.IsDefined(typeof(StructuralType), StructuralType))
                throw new InvalidOperationException("Invalid structural type");
            
            if (NestingLevel < 0)
                throw new InvalidOperationException("Nesting level cannot be negative");
            
            TotalEnergy.ValidateIntegrity();
        }

        public override string ToString()
        {
            return $"StructuralAtom: {RawValue} [{StructuralType}] Language: {Language} Energy: {TotalEnergy.Magnitude:F3}";
        }

        public override bool Equals(object? obj)
        {
            return obj is StructuralAtom other && 
                   Id.Equals(other.Id) && 
                   RawValue.Equals(other.RawValue, StringComparison.Ordinal) && 
                   Culture.Equals(other.Culture) &&
                   Language.Equals(other.Language, StringComparison.OrdinalIgnoreCase);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Id, RawValue, Culture, Language);
        }
    }

    /// <summary>
    /// Enumeration of structural types.
    /// </summary>
    public enum StructuralType
    {
        Unknown = 0,
        Keyword = 1,
        Operator = 2,
        Delimiter = 3,
        Identifier = 4,
        Literal = 5,
        Comment = 6,
        Whitespace = 7,
        Function = 8,
        Variable = 9,
        Class = 10,
        Method = 11
    }

    /// <summary>
    /// Enumeration of character types.
    /// </summary>
    private enum CharacterType
    {
        Letter = 0,
        Digit = 1,
        Whitespace = 2,
        Bracket = 3,
        Operator = 4,
        Other = 5
    }
}