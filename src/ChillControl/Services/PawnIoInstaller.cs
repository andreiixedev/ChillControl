using System.Diagnostics;
using System.Net.Http;
using System.Security.Cryptography;

namespace AntecChillControl.Services;

/// <summary>Outcome of a PawnIO download/installation attempt.</summary>
public sealed record PawnIoInstallResult(bool Success, string Message);

/// <summary>
/// Downloads and installs the signed PawnIO kernel driver, which is what gives
/// ChillControl access to the CPU thermal sensor.
///
/// The setup is taken from the official PawnIO release and verified against a
/// pinned SHA-256 hash before it is executed, so a corrupted or tampered
/// download is never run. When the installer already ships a
/// <c>PawnIO_setup.exe</c> next to the application (portable or installed
/// build) that local copy is used instead of downloading it again.
/// </summary>
public static class PawnIoInstaller
{
    public const string Version = "2.2.0";

    private const string DownloadUrl =
        "https://github.com/namazso/PawnIO.Setup/releases/download/2.2.0/PawnIO_setup.exe";

    private const string ExpectedSha256 =
        "1F519A22E47187F70A1379A48CA604981C4FCF694F4E65B734AAA74A9FBA3032";

    private const long ExpectedSize = 3_410_960;

    public static bool IsInstalled => PawnIoDevice.IsInstalled;

    public static Version? InstalledVersion => PawnIoDevice.InstalledVersion;

    /// <summary>
    /// Ensures the driver is installed. Reports progress as human-readable
    /// text ("Downloading...", "Installing...").
    /// </summary>
    public static async Task<PawnIoInstallResult> InstallAsync(
        IProgress<string>? progress = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            if (PawnIoDevice.IsInstalled)
            {
                var present = PawnIoDevice.InstalledVersion?.ToString() ?? Version;
                return new PawnIoInstallResult(
                    true,
                    $"PawnIO {present} is already installed. CPU temperature is read directly from the processor.");
            }

            var setupPath = FindBundledSetup();
            var cameFromDownload = false;

            if (setupPath is null)
            {
                progress?.Report($"Downloading PawnIO {Version}...");

                setupPath = Path.Combine(
                    Path.GetTempPath(),
                    "ChillControl",
                    $"PawnIO_setup_{Version}.exe");

                Directory.CreateDirectory(Path.GetDirectoryName(setupPath)!);
                await DownloadAsync(setupPath, progress, cancellationToken)
                    .ConfigureAwait(false);
                cameFromDownload = true;
            }

            if (!await HasExpectedHashAsync(setupPath, cancellationToken).ConfigureAwait(false))
            {
                TryDelete(setupPath);
                return new PawnIoInstallResult(
                    false,
                    "The PawnIO setup file failed its integrity check and was not run. " +
                    "Download it manually from https://pawnio.eu/ and install it.");
            }

            progress?.Report($"Installing PawnIO {Version}...");

            var exitCode = await RunSetupAsync(setupPath, cancellationToken).ConfigureAwait(false);

            // The uninstall registry entry can lag behind the process exit.
            var installed = false;
            for (var attempt = 0; attempt < 20; attempt++)
            {
                if (PawnIoDevice.IsInstalled)
                {
                    installed = true;
                    break;
                }

                await Task.Delay(250, cancellationToken).ConfigureAwait(false);
            }

            if (!installed)
            {
                return new PawnIoInstallResult(
                    false,
                    $"The PawnIO setup returned code {exitCode} and the driver was not registered. " +
                    "Restart Windows and try again, or install PawnIO manually from https://pawnio.eu/.");
            }

            if (cameFromDownload)
                progress?.Report("PawnIO installed.");

            var version = PawnIoDevice.InstalledVersion?.ToString() ?? Version;
            return new PawnIoInstallResult(
                true,
                $"PawnIO {version} is installed. CPU temperature is now read directly from the processor.");
        }
        catch (OperationCanceledException)
        {
            return new PawnIoInstallResult(false, "The PawnIO installation was cancelled.");
        }
        catch (HttpRequestException ex)
        {
            return new PawnIoInstallResult(
                false,
                "PawnIO could not be downloaded. Check the Internet connection and try again. " +
                $"({ex.Message})");
        }
        catch (Exception ex)
        {
            return new PawnIoInstallResult(
                false,
                $"PawnIO could not be installed: {ex.Message}");
        }
    }

    private static string? FindBundledSetup()
    {
        var candidate = Path.Combine(AppContext.BaseDirectory, "PawnIO_setup.exe");
        return File.Exists(candidate) ? candidate : null;
    }

    private static async Task DownloadAsync(
        string destination,
        IProgress<string>? progress,
        CancellationToken cancellationToken)
    {
        using var client = new HttpClient { Timeout = TimeSpan.FromMinutes(5) };
        using var response = await client
            .GetAsync(DownloadUrl, HttpCompletionOption.ResponseHeadersRead, cancellationToken)
            .ConfigureAwait(false);

        response.EnsureSuccessStatusCode();

        var total = response.Content.Headers.ContentLength ?? ExpectedSize;
        var temporary = destination + ".download";

        try
        {
            await using (var source = await response.Content
                .ReadAsStreamAsync(cancellationToken).ConfigureAwait(false))
            await using (var target = new FileStream(
                temporary, FileMode.Create, FileAccess.Write, FileShare.None))
            {
                var buffer = new byte[81_920];
                long received = 0;
                int read;
                var lastPercent = -1;

                while ((read = await source.ReadAsync(buffer, cancellationToken)
                           .ConfigureAwait(false)) > 0)
                {
                    await target.WriteAsync(buffer.AsMemory(0, read), cancellationToken)
                        .ConfigureAwait(false);

                    received += read;
                    var percent = total > 0 ? (int)(received * 100 / total) : 0;
                    if (percent != lastPercent)
                    {
                        lastPercent = percent;
                        progress?.Report($"Downloading PawnIO {Version}... {percent}%");
                    }
                }
            }

            File.Move(temporary, destination, overwrite: true);
        }
        catch
        {
            TryDelete(temporary);
            throw;
        }
    }

    private static async Task<bool> HasExpectedHashAsync(
        string path,
        CancellationToken cancellationToken)
    {
        await using var stream = new FileStream(
            path, FileMode.Open, FileAccess.Read, FileShare.Read);
        var hash = await SHA256.HashDataAsync(stream, cancellationToken).ConfigureAwait(false);
        var text = Convert.ToHexString(hash);
        return string.Equals(text, ExpectedSha256, StringComparison.OrdinalIgnoreCase);
    }

    private static async Task<int> RunSetupAsync(
        string setupPath,
        CancellationToken cancellationToken)
    {
        var startInfo = new ProcessStartInfo(setupPath)
        {
            UseShellExecute = false,
            CreateNoWindow = true
        };
        startInfo.ArgumentList.Add("-install");
        startInfo.ArgumentList.Add("-silent");

        using var process = Process.Start(startInfo);
        if (process is null)
            return -1;

        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(TimeSpan.FromMinutes(3));

        try
        {
            await process.WaitForExitAsync(timeout.Token).ConfigureAwait(false);
        }
        catch (OperationCanceledException)
        {
            try
            {
                process.Kill(entireProcessTree: true);
            }
            catch
            {
                // Best effort.
            }

            if (cancellationToken.IsCancellationRequested)
                throw;

            return -1;
        }

        return process.ExitCode;
    }

    private static void TryDelete(string path)
    {
        try
        {
            if (File.Exists(path))
                File.Delete(path);
        }
        catch
        {
            // A leftover temporary file is harmless.
        }
    }
}
