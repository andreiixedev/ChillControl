using System.Net;
using System.Net.Http;
using System.Text.Json;

namespace AntecChillControl.Services;

/// Update lol
public sealed class UpdateInfo
{
    public required Version Version { get; init; }
    public required string TagName { get; init; }
    public string? Name { get; init; }
    public string? Body { get; init; }
    public required string HtmlUrl { get; init; }
    public DateTimeOffset? PublishedAt { get; init; }
}

public enum UpdateCheckStatus
{
    UpdateAvailable,
    UpToDate,
    NoReleases,
    Error
}

public sealed class UpdateCheckResult
{
    public UpdateCheckStatus Status { get; init; }
    public UpdateInfo? Update { get; init; }
    public string? Error { get; init; }

    public static UpdateCheckResult Available(UpdateInfo update)
        => new() { Status = UpdateCheckStatus.UpdateAvailable, Update = update };

    public static UpdateCheckResult UpToDate()
        => new() { Status = UpdateCheckStatus.UpToDate };

    public static UpdateCheckResult NoReleases()
        => new() { Status = UpdateCheckStatus.NoReleases };

    public static UpdateCheckResult Failed(string error)
        => new() { Status = UpdateCheckStatus.Error, Error = error };
}

public static class UpdateService
{
    public const string Owner = "andreiixedev";
    public const string Repository = "ChillControl";
    public const string ProfileUrl = "https://github.com/andreiixedev";
    public const string ReleasesPageUrl = "https://github.com/andreiixedev/ChillControl/releases";

    private const string LatestReleaseApi =
        "https://api.github.com/repos/andreiixedev/ChillControl/releases/latest";

    private const string ReleasesApi =
        "https://api.github.com/repos/andreiixedev/ChillControl/releases?per_page=10";

    private static readonly HttpClient Http = CreateClient();

    private static HttpClient CreateClient()
    {
        var client = new HttpClient { Timeout = TimeSpan.FromSeconds(12) };
        client.DefaultRequestHeaders.UserAgent.ParseAdd("ChillControl");
        client.DefaultRequestHeaders.Accept.ParseAdd("application/vnd.github+json");
        return client;
    }

    public static async Task<UpdateCheckResult> CheckAsync(
        Version current,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var latest = await GetLatestAsync(cancellationToken).ConfigureAwait(false);
            if (latest is null)
                return UpdateCheckResult.NoReleases();

            return latest.Version > Normalize(current)
                ? UpdateCheckResult.Available(latest)
                : UpdateCheckResult.UpToDate();
        }
        catch (Exception ex)
        {
            return UpdateCheckResult.Failed(ex.Message);
        }
    }

    private static async Task<UpdateInfo?> GetLatestAsync(CancellationToken cancellationToken)
    {
        // Rip Check
        using (var response = await Http.GetAsync(LatestReleaseApi, cancellationToken).ConfigureAwait(false))
        {
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
                var info = ParseRelease(json);
                if (info is not null)
                    return info;
            }
            else if (response.StatusCode != HttpStatusCode.NotFound)
            {
                response.EnsureSuccessStatusCode();
            }
        }

        using (var response = await Http.GetAsync(ReleasesApi, cancellationToken).ConfigureAwait(false))
        {
            response.EnsureSuccessStatusCode();
            var json = await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);

            using var document = JsonDocument.Parse(json);
            if (document.RootElement.ValueKind != JsonValueKind.Array)
                return null;

            UpdateInfo? best = null;
            foreach (var element in document.RootElement.EnumerateArray())
            {
                var info = ParseRelease(element);
                if (info is null)
                    continue;

                if (best is null || info.Version > best.Version)
                    best = info;
            }

            return best;
        }
    }

    private static UpdateInfo? ParseRelease(string json)
    {
        using var document = JsonDocument.Parse(json);
        return document.RootElement.ValueKind == JsonValueKind.Object
            ? ParseRelease(document.RootElement)
            : null;
    }

    private static UpdateInfo? ParseRelease(JsonElement element)
    {
        if (element.ValueKind != JsonValueKind.Object)
            return null;

        if (IsTrue(element, "draft") || IsTrue(element, "prerelease"))
            return null;

        var tag = GetString(element, "tag_name");
        if (string.IsNullOrWhiteSpace(tag))
            return null;

        var version = ParseTag(tag);
        if (version is null)
            return null;

        DateTimeOffset? published = null;
        if (element.TryGetProperty("published_at", out var publishedElement) &&
            publishedElement.ValueKind == JsonValueKind.String &&
            DateTimeOffset.TryParse(publishedElement.GetString(), out var parsed))
        {
            published = parsed;
        }

        return new UpdateInfo
        {
            Version = version,
            TagName = tag,
            Name = GetString(element, "name"),
            Body = GetString(element, "body"),
            HtmlUrl = GetString(element, "html_url") ?? ReleasesPageUrl,
            PublishedAt = published
        };
    }

    private static bool IsTrue(JsonElement element, string property)
        => element.TryGetProperty(property, out var value) && value.ValueKind == JsonValueKind.True;

    private static string? GetString(JsonElement element, string property)
        => element.TryGetProperty(property, out var value) && value.ValueKind == JsonValueKind.String
            ? value.GetString()
            : null;

    /// <summary>Treats a missing build/revision as zero so "2.0.0" equals "2.0.0.0".</summary>
    public static Version Normalize(Version version)
        => new(version.Major, version.Minor, Math.Max(0, version.Build), Math.Max(0, version.Revision));

    private static Version? ParseTag(string tag)
    {
        var cleaned = tag.Trim().TrimStart('v', 'V');

        var cut = cleaned.IndexOfAny(['-', '+']);
        if (cut >= 0)
            cleaned = cleaned[..cut];

        return Version.TryParse(cleaned, out var version) ? Normalize(version) : null;
    }
}
