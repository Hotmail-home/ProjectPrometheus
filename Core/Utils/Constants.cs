namespace ProjectPrometheus.Core.Utils
{
    /// <summary>
    /// Contains application constants.
    /// </summary>
    public static class Constants
    {
        /// <summary>
        /// Application version.
        /// </summary>
        public const string APP_VERSION = "3.0.0";

        /// <summary>
        /// Application name.
        /// </summary>
        public const string APP_NAME = "Project Prometheus";

        /// <summary>
        /// UIFT version.
        /// </summary>
        public const string UIFT_VERSION = "3.0";

        /// <summary>
        /// Golden ratio constant.
        /// </summary>
        public const double GOLDEN_RATIO = 1.618033988749895;

        /// <summary>
        /// Speed of light (information analog).
        /// </summary>
        public const double SPEED_OF_LIGHT = 299792458.0;

        /// <summary>
        /// Planck constant (information analog).
        /// </summary>
        public const double PLANCK_CONSTANT = 6.62607015e-34;

        /// <summary>
        /// Boltzmann constant (information analog).
        /// </summary>
        public const double BOLTZMANN_CONSTANT = 1.380649e-23;

        /// <summary>
        /// Default tunneling threshold.
        /// </summary>
        public const double DEFAULT_TUNNELING_THRESHOLD = 0.7;

        /// <summary>
        /// Default golden tolerance.
        /// </summary>
        public const double DEFAULT_GOLDEN_TOLERANCE = 0.1;

        /// <summary>
        /// Default cache size.
        /// </summary>
        public const int DEFAULT_CACHE_SIZE = 1000;

        /// <summary>
        /// Default auto-save interval in seconds.
        /// </summary>
        public const int DEFAULT_AUTO_SAVE_INTERVAL = 300;

        /// <summary>
        /// Default max documents in memory.
        /// </summary>
        public const int DEFAULT_MAX_DOCUMENTS_IN_MEMORY = 10000;

        /// <summary>
        /// Maximum text length for processing.
        /// </summary>
        public const int MAX_TEXT_LENGTH = 1000000;

        /// <summary>
        /// Maximum particle count per document.
        /// </summary>
        public const int MAX_PARTICLES_PER_DOCUMENT = 10000;

        /// <summary>
        /// Maximum retry attempts for operations.
        /// </summary>
        public const int MAX_RETRY_ATTEMPTS = 3;

        /// <summary>
        /// Default timeout for operations in milliseconds.
        /// </summary>
        public const int DEFAULT_TIMEOUT_MS = 30000;

        /// <summary>
        /// Supported cultures.
        /// </summary>
        public static readonly string[] SUPPORTED_CULTURES = 
        {
            "en-US", // English (United States)
            "ar-SA", // Arabic (Saudi Arabia)
            "es-ES", // Spanish (Spain)
            "fr-FR", // French (France)
            "de-DE", // German (Germany)
            "zh-CN", // Chinese (Simplified)
            "ja-JP", // Japanese
            "ru-RU", // Russian
            "it-IT", // Italian
            "pt-BR"  // Portuguese (Brazil)
        };

        /// <summary>
        /// Default file names.
        /// </summary>
        public static class FileNames
        {
            public const string TRAINED_DATA_BINARY = "TrainedData.bin";
            public const string TRAINED_DATA_JSON = "TrainedData.json";
            public const string SETTINGS = "settings.json";
            public const string LEXICON = "lexicon.json";
            public const string CHANGE_LOG = "change_log.md";
            public const string README = "README.md";
        }

        /// <summary>
        /// Error messages.
        /// </summary>
        public static class ErrorMessages
        {
            public const string INVALID_INPUT = "Invalid input provided";
            public const string NULL_REFERENCE = "Null reference encountered";
            public const string FILE_NOT_FOUND = "File not found";
            public const string PERMISSION_DENIED = "Permission denied";
            public const string NETWORK_ERROR = "Network error occurred";
            public const string TIMEOUT_ERROR = "Operation timed out";
            public const string MEMORY_ERROR = "Insufficient memory";
            public const string VALIDATION_ERROR = "Validation failed";
            public const string SERIALIZATION_ERROR = "Serialization error";
            public const string DESERIALIZATION_ERROR = "Deserialization error";
        }

        /// <summary>
        /// Success messages.
        /// </summary>
        public static class SuccessMessages
        {
            public const string OPERATION_COMPLETED = "Operation completed successfully";
            public const string DATA_SAVED = "Data saved successfully";
            public const string DATA_LOADED = "Data loaded successfully";
            public const string FILE_CREATED = "File created successfully";
            public const string FILE_DELETED = "File deleted successfully";
            public const string CACHE_CLEARED = "Cache cleared successfully";
            public const string SETTINGS_UPDATED = "Settings updated successfully";
            public const string TRAINING_COMPLETED = "Training completed successfully";
        }

        /// <summary>
        /// UI text constants.
        /// </summary>
        public static class UIText
        {
            public const string APP_TITLE = "Project Prometheus - UIFT v3.0";
            public const string LOADING = "Loading...";
            public const string PROCESSING = "Processing...";
            public const string SAVING = "Saving...";
            public const string ERROR = "Error";
            public const string WARNING = "Warning";
            public const string INFO = "Information";
            public const string SUCCESS = "Success";
            public const string CONFIRM = "Confirm";
            public const string CANCEL = "Cancel";
            public const string OK = "OK";
            public const string YES = "Yes";
            public const string NO = "No";
            public const string BROWSE = "Browse...";
            public const string SELECT_FILE = "Select File";
            public const string TRAIN = "Train";
            public const string TEST = "Test";
            public const string ANALYZE = "Analyze";
            public const string CLEAR = "Clear";
            public const string RESET = "Reset";
            public const string REFRESH = "Refresh";
        }

        /// <summary>
        /// Regular expression patterns.
        /// </summary>
        public static class RegexPatterns
        {
            public const string EMAIL = @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$";
            public const string URL = @"^https?:\/\/(www\.)?[-a-zA-Z0-9@:%._\+~#=]{1,256}\.[a-zA-Z0-9()]{1,6}\b([-a-zA-Z0-9()@:%_\+.~#?&//=]*)$";
            public const string PHONE = @"^[\+]?[1-9][\d]{3,14}$";
            public const string NUMERIC = @"^-?\d*\.?\d+$";
            public const string INTEGER = @"^-?\d+$";
            public const string WORD = @"^[a-zA-Z]+$";
            public const string ARABIC_WORD = @"^[\u0600-\u06FF]+$";
            public const string SENTENCE = @"^[A-Z][a-zA-Z0-9\s\.,\!?;:]+$";
        }

        /// <summary>
        /// Formatting strings.
        /// </summary>
        public static class Formats
        {
            public const string DATE_TIME = "yyyy-MM-dd HH:mm:ss";
            public const string DATE = "yyyy-MM-dd";
            public const string TIME = "HH:mm:ss";
            public const string TIMESTAMP = "yyyy-MM-dd HH:mm:ss.fff";
            public const string FILE_DATE = "yyyyMMdd_HHmmss";
            public const string PERCENTAGE = "P1";
            public const string CURRENCY = "C2";
            public const string NUMBER = "N2";
            public const string SCIENTIFIC = "E2";
        }

        /// <summary>
        /// Performance thresholds.
        /// </summary>
        public static class PerformanceThresholds
        {
            public const int MAX_RESPONSE_TIME_MS = 5000;
            public const int MAX_TRAINING_TIME_MS = 300000; // 5 minutes
            public const int MAX_MEMORY_USAGE_MB = 1024;
            public const int MAX_CPU_USAGE_PERCENT = 80;
            public const int MAX_DISK_USAGE_PERCENT = 90;
            public const int MIN_CACHE_HIT_RATIO = 0.8;
            public const int MIN_SUCCESS_RATE = 0.95;
        }

        /// <summary>
        /// Validation limits.
        /// </summary>
        public static class ValidationLimits
        {
            public const int MIN_TEXT_LENGTH = 1;
            public const int MAX_TEXT_LENGTH = 1000000;
            public const int MIN_WORD_LENGTH = 1;
            public const int MAX_WORD_LENGTH = 100;
            public const int MIN_SENTENCE_LENGTH = 1;
            public const int MAX_SENTENCE_LENGTH = 1000;
            public const int MIN_PARAGRAPH_LENGTH = 1;
            public const int MAX_PARAGRAPH_LENGTH = 10000;
            public const int MIN_DOCUMENT_LENGTH = 1;
            public const int MAX_DOCUMENT_LENGTH = 1000000;
        }
    }
}