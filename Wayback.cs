using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net.Http;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace WikiLinks;

internal class Wayback
{
    private static readonly HttpClient Client = new();
    private static readonly Dictionary<string, string> Cache = [];

    internal static async Task<string> GetWaybackUrl(string url)
    {
        var apiUrl = $"https://archive.org/wayback/available?url={Uri.EscapeDataString(url)}&timestamp={GetTimestamp()}";

        if (Cache.TryGetValue(apiUrl, out string cachedResult))
        {
            return cachedResult;
        }

        try
        {
            var json = await Client.GetStringAsync(apiUrl);
            var response = JsonSerializer.Deserialize<WaybackResponse>(json);

            var result = response.ArchivedSnapshots?.Closest?.Available == true ? response.ArchivedSnapshots.Closest.Url : null;
            Cache[apiUrl] = result;

            return result;
        }
        catch
        {
            return null;
        }
    }

    private static string GetTimestamp()
    {
        if (!TryParseDate(Settings.WaybackDate.Value, out var date))
        {
            TryParseDate((string)Settings.WaybackDate.DefaultValue, out date);
        }

        return date.ToString("yyyyMMdd", CultureInfo.InvariantCulture);
    }

    private static bool TryParseDate(string value, out DateTime date)
    {
        return DateTime.TryParseExact(value, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.AllowWhiteSpaces, out date);
    }

    internal class ArchivedSnapshots
    {
        [JsonPropertyName("closest")]
        public ClosestSnapshot Closest { get; set; }
    }

    internal class ClosestSnapshot
    {
        [JsonPropertyName("available")]
        public bool Available { get; set; }

        [JsonPropertyName("url")]
        public string Url { get; set; }

        [JsonPropertyName("timestamp")]
        public string Timestamp { get; set; }

        [JsonPropertyName("status")]
        public string Status { get; set; }
    }

    internal class WaybackResponse
    {
        [JsonPropertyName("archived_snapshots")]
        public ArchivedSnapshots ArchivedSnapshots { get; set; }
    }
}