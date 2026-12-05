using AntecChillControl.Models;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Media;
using Windows.UI;

namespace AntecChillControl.Pages;

public sealed partial class LightingPage : Page
{
    private bool _initializing = true;
    private bool _applyingPreset;

    public LightingPage()
    {
        InitializeComponent();
        Loaded += OnLoaded;
    }

    private App App => (App)Application.Current;

    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        var s = App.Settings.Current;

        LedToggle.IsOn = s.LedEnabled;
        RedSlider.Value = s.LedR;
        GreenSlider.Value = s.LedG;
        BlueSlider.Value = s.LedB;

        UpdatePreview();
        _initializing = false;
    }

    private void UpdatePreview()
    {
        var r = (byte)Math.Clamp(RedSlider.Value, 0, 255);
        var g = (byte)Math.Clamp(GreenSlider.Value, 0, 255);
        var b = (byte)Math.Clamp(BlueSlider.Value, 0, 255);

        RedValue.Text = r.ToString();
        GreenValue.Text = g.ToString();
        BlueValue.Text = b.ToString();

        LedPreview.Background = new SolidColorBrush(Color.FromArgb(255, r, g, b));
    }

    private void Persist(Action<AppSettings> mutate)
    {
        App.Settings.Update(mutate);
        App.Device.RequestSettingsPush();
    }

    private void LedToggle_Toggled(object sender, RoutedEventArgs e)
    {
        if (_initializing)
            return;

        var value = LedToggle.IsOn;
        Persist(s => s.LedEnabled = value);
    }

    private void RgbSlider_ValueChanged(object sender, RangeBaseValueChangedEventArgs e)
    {
        if (_initializing || _applyingPreset)
            return;

        UpdatePreview();

        var r = (int)Math.Round(RedSlider.Value);
        var g = (int)Math.Round(GreenSlider.Value);
        var b = (int)Math.Round(BlueSlider.Value);

        // LED on. Led off
        var enabled = r + g + b > 0;

        Persist(s =>
        {
            s.LedR = r;
            s.LedG = g;
            s.LedB = b;
            s.LedEnabled = enabled;
        });

        if (LedToggle.IsOn != enabled)
            LedToggle.IsOn = enabled;
    }

    private void PresetAntec_Click(object sender, RoutedEventArgs e) => ApplyPreset(25, 25, 255);
    private void PresetWhite_Click(object sender, RoutedEventArgs e) => ApplyPreset(255, 255, 255);
    private void PresetRed_Click(object sender, RoutedEventArgs e) => ApplyPreset(255, 0, 0);
    private void PresetGreen_Click(object sender, RoutedEventArgs e) => ApplyPreset(0, 255, 0);

    private void PresetOff_Click(object sender, RoutedEventArgs e) => ApplyPreset(0, 0, 0);

    private void ApplyPreset(int r, int g, int b)
    {
        // Suppress THE LEDDDDDDDDDDDDDDD
        _applyingPreset = true;
        try
        {
            RedSlider.Value = r;
            GreenSlider.Value = g;
            BlueSlider.Value = b;
        }
        finally
        {
            _applyingPreset = false;
        }

        UpdatePreview();

        var enabled = r + g + b > 0;

        Persist(s =>
        {
            s.LedR = r;
            s.LedG = g;
            s.LedB = b;
            s.LedEnabled = enabled;
        });

        if (LedToggle.IsOn != enabled)
            LedToggle.IsOn = enabled;
    }
}
