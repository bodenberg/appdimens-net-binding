using System.Runtime.InteropServices.WindowsRuntime;
using AppDimens.Net;
using AppDimens.Net.Code.Fluid;
using AppDimens.Net.Code.Percent;
using AppDimens.Net.Code.Scaled;
using AppDimens.Net.Core;
using AppDimens.Net.WinUI;
using AppDimens.Samples;
using Microsoft.UI;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Imaging;
using Windows.Foundation;
using Windows.Graphics;
using Windows.Graphics.Imaging;

namespace AppDimens.WinUI.Sample;

public sealed partial class MainWindow : Window
{
    private readonly SampleState _state = new();
    private readonly WinUIWindowDimensScope _window;
    private readonly List<(SampleRow Row, TextBlock Value, Border Bar)> _rows = [];
    private readonly List<(FrameworkElement Text, double Size)> _texts = [];
    private bool _filling = true;

    public MainWindow()
    {
        _window = AppDimensWinUI.Initialize(this);   // before InitializeComponent: the XAML already uses it
        InitializeComponent();
        BoxSlider.Minimum = SampleResize.MinWidth;
        BoxSlider.Maximum = SampleResize.MaxWidth;
        BoxSlider.Value = 280;

        ApplyFontScale();
        Translate();
        AppDimensWinUI.Changed += OnWindowChanged;   // {ad:…} values update alone; sizes set in code are set again here
        Closed += (_, _) => { AppDimensWinUI.Changed -= OnWindowChanged; AppDimensWinUI.Detach(); };
        Root.Loaded += (_, _) => { _window.Refresh(); Refresh(); };
    }

    private void OnWindowChanged(object? sender, EventArgs e) => Refresh();

    /// <summary>
    /// WinUI multiplies every FontSize by the text size of Windows, so an app normally leaves the scope at 1 and does
    /// nothing. This sample has its own slider: it puts the scale in the scope and turns the automatic one off
    /// (<c>IsTextScaleFactorEnabled="False"</c>), so that it is applied once.
    /// </summary>
    private void ApplyFontScale()
    {
        _window.FontScale = _state.FontScale;
        _window.Refresh();
    }

    // ── choices ─────────────────────────────────────────────────────────────

    private void OnChoice(object sender, RoutedEventArgs e)
    {
        if (_filling) return;
        _state.StrategyIndex = Math.Max(0, StrategyBox.SelectedIndex);
        _state.ScreenIndex = Math.Max(0, ScreenBox.SelectedIndex);
        var portuguese = PortugueseBox.IsChecked == true;
        if (portuguese == _state.Portuguese) { Refresh(); return; }
        _state.Portuguese = portuguese;
        Translate();
    }

    private void OnFontScale(object sender, RangeBaseValueChangedEventArgs e)
    {
        if (_filling) return;
        _state.FontScale = (float)e.NewValue;
        ApplyFontScale();
        Refresh();
    }

    private void OnBoxWidth(object sender, RangeBaseValueChangedEventArgs e)
    {
        if (!_filling) DrawBox(_state.Context(_window));
    }

    // ── texts ───────────────────────────────────────────────────────────────

    private void Translate()
    {
        _filling = true;
        StrategyBox.ItemsSource = SampleState.StrategyNames();
        StrategyBox.SelectedIndex = _state.StrategyIndex;
        ScreenBox.ItemsSource = _state.ScreenNames();
        ScreenBox.SelectedIndex = _state.ScreenIndex;
        PortugueseBox.IsChecked = _state.Portuguese;
        FontScaleSlider.Value = _state.FontScale;
        _filling = false;

        _texts.Clear();
        SetText(Subtitle, SampleLabels.Subtitle, 11);
        _texts.Add((Metrics, 11));
        SetText(StrategyLabel, SampleLabels.Strategy, 10);
        SetText(ScreenLabel, SampleLabels.Screen, 10);
        SetText(FontScaleLabel, SampleLabels.FontScale, 10);
        SetText(PreviewTitle, SampleLabels.Preview, 13);
        SetText(ResizeTitle, SampleLabels.Resize, 13);
        SetText(ResizeHint, SampleLabels.ResizeHint, 10);
        SetText(XamlTitle, SampleLabels.Xaml, 13);
        foreach (var control in new Control[] { StrategyBox, ScreenBox, PortugueseBox }) _texts.Add((control, 11));
        CardTitle.Text = _state.Text(SampleLabels.CardTitle);
        CardBody.Text = _state.Text(SampleLabels.CardBody);
        CardButton.Content = _state.Text(SampleLabels.CardButton);
        BoxText.Text = _state.Text(SampleLabels.ResizeSentence);

        BuildCatalog();
        Refresh();
    }

