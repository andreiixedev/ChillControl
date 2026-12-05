using AntecChillControl.Services;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Windows.UI;

namespace AntecChillControl.Pages;

public sealed partial class SystemInfoPage : Page
{
    private bool _loadedOnce;

    public SystemInfoPage()
    {
        InitializeComponent();
        Loaded += OnLoaded;
    }

    private async void OnLoaded(object sender, RoutedEventArgs e)
    {
        if (_loadedOnce)
            return;

        _loadedOnce = true;
        await RefreshAsync();
    }

    private async void RefreshButton_Click(object sender, RoutedEventArgs e)
    {
        await RefreshAsync();
    }

    private async Task RefreshAsync()
    {
        RefreshButton.IsEnabled = false;
        LoadingRing.IsActive = true;
        ErrorBar.IsOpen = false;

        try
        {
            var sections = await App.Current.SystemInfo.CollectAsync();
            SectionsPanel.Children.Clear();

            if (sections.Count == 0)
            {
                ErrorBar.Message = "No hardware information could be read on this system.";
                ErrorBar.IsOpen = true;
                return;
            }

            foreach (var section in sections)
                SectionsPanel.Children.Add(BuildSectionCard(section));
        }
        catch (Exception ex)
        {
            ErrorBar.Message = ex.Message;
            ErrorBar.IsOpen = true;
        }
        finally
        {
            LoadingRing.IsActive = false;
            RefreshButton.IsEnabled = true;
        }
    }

    private static Border BuildSectionCard(SystemInfoSection section)
    {
        var content = new StackPanel { Spacing = 10 };

        var header = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            Spacing = 8
        };

        header.Children.Add(new FontIcon
        {
            Glyph = section.Glyph,
            FontSize = 16,
            Foreground = Brush("TextFillColorSecondaryBrush", Color.FromArgb(255, 128, 128, 128))
        });

        header.Children.Add(new TextBlock
        {
            Text = section.Title,
            FontSize = 15,
            FontWeight = Microsoft.UI.Text.FontWeights.SemiBold,
            VerticalAlignment = VerticalAlignment.Center
        });

        content.Children.Add(header);

        var grid = new Grid { ColumnSpacing = 16, RowSpacing = 6 };
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

        var row = 0;
        foreach (var item in section.Items)
        {
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

            var label = new TextBlock
            {
                Text = item.Name,
                FontSize = 12,
                Foreground = Brush("TextFillColorTertiaryBrush", Color.FromArgb(255, 128, 128, 128)),
                VerticalAlignment = VerticalAlignment.Center
            };
            Grid.SetRow(label, row);
            Grid.SetColumn(label, 0);

            var value = new TextBlock
            {
                Text = item.Value,
                FontSize = 13,
                TextWrapping = TextWrapping.Wrap,
                IsTextSelectionEnabled = true,
                VerticalAlignment = VerticalAlignment.Center
            };
            Grid.SetRow(value, row);
            Grid.SetColumn(value, 1);

            grid.Children.Add(label);
            grid.Children.Add(value);
            row++;
        }

        content.Children.Add(grid);

        return new Border
        {
            Padding = new Thickness(18, 16, 18, 16),
            CornerRadius = new CornerRadius(12),
            Background = Brush("CardBackgroundFillColorDefaultBrush", Color.FromArgb(255, 32, 32, 32)),
            BorderBrush = Brush("CardStrokeColorDefaultBrush", Color.FromArgb(255, 64, 64, 64)),
            BorderThickness = new Thickness(1),
            Child = content
        };
    }

    private static Brush Brush(string key, Color fallback)
    {
        try
        {
            if (Application.Current.Resources[key] is Brush brush)
                return brush;
        }
        catch
        {
            // Fall through.
        }

        return new SolidColorBrush(fallback);
    }
}
