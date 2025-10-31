using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

namespace ProjectPrometheus.Core.Utils
{
    /// <summary>
    /// Provides web scraping functionality for data collection.
    /// </summary>
    public class WebScraper
    {
        private readonly object _lockObject = new object();
        private readonly HttpClient _httpClient;
        private readonly int _timeoutMs;
        private readonly string _userAgent;

        public WebScraper(int timeoutMs = 30000)
        {
            _timeoutMs = timeoutMs;
            _userAgent = $"ProjectPrometheus/{Constants.APP_VERSION} (UIFT v{Constants.UIFT_VERSION})";
            
            _httpClient = new HttpClient
            {
                Timeout = TimeSpan.FromMilliseconds(timeoutMs)
            };
            
            _httpClient.DefaultRequestHeaders.Add("User-Agent", _userAgent);
        }

        /// <summary>
        /// Scrapes text content from a URL.
        /// </summary>
        /// <param name="url">The URL to scrape.</param>
        /// <returns>The scraped text content.</returns>
        public async Task<string> ScrapeTextAsync(string url)
        {
            if (string.IsNullOrWhiteSpace(url))
                throw new ArgumentException("URL cannot be null or empty", nameof(url));

            lock (_lockObject)
            {
                try
                {
                    Logger.Log($"Scraping URL: {url}");
                    
                    HttpResponseMessage response = await _httpClient.GetAsync(url);
                    response.EnsureSuccessStatusCode();
                    
                    string content = await response.Content.ReadAsStringAsync();
                    string cleanContent = CleanHtmlContent(content);
                    
                    Logger.Log($"Successfully scraped {cleanContent.Length} characters from {url}");
                    return cleanContent;
                }
                catch (Exception ex)
                {
                    Logger.LogException(ex, $"Error scraping URL: {url}");
                    throw;
                }
            }
        }

        /// <summary>
        /// Scrapes multiple URLs concurrently.
        /// </summary>
        /// <param name="urls">The URLs to scrape.</param>
        /// <returns>A dictionary of URL to scraped content.</returns>
        public async Task<Dictionary<string, string>> ScrapeMultipleAsync(IEnumerable<string> urls)
        {
            if (urls == null)
                throw new ArgumentNullException(nameof(urls));

            var urlList = urls.Where(u => !string.IsNullOrWhiteSpace(u)).ToList();
            if (urlList.Count == 0)
                return new Dictionary<string, string>();

            var results = new Dictionary<string, string>();
            var semaphore = new SemaphoreSlim(5, 5); // Limit concurrent requests

            var tasks = urlList.Select(async url =>
            {
                await semaphore.WaitAsync();
                try
                {
                    string content = await ScrapeTextAsync(url);
                    lock (results)
                    {
                        results[url] = content;
                    }
                }
                finally
                {
                    semaphore.Release();
                }
            });

            await Task.WhenAll(tasks);
            return results;
        }

        /// <summary>
        /// Scrapes content with retry logic.
        /// </summary>
        /// <param name="url">The URL to scrape.</param>
        /// <param name="maxRetries">Maximum number of retries.</param>
        /// <returns>The scraped text content.</returns>
        public async Task<string> ScrapeWithRetryAsync(string url, int maxRetries = 3)
        {
            if (string.IsNullOrWhiteSpace(url))
                throw new ArgumentException("URL cannot be null or empty", nameof(url));

            for (int attempt = 1; attempt <= maxRetries; attempt++)
            {
                try
                {
                    return await ScrapeTextAsync(url);
                }
                catch (Exception ex)
                {
                    Logger.LogWarning($"Scraping attempt {attempt} failed for {url}: {ex.Message}");
                    
                    if (attempt == maxRetries)
                        throw;
                    
                    // Wait before retrying with exponential backoff
                    int delayMs = attempt * 1000;
                    await Task.Delay(delayMs);
                }
            }

            throw new InvalidOperationException("Should not reach here");
        }