    private void SetText(TextBlock block, SampleText text, double size)
    {
        block.Text = _state.Text(text);
        _texts.Add((block, size));
    }

    private void BuildCatalog()
    {
        _rows.Clear();
        Catalog.Children.Clear();
        foreach (var section in SampleCatalog.Sections)
        {
            var panel = new StackPanel();
            var title = new TextBlock { Style = (Style)Application.Current.Resources["Heading"] };
            var text = new TextBlock { TextWrapping = TextWrapping.Wrap, Foreground = Resource("TextSoft") };
            SetText(title, section.Title, 13);
            SetText(text, section.Text, 10);
            panel.Children.Add(title);
            panel.Children.Add(text);
            if (section.Source is { } source)
            {
                var code = new TextBlock { Text = source, FontFamily = Mono, TextWrapping = TextWrapping.Wrap, IsTextSelectionEnabled = true };
                _texts.Add((code, 9));
                panel.Children.Add(new Expander
                {
                    Header = source == SampleCustom.JsonSource ? "appdimens-strategies.json" : "C#",
                    Content = code, HorizontalAlignment = HorizontalAlignment.Stretch, HorizontalContentAlignment = HorizontalAlignment.Left,
                    Margin = new Thickness(0, 4, 0, 0),
                });
            }
            foreach (var row in section.Rows) panel.Children.Add(BuildRow(row));
            Catalog.Children.Add(new Border
            {
                Child = panel, Background = new SolidColorBrush(Colors.White), BorderBrush = Resource("Line"),
                BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(8), Padding = new Thickness(12),
            });
        }
    }

    private Grid BuildRow(SampleRow row)
    {
        var code = new TextBlock { Text = row.Code, FontFamily = Mono, TextWrapping = TextWrapping.Wrap };
        var note = new TextBlock { Text = _state.Text(row.Note), Foreground = Resource("TextSoft"), TextWrapping = TextWrapping.Wrap };
        var value = new TextBlock { FontWeight = FontWeights.SemiBold, Margin = new Thickness(8, 0, 0, 0) };
        var bar = new Border { Background = Resource("Bar"), Height = 4, HorizontalAlignment = HorizontalAlignment.Left, Margin = new Thickness(0, 2, 0, 0) };
        _texts.Add((code, 11));
        _texts.Add((note, 10));
        _texts.Add((value, 11));
        _rows.Add((row, value, bar));

        var grid = new Grid { Margin = new Thickness(0, 6, 0, 0) };
        grid.ColumnDefinitions.Add(new ColumnDefinition());
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        Grid.SetColumn(value, 1);
        grid.Children.Add(new StackPanel { Children = { code, note, bar } });
        grid.Children.Add(value);
        return grid;
    }

    // ── sizes ───────────────────────────────────────────────────────────────

    /// <summary>Sets every size that comes from code. Runs after each change of the window, the screen or a choice.</summary>
    private void Refresh()
    {
        var context = _state.Context(_window);
        foreach (var (text, size) in _texts)
        {
            if (text is TextBlock block) { block.FontSize = size.FSsp(); block.IsTextScaleFactorEnabled = false; }
            else if (text is Control control) { control.FontSize = size.FSsp(); control.IsTextScaleFactorEnabled = false; }
        }

        Metrics.Text = SampleCatalog.Describe(context, _state.Portuguese);
        foreach (var (row, value, bar) in _rows)
        {
            value.Text = row.Format(context);
            bar.Width = row.Unit == "dp" ? Math.Min(row.Value(context), 200) : 0;
        }
        DrawCard(SampleCard.Measure(_state.Strategy, context));
        DrawBox(context);
        PlaceChoices();
        PlacePanels();
    }

    private void DrawCard(SampleCard card)
    {
        Card.Padding = new Thickness(card.Padding);
        Card.CornerRadius = new CornerRadius(card.Corner);
        CardIcon.Width = CardIcon.Height = card.Icon;
        CardIcon.CornerRadius = new CornerRadius(card.Icon / 2);
        CardTop.ColumnSpacing = card.Gap;
        CardTitle.FontSize = card.Title;
        CardBody.FontSize = card.Body;
        CardButton.MinWidth = card.ButtonWidth;
        CardButton.MinHeight = card.ButtonHeight;
        CardButton.FontSize = card.Body;
        CardButton.Margin = new Thickness(0, card.Gap, 0, 0);
    }

