using System.Diagnostics;
using AntecChillControl.Services;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace AntecChillControl.Controls;

/// Check the updates lol
public static class UpdateDialog
{
    public static async Task ShowAsync(XamlRoot xamlRoot, UpdateInfo update, Version current)
    {
        var body = string.IsNullOrWhiteSpace(update.Body)
            ? "A new version of ChillControl is available."
            : update.Body.Trim();

        if (body.Length > 6000)
            body = body[..6000] + "\n…";

        var panel = new StackPanel { Spacing = 12 };

        panel.Children.Add(new TextBlock
        {
            Text = $"Current version: {Format(current)}\nLatest version: {Format(update.Version)}",
            TextWrapping = TextWrapping.Wrap
        });

        if (!string.IsNullOrWhiteSpace(update.Name))
        {
            panel.Children.Add(new TextBlock
            {
                Text = update.Name,
                FontWeight = Microsoft.UI.Text.FontWeights.SemiBold,
                TextWrapping = TextWrapping.Wrap
            });
        }

        panel.Children.Add(new TextBlock
        {
            Text = body,
            TextWrapping = TextWrapping.Wrap,
            IsTextSelectionEnabled = true
        });

        if (update.PublishedAt is { } published)
        {
            panel.Children.Add(new TextBlock
            {
                Text = $"Published {published.LocalDateTime:yyyy-MM-dd}",
                Opacity = 0.7,
                TextWrapping = TextWrapping.Wrap
            });
        }

        var dialog = new ContentDialog
        {
            XamlRoot = xamlRoot,
            Title = "Update available",
            Content = new ScrollViewer
            {
                Content = panel,
                MaxHeight = 420,
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto
            },
            PrimaryButtonText = "Download",
            CloseButtonText = "Later",
            DefaultButton = ContentDialogButton.Primary
        };

        var result = await dialog.ShowAsync();
        if (result == ContentDialogResult.Primary)
            OpenUrl(update.HtmlUrl);
    }

    public static void OpenUrl(string url)
    {
        try
        {
            Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
        }
        catch
        {
            // Opening the browser is best effort. :)
        }
    }

    public static string Format(Version version)
        => $"{version.Major}.{version.Minor}.{Math.Max(0, version.Build)}";
}