        /// <summary>
        /// Validates if a URL is accessible.
        /// </summary>
        /// <param name="url">The URL to validate.</param>
        /// <returns>True if the URL is accessible.</returns>
        public async Task<bool> IsUrlAccessibleAsync(string url)
        {
            if (string.IsNullOrWhiteSpace(url))
                return false;

            try
            {
                HttpResponseMessage response = await _httpClient.GetAsync(url);
                return response.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Gets the content type of a URL.
        /// </summary>
        /// <param name="url">The URL to check.</param>
        /// <returns>The content type.</returns>
        public async Task<string> GetContentTypeAsync(string url)
        {
            if (string.IsNullOrWhiteSpace(url))
                throw new ArgumentException("URL cannot be null or empty", nameof(url));

            try
            {
                using var request = new HttpRequestMessage(HttpMethod.Head, url);
                HttpResponseMessage response = await _httpClient.SendAsync(request);
                
                return response.Content.Headers.ContentType?.MediaType ?? "unknown";
            }
            catch (Exception ex)
            {
                Logger.LogException(ex, $"Error getting content type for {url}");
                return "unknown";
            }
        }

        /// <summary>
        /// Downloads content from a URL to a file.
        /// </summary>
        /// <param name="url">The URL to download from.</param>
        /// <param name="filePath">The file path to save to.</param>
        /// <returns>The number of bytes downloaded.</returns>
        public async Task<long> DownloadToFileAsync(string url, string filePath)
        {
            if (string.IsNullOrWhiteSpace(url))
                throw new ArgumentException("URL cannot be null or empty", nameof(url));
            
            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException("File path cannot be null or empty", nameof(filePath));

            lock (_lockObject)
            {
                try
                {
                    Logger.Log($"Downloading from {url} to {filePath}");
                    
                    // Ensure directory exists
                    string directory = Path.GetDirectoryName(filePath);
                    if (!string.IsNullOrEmpty(directory))
                    {
                        Directory.CreateDirectory(directory);
                    }
                    
                    HttpResponseMessage response = await _httpClient.GetAsync(url);
                    response.EnsureSuccessStatusCode();
                    
                    using var contentStream = await response.Content.ReadAsStreamAsync();
                    using var fileStream = new FileStream(filePath, FileMode.Create, FileAccess.Write, FileShare.None);
                    
                    await contentStream.CopyToAsync(fileStream);
                    
                    long bytesDownloaded = fileStream.Length;
                    Logger.Log($"Successfully downloaded {bytesDownloaded} bytes to {filePath}");
                    
                    return bytesDownloaded;
                }
                catch (Exception ex)
                {
                    Logger.LogException(ex, $"Error downloading from {url} to {filePath}");
                    throw;
                }
            }
        }

        /// <summary>
        /// Extracts links from HTML content.
        /// </summary>
        /// <param name="htmlContent">The HTML content.</param>
        /// <param name="baseUrl">The base URL for resolving relative links.</param>
        /// <returns>A list of absolute URLs.</returns>
        public List<string> ExtractLinks(string htmlContent, string baseUrl)
        {
            if (string.IsNullOrWhiteSpace(htmlContent))
                return new List<string>();

            var links = new List<string>();
            
            try
            {
                // Extract href attributes
                var hrefPattern = @"href\s*=\s*[""']([^""']+)[""']";
                var matches = Regex.Matches(htmlContent, hrefPattern, RegexOptions.IgnoreCase);
                
                foreach (Match match in matches)
                {
                    string link = match.Groups[1].Value;
                    string absoluteUrl = ResolveUrl(link, baseUrl);
                    
                    if (!string.IsNullOrWhiteSpace(absoluteUrl) && IsValidUrl(absoluteUrl))
                    {
                        links.Add(absoluteUrl);
                    }
                }
                
                // Remove duplicates
                return links.Distinct().ToList();
            }
            catch (Exception ex)
            {
                Logger.LogException(ex, "Error extracting links from HTML");
                return links;
            }
        }

        /// <summary>
        /// Extracts text content from HTML.
        /// </summary>
        /// <param name="htmlContent">The HTML content.</param>
        /// <returns>The cleaned text content.</returns>
        private string CleanHtmlContent(string htmlContent)
        {
            if (string.IsNullOrWhiteSpace(htmlContent))
                return string.Empty;

            try
            {
                // Remove script and style blocks
                var scriptPattern = @"<(script|style)[^>]*>.*?</\1>";
                htmlContent = Regex.Replace(htmlContent, scriptPattern, "", RegexOptions.IgnoreCase | RegexOptions.Singleline);
                
                // Remove HTML comments
                var commentPattern = @"<!--.*?-->";
                htmlContent = Regex.Replace(htmlContent, commentPattern, "", RegexOptions.Singleline);
                
                // Remove HTML tags
                var tagPattern = @"<[^>]+>";
                htmlContent = Regex.Replace(htmlContent, tagPattern, " ");
                
                // Decode HTML entities
                htmlContent = WebUtility.HtmlDecode(htmlContent);
                
                // Normalize whitespace
                var whitespacePattern = @"\s+";
                htmlContent = Regex.Replace(htmlContent, whitespacePattern, " ");
                
                return htmlContent.Trim();
            }
            catch (Exception ex)
            {
                Logger.LogException(ex, "Error cleaning HTML content");
                return htmlContent;
            }
        }

        /// <summary>
        /// Resolves a relative URL to an absolute URL.
        /// </summary>
        /// <param name="url">The URL to resolve.</param>
        /// <param name="baseUrl">The base URL.</param>
        /// <returns>The absolute URL.</returns>
        private string ResolveUrl(string url, string baseUrl)
        {
            if (string.IsNullOrWhiteSpace(url))
                return string.Empty;
            
            if (string.IsNullOrWhiteSpace(baseUrl))
                return url;

            try
            {
                if (Uri.TryCreate(baseUrl, UriKind.Absolute, out Uri? baseUri))
                {
                    if (Uri.TryCreate(baseUri, url, out Uri? absoluteUri))
                    {
                        return absoluteUri.ToString();
                    }
                }
            }
            catch
            {
                // Ignore resolution errors
            }

            return url;
        }

        /// <summary>
        /// Validates if a string is a valid URL.
        /// </summary>
        /// <param name="url">The URL to validate.</param>
        /// <returns>True if the URL is valid.</returns>
        private bool IsValidUrl(string url)
        {
            return Uri.TryCreate(url, UriKind.Absolute, out Uri? uriResult) && 
                   (uriResult.Scheme == Uri.UriSchemeHttp || uriResult.Scheme == Uri.UriSchemeHttps);
        }

        /// <summary>
        /// Disposes the HTTP client.
        /// </summary>
        public void Dispose()
        {
            _httpClient?.Dispose();
        }
    }
}