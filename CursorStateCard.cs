using System.Numerics;
using Microsoft.UI.Input;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;

namespace CursorStatePreviewer;

public sealed class CursorStateCard : ContentControl
{
    private InputCursor? _cursor;
    private readonly ThemeShadow _hoverShadow = new();
    private Brush? _normalBackground;
    private Brush? _normalBorderBrush;
    private Thickness _normalBorderThickness;

    public CursorStateCard()
    {
        PointerEntered += OnPointerEntered;
        PointerExited += OnPointerExited;
    }

    private void OnPointerEntered(object sender, PointerRoutedEventArgs e)
    {
        if (Tag is not CursorStateViewModel state)
        {
            return;
        }

        _cursor ??= InputSystemCursor.Create(state.CursorShape);
        ProtectedCursor = _cursor;
        _normalBackground ??= Background;
        _normalBorderBrush ??= BorderBrush;
        _normalBorderThickness = BorderThickness;
        Background = (Brush)Application.Current.Resources["StateCardHoverBackgroundBrush"];
        BorderBrush = (Brush)Application.Current.Resources["StateCardHoverBorderBrush"];
        BorderThickness = new Thickness(2);
        Shadow = _hoverShadow;
        Translation = new Vector3(0, 0, 40);
    }

    private void OnPointerExited(object sender, PointerRoutedEventArgs e)
    {
        ProtectedCursor = null;
        Background = _normalBackground;
        BorderBrush = _normalBorderBrush;
        BorderThickness = _normalBorderThickness;
        Shadow = null;
        Translation = Vector3.Zero;
    }
}
