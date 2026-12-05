using System.Globalization;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Windows.Foundation;

namespace AntecChillControl.Controls;

/// PLS NOW Better to work this
public sealed partial class NumericBox : UserControl
{
    public NumericBox()
    {
        InitializeComponent();
        UpdateHeader();
        UpdateText();
        UpdateButtonStates();
    }

    /// <summary>Raised after the committed value changes.</summary>
    public event TypedEventHandler<NumericBox, NumericBoxValueChangedEventArgs>? ValueChanged;

    public static readonly DependencyProperty ValueProperty = DependencyProperty.Register(
        nameof(Value),
        typeof(double),
        typeof(NumericBox),
        new PropertyMetadata(0d, OnValuePropertyChanged));

    public double Value
    {
        get => (double)GetValue(ValueProperty);
        set => SetValue(ValueProperty, Coerce(value));
    }

    public static readonly DependencyProperty MinimumProperty = DependencyProperty.Register(
        nameof(Minimum),
        typeof(double),
        typeof(NumericBox),
        new PropertyMetadata(0d, OnRangePropertyChanged));

    public double Minimum
    {
        get => (double)GetValue(MinimumProperty);
        set => SetValue(MinimumProperty, value);
    }

    public static readonly DependencyProperty MaximumProperty = DependencyProperty.Register(
        nameof(Maximum),
        typeof(double),
        typeof(NumericBox),
        new PropertyMetadata(100d, OnRangePropertyChanged));

    public double Maximum
    {
        get => (double)GetValue(MaximumProperty);
        set => SetValue(MaximumProperty, value);
    }

    public static readonly DependencyProperty SmallChangeProperty = DependencyProperty.Register(
        nameof(SmallChange),
        typeof(double),
        typeof(NumericBox),
        new PropertyMetadata(1d, OnRangePropertyChanged));

    public double SmallChange
    {
        get => (double)GetValue(SmallChangeProperty);
        set => SetValue(SmallChangeProperty, value);
    }

    public static readonly DependencyProperty HeaderProperty = DependencyProperty.Register(
        nameof(Header),
        typeof(string),
        typeof(NumericBox),
        new PropertyMetadata(string.Empty, OnHeaderPropertyChanged));

    public string Header
    {
        get => (string)GetValue(HeaderProperty);
        set => SetValue(HeaderProperty, value);
    }

    public static readonly DependencyProperty DecimalPlacesProperty = DependencyProperty.Register(
        nameof(DecimalPlaces),
        typeof(int),
        typeof(NumericBox),
        new PropertyMetadata(0, OnFormatPropertyChanged));

    public int DecimalPlaces
    {
        get => (int)GetValue(DecimalPlacesProperty);
        set => SetValue(DecimalPlacesProperty, value);
    }

    /// <summary>Commits the text currently in the editor and removes any text selection.</summary>
    public void CommitEdit()
    {
        Commit();
        Input.Select(Input.Text.Length, 0);
    }

    private static void OnValuePropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var box = (NumericBox)d;
        box.UpdateText();
        box.UpdateButtonStates();
        box.ValueChanged?.Invoke(box, new NumericBoxValueChangedEventArgs((double)e.OldValue, (double)e.NewValue));
    }

    private static void OnRangePropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        ((NumericBox)d).UpdateButtonStates();
    }

    private static void OnHeaderPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        ((NumericBox)d).UpdateHeader();
    }

    private static void OnFormatPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var box = (NumericBox)d;
        box.UpdateText();
        box.UpdateButtonStates();
    }

    private void UpdateHeader()
    {
        if (HeaderText is null)
            return;

        var header = Header ?? string.Empty;
        HeaderText.Text = header;
        HeaderText.Visibility = string.IsNullOrWhiteSpace(header) ? Visibility.Collapsed : Visibility.Visible;
    }

    private void UpdateText()
    {
        if (Input is null)
            return;

        Input.Text = Format(Value);
    }

    private void UpdateButtonStates()
    {
        if (UpButton is null || DownButton is null)
            return;

        UpButton.IsEnabled = Value < Maximum;
        DownButton.IsEnabled = Value > Minimum;
    }

    private string Format(double value)
    {
        var places = Math.Clamp(DecimalPlaces, 0, 6);
        return places == 0
            ? Math.Round(value, MidpointRounding.AwayFromZero).ToString("0", CultureInfo.CurrentCulture)
            : value.ToString("F" + places, CultureInfo.CurrentCulture);
    }

    private double Coerce(double value)
    {
        var min = Math.Min(Minimum, Maximum);
        var max = Math.Max(Minimum, Maximum);

        if (double.IsNaN(value) || double.IsInfinity(value))
            value = min;

        value = Math.Clamp(value, min, max);

        var places = Math.Clamp(DecimalPlaces, 0, 6);
        return Math.Round(value, places, MidpointRounding.AwayFromZero);
    }

    private void Commit()
    {
        var text = Input.Text?.Trim() ?? string.Empty;
        if (TryParse(text, out var parsed))
        {
            Value = Coerce(parsed);
            UpdateText();
        }
        else
        {
            UpdateText();
        }
    }

    private static bool TryParse(string text, out double value)
    {
        return double.TryParse(text, NumberStyles.Float, CultureInfo.CurrentCulture, out value)
               || double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out value);
    }

    private void Step(double direction)
    {
        Commit();

        var step = SmallChange > 0 ? SmallChange : 1;
        Value = Coerce(Value + direction * step);
        UpdateText();
    }

    private void Input_GotFocus(object sender, RoutedEventArgs e)
    {
        FocusUnderline.Visibility = Visibility.Visible;
        // Never select the whole value: place the caret at the end instead. Ummm...
        Input.Select(Input.Text.Length, 0);
    }

    private void Input_LostFocus(object sender, RoutedEventArgs e)
    {
        FocusUnderline.Visibility = Visibility.Collapsed;
        Commit();
    }

    private void Input_TextChanged(object sender, TextChangedEventArgs e)
    {
        // Uh.. parsing happens on commit (Enter, focus loss, spin buttons, click-away).
    }

    private void Input_KeyDown(object sender, KeyRoutedEventArgs e)
    {
        switch (e.Key)
        {
            case Windows.System.VirtualKey.Enter:
                Commit();
                Input.Select(Input.Text.Length, 0);
                e.Handled = true;
                break;

            case Windows.System.VirtualKey.Up:
                Step(1);
                e.Handled = true;
                break;

            case Windows.System.VirtualKey.Down:
                Step(-1);
                e.Handled = true;
                break;

            case Windows.System.VirtualKey.Escape:
                UpdateText();
                Input.Select(Input.Text.Length, 0);
                e.Handled = true;
                break;
        }
    }

    private void UpButton_Click(object sender, RoutedEventArgs e) => Step(1);

    private void DownButton_Click(object sender, RoutedEventArgs e) => Step(-1);
}

public sealed class NumericBoxValueChangedEventArgs : EventArgs
{
    public NumericBoxValueChangedEventArgs(double oldValue, double newValue)
    {
        OldValue = oldValue;
        NewValue = newValue;
    }

    public double OldValue { get; }

    public double NewValue { get; }
}