    private void DrawBox(IAppDimensContext context)
    {
        var width = (float)BoxSlider.Value;
        Box.Width = width;
        Box.Height = SampleResize.Height;
        Box.Padding = new Thickness(SampleResize.Inset);
        var font = SampleResize.FontSize(BoxText.Text, width, context);
        BoxText.FontSize = Math.Max(1, font);
        var side = SampleResize.Square(width, font, context);
        BoxSquare.Width = BoxSquare.Height = side;
        BoxSquareText.Text = side >= 24 ? $"{side:0}" : "";
    }

    private void PlaceChoices()
    {
        var wide = _window.Configuration.ScreenWidthDp >= 700;
        FrameworkElement[] choices = [StrategyChoice, ScreenChoice, FontScaleChoice, PortugueseBox];
        for (var i = 0; i < choices.Length; i++)
        {
            Grid.SetColumn(choices[i], wide ? i : i % 2);
            Grid.SetRow(choices[i], wide ? 0 : i / 2);
        }
    }

    private void PlacePanels()
    {
        var landscape = _window.Configuration.IsLandscape;
        Grid.SetRowSpan(LeftPanel, landscape ? 2 : 1);
        Grid.SetColumnSpan(LeftPanel, landscape ? 1 : 2);
        Grid.SetRow(RightPanel, landscape ? 0 : 1);
        Grid.SetRowSpan(RightPanel, landscape ? 2 : 1);
        Grid.SetColumn(RightPanel, landscape ? 1 : 0);
        Grid.SetColumnSpan(RightPanel, landscape ? 1 : 2);
    }

    private static readonly FontFamily Mono = new("Consolas");

    private static Brush Resource(string key) => (Brush)Application.Current.Resources[key];

    // ── --snapshot ──────────────────────────────────────────────────────────

    /// <summary>Opens each case of <see cref="SampleSnapshot"/>, checks that the sizes followed and saves a picture.</summary>
    public async Task TakeSnapshots(string folder)
    {
        await Task.Delay(1000);
        foreach (var shot in SampleSnapshot.All)
        {
            _state.ScreenIndex = 0;
            _state.StrategyIndex = SampleStrategies.DefaultIndex;
            _state.FontScale = 1f;
            _state.Portuguese = false;
            shot.Choose(_state);
            var scale = Root.XamlRoot.RasterizationScale;
            AppWindow.ResizeClient(new SizeInt32((int)(shot.WidthDp * scale), (int)(shot.HeightDp * scale)));
            await Task.Delay(300);
            ApplyFontScale();
            Translate();
            await Task.Delay(300);

            SampleSnapshot.Check($"{shot.Name}, window width", shot.WidthDp, _window.Configuration.ScreenWidthDp);
            SampleSnapshot.Check($"{shot.Name}, {{ad:SpaceW Value=25}}", 25.SpaceWDp(_window), XamlQuarter.ActualWidth);
            SampleSnapshot.Check($"{shot.Name}, {{ad:Ssp Value=8}}", 8.Ssp(), XamlText.FontSize);
            SampleSnapshot.Check($"{shot.Name}, title", 13.FSsp(), PreviewTitle.FontSize);
            CheckTexts(shot.Name, Root);
            await Save(Root, Path.Combine(folder, $"winui-{shot.Name}.png"));
        }
        await Save(Catalog, Path.Combine(folder, "winui-6-catalog.png"));
    }

    /// <summary>No text may be cut at the sides: fails for the first one that leaves the window.</summary>
    private void CheckTexts(string shot, DependencyObject parent)
    {
        for (var i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++)
        {
            var child = VisualTreeHelper.GetChild(parent, i);
            if (child is UIElement { Visibility: Visibility.Collapsed }) continue;
            if (child is TextBlock { ActualWidth: > 0, Text: not "" } text)
            {
                var bounds = text.TransformToVisual(Root).TransformBounds(new Rect(0, 0, text.ActualWidth, text.ActualHeight));
                if (bounds.Left < -1 || bounds.Right > Root.ActualWidth + 1)
                    throw new InvalidOperationException($"{shot}: \"{text.Text}\" is outside the window ({bounds.Left:0} to {bounds.Right:0} of {Root.ActualWidth:0})");
            }
            CheckTexts(shot, child);
        }
    }

    private static async Task Save(FrameworkElement element, string file)
    {
        var bitmap = new RenderTargetBitmap();
        await bitmap.RenderAsync(element);
        var pixels = (await bitmap.GetPixelsAsync()).ToArray();
        using var stream = File.Create(file);
        var png = await BitmapEncoder.CreateAsync(BitmapEncoder.PngEncoderId, stream.AsRandomAccessStream());
        png.SetPixelData(BitmapPixelFormat.Bgra8, BitmapAlphaMode.Premultiplied, (uint)bitmap.PixelWidth, (uint)bitmap.PixelHeight, 96, 96, pixels);
        await png.FlushAsync();
    }
}
