using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using Microsoft.UI;
using Microsoft.UI.Input;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.Windows.ApplicationModel.Resources;
using Windows.Graphics;

namespace CursorStatePreviewer;

public sealed partial class MainWindow : Window
{
    private readonly AppLocalizer _localizer;

    public ObservableCollection<CursorStateViewModel> States { get; }

    public MainWindow()
    {
        InitializeComponent();
        _localizer = new AppLocalizer();
        States = new(CursorStateDefinition.Create(_localizer));
        ApplyLocalizedText();
        SetWindowIcon();
        AppWindow.Resize(new SizeInt32(1200, 900));
        BuildStateGrid();
    }

    private void ApplyLocalizedText()
    {
        Title = _localizer.Get("WindowTitle");
        PageTitleText.Text = _localizer.Get("PageTitle");
        PageDescriptionText.Text = _localizer.Get("PageDescription");
        PreviewInfoBar.Title = _localizer.Get("PreviewInfoBarTitle");
        PreviewInfoBar.Message = _localizer.Get("PreviewInfoBarMessage");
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
                Text = _localizer.Get("CardHoverHint"),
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
    public static IReadOnlyList<CursorStateViewModel> Create(AppLocalizer resources) =>
    [
        new(resources.Get("CursorArrow"), "Arrow", InputSystemCursorShape.Arrow),
        new(resources.Get("CursorHelp"), "Help", InputSystemCursorShape.Help),
        new(resources.Get("CursorAppStarting"), "AppStarting", InputSystemCursorShape.AppStarting),
        new(resources.Get("CursorWait"), "Wait", InputSystemCursorShape.Wait),
        new(resources.Get("CursorCross"), "Cross", InputSystemCursorShape.Cross),
        new(resources.Get("CursorIBeam"), "IBeam", InputSystemCursorShape.IBeam),
        new(resources.Get("CursorUniversalNo"), "UniversalNo", InputSystemCursorShape.UniversalNo),
        new(resources.Get("CursorSizeNorthSouth"), "SizeNorthSouth", InputSystemCursorShape.SizeNorthSouth),
        new(resources.Get("CursorSizeWestEast"), "SizeWestEast", InputSystemCursorShape.SizeWestEast),
        new(resources.Get("CursorSizeNorthwestSoutheast"), "SizeNorthwestSoutheast", InputSystemCursorShape.SizeNorthwestSoutheast),
        new(resources.Get("CursorSizeNortheastSouthwest"), "SizeNortheastSouthwest", InputSystemCursorShape.SizeNortheastSouthwest),
        new(resources.Get("CursorSizeAll"), "SizeAll", InputSystemCursorShape.SizeAll),
        new(resources.Get("CursorUpArrow"), "UpArrow", InputSystemCursorShape.UpArrow),
        new(resources.Get("CursorHand"), "Hand", InputSystemCursorShape.Hand),
        new(resources.Get("CursorPerson"), "Person", InputSystemCursorShape.Person),
        new(resources.Get("CursorPin"), "Pin", InputSystemCursorShape.Pin)
    ];
}

public sealed class AppLocalizer
{
    private readonly ResourceManager _resourceManager;
    private readonly ResourceMap _resources;
    private readonly ResourceContext _context;

    public AppLocalizer()
    {
        var resourceFile = Path.Combine(AppContext.BaseDirectory, "CursorStatePreviewer.pri");
        _resourceManager = new ResourceManager(resourceFile);
        _context = _resourceManager.CreateResourceContext();
        _resources = _resourceManager.MainResourceMap.GetSubtree("Resources");
    }

    public string Get(string key) => _resources.GetValue(key, _context).ValueAsString;
}
