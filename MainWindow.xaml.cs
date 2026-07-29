using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using Microsoft.UI;
using Microsoft.UI.Input;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Windows.Graphics;

namespace CursorStatePreviewer;

public sealed partial class MainWindow : Window
{
    public ObservableCollection<CursorStateViewModel> States { get; } = new(CursorStateDefinition.All);

    public MainWindow()
    {
        InitializeComponent();
        SetWindowIcon();
        AppWindow.Resize(new SizeInt32(1200, 900));
        BuildStateGrid();
    }

    private void SetWindowIcon()
    {
        var iconPath = Path.Combine(AppContext.BaseDirectory, "Assets", "CursorStatePreviewer.ico");

        if (File.Exists(iconPath))
        {
            try
            {
                AppWindow.SetIcon(iconPath);
            }
            catch (Exception exception)
            {
                Debug.WriteLine($"Unable to set the window icon: {exception}");
            }
        }
    }

    private void BuildStateGrid()
    {
        for (var index = 0; index < 4; index++)
        {
            StateGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            StateGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        }

        for (var index = 0; index < States.Count; index++)
        {
            var state = States[index];
            var content = new StackPanel { Spacing = 5, VerticalAlignment = VerticalAlignment.Center };
            content.Children.Add(new TextBlock
            {
                Text = state.DisplayName,
                FontSize = 17,
                FontWeight = FontWeights.SemiBold
            });
            content.Children.Add(new TextBlock { Text = state.WindowsState, Opacity = 0.65 });
            content.Children.Add(new TextBlock
            {
                Text = "移入此区域即可切换",
                FontSize = 12,
                Foreground = new SolidColorBrush(Colors.ForestGreen)
            });

            var card = new CursorStateCard { Tag = state, Content = content };
            Grid.SetRow(card, index / 4);
            Grid.SetColumn(card, index % 4);
            StateGrid.Children.Add(card);
        }
    }
}

public sealed class CursorStateViewModel
{
    public CursorStateViewModel(string displayName, string windowsState, InputSystemCursorShape cursorShape)
    {
        DisplayName = displayName;
        WindowsState = windowsState;
        CursorShape = cursorShape;
    }

    public string DisplayName { get; set; }
    public string WindowsState { get; set; }
    public InputSystemCursorShape CursorShape { get; set; }
}

public static class CursorStateDefinition
{
    public static IReadOnlyList<CursorStateViewModel> All { get; } =
    [
        new("正常选择", "Arrow", InputSystemCursorShape.Arrow),
        new("帮助选择", "Help", InputSystemCursorShape.Help),
        new("后台运行", "AppStarting", InputSystemCursorShape.AppStarting),
        new("忙", "Wait", InputSystemCursorShape.Wait),
        new("精确选择", "Cross", InputSystemCursorShape.Cross),
        new("文本选择", "IBeam", InputSystemCursorShape.IBeam),
        new("不可用", "UniversalNo", InputSystemCursorShape.UniversalNo),
        new("垂直调整大小", "SizeNorthSouth", InputSystemCursorShape.SizeNorthSouth),
        new("水平调整大小", "SizeWestEast", InputSystemCursorShape.SizeWestEast),
        new("对角调整 NW-SE", "SizeNorthwestSoutheast", InputSystemCursorShape.SizeNorthwestSoutheast),
        new("对角调整 NE-SW", "SizeNortheastSouthwest", InputSystemCursorShape.SizeNortheastSouthwest),
        new("移动", "SizeAll", InputSystemCursorShape.SizeAll),
        new("向上选择", "UpArrow", InputSystemCursorShape.UpArrow),
        new("链接选择", "Hand", InputSystemCursorShape.Hand),
        new("人物选择", "Person", InputSystemCursorShape.Person),
        new("位置选择", "Pin", InputSystemCursorShape.Pin)
    ];
}
