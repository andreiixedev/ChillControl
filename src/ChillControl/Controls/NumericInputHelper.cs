using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;

namespace AntecChillControl.Controls;

/// I sick to this
public static class NumericInputHelper
{
    public static void EnableClickAwayDeselect(Page page)
    {
        page.UseSystemFocusVisuals = false;

        page.AddHandler(
            UIElement.PointerPressedEvent,
            new PointerEventHandler((_, e) => OnPointerPressed(page, e)),
            handledEventsToo: true);
    }

    private static void OnPointerPressed(Page page, PointerRoutedEventArgs e)
    {
        if (e.OriginalSource is not DependencyObject source)
            return;

        if (FindAncestor<NumericBox>(source) is not null)
            return;

        if (FocusManager.GetFocusedElement(page.XamlRoot) is not TextBox textBox)
            return;

        if (FindAncestor<NumericBox>(textBox) is { } box)
            box.CommitEdit();
        else
            textBox.Select(textBox.Text.Length, 0);

        // Move focus away when the click landed on the content 
        if (IsPassiveTarget(source))
            page.Focus(FocusState.Programmatic);
    }

    private static bool IsPassiveTarget(DependencyObject source)
    {
        DependencyObject? node = source;
        while (node is not null)
        {
            if (node is Page)
                return true;

            if (node is NumericBox)
                return false;

            if (node is Control control && control is not ScrollViewer)
                return false;

            node = VisualTreeHelper.GetParent(node);
        }

        return true;
    }

    private static T? FindAncestor<T>(DependencyObject? node) where T : DependencyObject
    {
        while (node is not null)
        {
            if (node is T match)
                return match;

            node = VisualTreeHelper.GetParent(node);
        }

        return null;
    }
}
