using System;
using System.IO;
using System.Text;
using System.Text.Json;

namespace ProjectPrometheus.Core.Data.Serialization
{
    /// <summary>
    /// Handles binary serialization of data objects.
    /// </summary>
    public class BinarySerializer
    {
        private readonly object _lockObject = new object();

        /// <summary>
        /// Serializes an object to a binary file.
        /// </summary>
        /// <typeparam name="T">The type of object to serialize.</typeparam>
        /// <param name="obj">The object to serialize.</param>
        /// <param name="filePath">The file path to save to.</param>
        public void Serialize<T>(T obj, string filePath)
        {
            if (obj == null)
                throw new ArgumentNullException(nameof(obj));
            
            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException("File path cannot be null or empty", nameof(filePath));

            lock (_lockObject)
            {
                try
                {
                    // Ensure directory exists
                    string directory = Path.GetDirectoryName(filePath);
                    if (!string.IsNullOrEmpty(directory))
                    {
                        Directory.CreateDirectory(directory);
                    }

                    // Use JSON serialization for better compatibility
                    string json = JsonSerializer.Serialize(obj, new JsonSerializerOptions 
                    { 
                        WriteIndented = true,
                        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                    });
                    
                    File.WriteAllText(filePath, json);
                    
                    Logger.Log($"Object serialized to {filePath}");
                }
                catch (Exception ex)
                {
                    Logger.Log($"Error serializing object: {ex.Message}");
                    throw;
                }
            }
        }

        /// <summary>
        /// Deserializes an object from a binary file.
        /// </summary>
        /// <typeparam name="T">The type of object to deserialize.</typeparam>
        /// <param name="filePath">The file path to load from.</param>
        /// <returns>The deserialized object.</returns>
        public T Deserialize<T>(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException("File path cannot be null or empty", nameof(filePath));

            lock (_lockObject)
            {
                try
                {
                    if (!File.Exists(filePath))
                    {
                        throw new FileNotFoundException($"File not found: {filePath}");
                    }

                    string json = File.ReadAllText(filePath);
                    T obj = JsonSerializer.Deserialize<T>(json, new JsonSerializerOptions 
                    { 
                        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                    });
                    
                    Logger.Log($"Object deserialized from {filePath}");
                    return obj;
                }
                catch (Exception ex)
                {
                    Logger.Log($"Error deserializing object: {ex.Message}");
                    throw;
                }
            }
        }

        /// <summary>
        /// Serializes an object to a byte array.
        /// </summary>
        /// <typeparam name="T">The type of object to serialize.</typeparam>
        /// <param name="obj">The object to serialize.</param>
        /// <returns>The serialized byte array.</returns>
        public byte[] SerializeToBytes<T>(T obj)
        {
            if (obj == null)
                throw new ArgumentNullException(nameof(obj));

            lock (_lockObject)
            {
                try
                {
                    string json = JsonSerializer.Serialize(obj, new JsonSerializerOptions 
                    { 
                        WriteIndented = false,
                        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                    });
                    
                    return System.Text.Encoding.UTF8.GetBytes(json);
                }
                catch (Exception ex)
                {
                    Logger.Log($"Error serializing object to bytes: {ex.Message}");
                    throw;
                }
            }
        }

        /// <summary>
        /// Deserializes an object from a byte array.
        /// </summary>
        /// <typeparam name="T">The type of object to deserialize.</typeparam>
        /// <param name="bytes">The byte array to deserialize.</param>
        /// <returns>The deserialized object.</returns>
        public T DeserializeFromBytes<T>(byte[] bytes)
        {
            if (bytes == null || bytes.Length == 0)
                throw new ArgumentException("Byte array cannot be null or empty", nameof(bytes));

            lock (_lockObject)
            {
                try
                {
                    string json = System.Text.Encoding.UTF8.GetString(bytes);
                    return JsonSerializer.Deserialize<T>(json, new JsonSerializerOptions 
                    { 
                        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                    });
                }
                catch (Exception ex)
                {
                    Logger.Log($"Error deserializing object from bytes: {ex.Message}");
                    throw;
                }
            }
        }
    }
}