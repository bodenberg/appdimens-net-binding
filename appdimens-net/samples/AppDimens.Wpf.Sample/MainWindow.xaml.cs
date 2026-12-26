using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using AppDimens.Net;
using AppDimens.Net.Code.Fluid;
using AppDimens.Net.Code.Percent;
using AppDimens.Net.Code.Scaled;
using AppDimens.Net.Core;
using AppDimens.Net.Wpf;
using AppDimens.Samples;

namespace AppDimens.Wpf.Sample;

public partial class MainWindow : Window
{
    private readonly SampleState _state = new();
    private readonly WpfWindowDimensScope _window;
    private readonly List<(SampleRow Row, TextBlock Value, Border Bar)> _rows = [];
    private readonly List<(TextBlock Text, double Size)> _texts = [];
    private bool _filling;

    public MainWindow()
    {
        _window = AppDimensWpf.Initialize(this);   // before InitializeComponent: the XAML already uses it
        _filling = true;
        InitializeComponent();
        BoxSlider.Minimum = SampleResize.MinWidth;
        BoxSlider.Maximum = SampleResize.MaxWidth;
        BoxSlider.Value = 280;
        _filling = false;

        ApplyFontScale();
        Translate();
        AppDimensWpf.Changed += OnWindowChanged;   // {ad:…} values update alone; sizes set in code are set again here
        Closed += (_, _) => AppDimensWpf.Changed -= OnWindowChanged;
    }

    private void OnWindowChanged(object? sender, EventArgs e) => Refresh();

    /// <summary>WPF ignores the text size of Windows, so the scope carries it and every Ssp follows.</summary>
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

    private void OnFontScale(object sender, RoutedPropertyChangedEventArgs<double> e)
    {
        if (_filling) return;
        _state.FontScale = (float)e.NewValue;
        ApplyFontScale();
        Refresh();
    }

    private void OnBoxWidth(object sender, RoutedPropertyChangedEventArgs<double> e)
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
            var title = new TextBlock { Style = (Style)FindResource("Heading") };
            var text = new TextBlock { TextWrapping = TextWrapping.Wrap, Foreground = Soft };
            SetText(title, section.Title, 13);
            SetText(text, section.Text, 10);
            panel.Children.Add(title);
            panel.Children.Add(text);
            if (section.Source is { } source)
            {
                var code = new TextBlock { Text = source, FontFamily = Mono, Background = Brush(SampleColors.Code), Padding = new Thickness(8), TextWrapping = TextWrapping.Wrap };
                _texts.Add((code, 9));
                panel.Children.Add(new Expander { Header = section.Source == SampleCustom.JsonSource ? "appdimens-strategies.json" : "C#", Content = code, Margin = new Thickness(0, 4, 0, 0) });
            }
            foreach (var row in section.Rows) panel.Children.Add(BuildRow(row));
            Catalog.Children.Add(new Border { Style = (Style)FindResource("Panel"), Child = panel });
        }
    }

    private Grid BuildRow(SampleRow row)
    {
        var code = new TextBlock { Text = row.Code, FontFamily = Mono, TextWrapping = TextWrapping.Wrap };
        var note = new TextBlock { Text = _state.Text(row.Note), Foreground = Soft, TextWrapping = TextWrapping.Wrap };
        var value = new TextBlock { FontWeight = FontWeights.SemiBold, Margin = new Thickness(8, 0, 0, 0) };
        var bar = new Border { Background = Brush(SampleColors.Bar), Height = 4, HorizontalAlignment = HorizontalAlignment.Left, Margin = new Thickness(0, 2, 0, 0) };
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
        foreach (var (text, size) in _texts) text.FontSize = size.FSsp();
        StrategyBox.FontSize = ScreenBox.FontSize = PortugueseBox.FontSize = 11.FSsp();

        Metrics.Text = SampleCatalog.Describe(context, _state.Portuguese);
        foreach (var (row, value, bar) in _rows)
        {
            value.Text = row.Format(context);
            bar.Width = row.Unit == "dp" ? Math.Min(row.Value(context), 200) : 0;
        }
        DrawCard(SampleCard.Measure(_state.Strategy, context));
        DrawBox(context);
        PlacePanels();
    }

    private void DrawCard(SampleCard card)
    {
        Card.Padding = new Thickness(card.Padding);
        Card.CornerRadius = new CornerRadius(card.Corner);
        CardIcon.Width = CardIcon.Height = card.Icon;
        CardIcon.CornerRadius = new CornerRadius(card.Icon / 2);
        CardTexts.Margin = new Thickness(card.Gap, 0, 0, 0);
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
    private static readonly Brush Soft = Brush(SampleColors.TextSoft);

    private static SolidColorBrush Brush(string color) => new((Color)ColorConverter.ConvertFromString(color));

    // ── --snapshot ──────────────────────────────────────────────────────────

    /// <summary>Opens each case of <see cref="SampleSnapshot"/>, checks that the sizes followed and saves a picture.</summary>
    public void TakeSnapshots(string folder)
    {
        foreach (var shot in SampleSnapshot.All)
        {
            _state.ScreenIndex = 0;
            _state.StrategyIndex = SampleStrategies.DefaultIndex;
            _state.FontScale = 1f;
            _state.Portuguese = false;
            shot.Choose(_state);
            Width = shot.WidthDp;
            Height = shot.HeightDp;
            Settle();
            ApplyFontScale();
            Translate();
            Settle();

            SampleSnapshot.Check($"{shot.Name}, window width", shot.WidthDp, _window.Configuration.ScreenWidthDp);
            SampleSnapshot.Check($"{shot.Name}, {{ad:SpaceW 25}}", 25.SpaceWDp(_window), XamlQuarter.ActualWidth);
            SampleSnapshot.Check($"{shot.Name}, {{ad:Ssp 8}}", 8.Ssp(), XamlText.FontSize);
            SampleSnapshot.Check($"{shot.Name}, title", 13.FSsp(), PreviewTitle.FontSize);
            CheckTexts(shot.Name, Root);
            Save(Root, Path.Combine(folder, $"wpf-{shot.Name}.png"));
        }
        Save(Catalog, Path.Combine(folder, "wpf-6-catalog.png"));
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
                var bounds = text.TransformToAncestor(Root).TransformBounds(new Rect(0, 0, text.ActualWidth, text.ActualHeight));
                if (bounds.Left < -1 || bounds.Right > Root.ActualWidth + 1)
                    throw new InvalidOperationException($"{shot}: \"{text.Text}\" is outside the window ({bounds.Left:0} to {bounds.Right:0} of {Root.ActualWidth:0})");
            }
            CheckTexts(shot, child);
        }
    }

    private void Settle()
    {
        UpdateLayout();
        Dispatcher.Invoke(() => { }, DispatcherPriority.ApplicationIdle);
    }

    private static void Save(FrameworkElement element, string file)
    {
        var bitmap = new RenderTargetBitmap((int)Math.Ceiling(element.ActualWidth), (int)Math.Ceiling(element.ActualHeight), 96, 96, PixelFormats.Pbgra32);
        // Through a brush, because rendering the element itself keeps its position in the window as an offset.
        var visual = new DrawingVisual();
        using (var drawing = visual.RenderOpen())
            drawing.DrawRectangle(new VisualBrush(element), null, new Rect(0, 0, element.ActualWidth, element.ActualHeight));
        bitmap.Render(visual);
        var png = new PngBitmapEncoder();
        png.Frames.Add(BitmapFrame.Create(bitmap));
        using var stream = File.Create(file);
        png.Save(stream);
    }
}
