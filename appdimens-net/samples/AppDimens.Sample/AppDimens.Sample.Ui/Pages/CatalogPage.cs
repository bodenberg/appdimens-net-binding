using AppDimens.Net;
using AppDimens.Net.Code.Fluid;
using AppDimens.Net.Core;
using AppDimens.Net.Maui.Platform;
using AppDimens.Samples;
using Microsoft.Maui.Controls.Shapes;

namespace AppDimens.Sample.Ui.Pages;

/// <summary>
/// The catalog shared with the WPF, Windows Forms and WinUI samples: a card in any strategy, the auto-resize box and every
/// function with its value, for this window or for a simulated screen, at any font scale.
/// </summary>
public class CatalogPage : ContentPage
{
    private readonly SampleState _state = new();
    private readonly List<(SampleRow Row, Label Value, BoxView Bar)> _rows = [];
    private readonly List<(Label Label, double Size)> _texts = [];
    private IDisposable? _windowListener;

    private readonly Label _metrics = NewLabel(M3.CardDescription);
    private readonly Border _card = Round(M3.SurfaceVariant), _cardIcon = Round(M3.Primary);
    private readonly Label _cardTitle = NewLabel(M3.OnSurface, bold: true), _cardBody = NewLabel(M3.CardDescription);
    private readonly Button _cardButton = new() { BackgroundColor = M3.Primary, TextColor = Colors.White, FontAutoScalingEnabled = false, HorizontalOptions = LayoutOptions.End, Padding = new Thickness(8, 0) };
    private readonly Grid _cardTop = new() { ColumnDefinitions = [new ColumnDefinition(GridLength.Auto), new ColumnDefinition(GridLength.Star)] };
    private readonly Slider _boxWidth = new(SampleResize.MinWidth, SampleResize.MaxWidth, 280);
    private readonly Border _box = Round(M3.SurfaceVariant), _boxSquare = Round(M3.Primary);
    private readonly Label _boxText = NewLabel(M3.OnSurface), _boxSquareText = NewLabel(Colors.White);
    private readonly VerticalStackLayout _content = new() { Padding = new Thickness(12), Spacing = 8 };

    public CatalogPage()
    {
        Title = "Catalog";
        BackgroundColor = M3.Background;
        _state.FontScale = 1f;   // MAUI applies the text size of the system itself; the slider simulates another one

        _cardTop.Add(_cardIcon);
        _cardTop.Add(new VerticalStackLayout { Children = { _cardTitle, _cardBody } }, 1);
        _card.Content = new VerticalStackLayout { Children = { _cardTop, _cardButton } };
        _cardIcon.VerticalOptions = LayoutOptions.Start;

        _boxText.HorizontalOptions = _boxSquare.HorizontalOptions = LayoutOptions.Center;
        _boxText.LineBreakMode = LineBreakMode.NoWrap;
        _boxSquareText.HorizontalOptions = _boxSquareText.VerticalOptions = LayoutOptions.Center;
        _boxSquareText.FontSize = 10;
        _boxSquare.Content = _boxSquareText;
        _box.HorizontalOptions = LayoutOptions.Start;
        _box.Content = new VerticalStackLayout { Children = { _boxText, _boxSquare } };
        _boxWidth.ValueChanged += (_, _) => DrawBox(_state.Context(AppDimensAmbient.Require()));

        Content = new ScrollView { Content = _content };
        Build();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        _windowListener ??= AppDimensAmbient.Require().RegisterConfigurationListener(Refresh);
        SetFontScale(_state.FontScale);
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        _windowListener?.Dispose();
        _windowListener = null;
        SetWindowFontScale(1f);   // the other pages leave it to MAUI
    }

    private void SetFontScale(float scale)
    {
        _state.FontScale = scale;
        SetWindowFontScale(scale);
        Refresh();
    }

    /// <summary>Applied by AppDimens here, so every label of this page has <c>FontAutoScalingEnabled = false</c>.</summary>
    private static void SetWindowFontScale(float scale)
    {
        WindowDimensScope.FontScaleOverride = scale;
        AppDimensMaui.Primary?.Update();
    }

    // ── controls ────────────────────────────────────────────────────────────

    private void Build()
    {
        _rows.Clear();
        _texts.Clear();
        _content.Clear();
        _texts.Add((_metrics, 11));

        var portuguese = new CheckBox { IsChecked = _state.Portuguese };
        portuguese.CheckedChanged += (_, e) => { _state.Portuguese = e.Value; Build(); Refresh(); };
        var fontScale = new Slider(0.85, 2.25, _state.FontScale);
        fontScale.ValueChanged += (_, e) => SetFontScale((float)Math.Round(e.NewValue * 20) / 20);

        _content.Add(Panel(
            Text(SampleLabels.Subtitle, 11), _metrics,
            Text(SampleLabels.Strategy, 10), Choice(SampleLabels.Strategy, SampleState.StrategyNames(), _state.StrategyIndex, i => _state.StrategyIndex = i),
            Text(SampleLabels.Screen, 10), Choice(SampleLabels.Screen, _state.ScreenNames(), _state.ScreenIndex, i => _state.ScreenIndex = i),
            Text(SampleLabels.FontScale, 10), Named(fontScale, SampleLabels.FontScale),
            new HorizontalStackLayout { Children = { Named(portuguese, SampleLabels.Portuguese), Text(SampleLabels.Portuguese, 11) } }));

        _cardTitle.Text = _state.Text(SampleLabels.CardTitle);
        _cardBody.Text = _state.Text(SampleLabels.CardBody);
        _cardButton.Text = _state.Text(SampleLabels.CardButton);
        _content.Add(Panel(Heading(SampleLabels.Preview), _card));

        _boxText.Text = _state.Text(SampleLabels.ResizeSentence);
        _content.Add(Panel(Heading(SampleLabels.Resize), Text(SampleLabels.ResizeHint, 10), Named(_boxWidth, SampleLabels.ResizeHint), _box));

        foreach (var section in SampleCatalog.Sections)
        {
            var panel = new VerticalStackLayout { Spacing = 4, Children = { Heading(section.Title), Text(section.Text, 10) } };
            if (section.Source is { } source)
            {
                var code = NewLabel(M3.OnSurface);
                code.Text = source;
                code.FontFamily = "monospace";
                _texts.Add((code, 9));
                panel.Add(code);
            }
            foreach (var row in section.Rows) panel.Add(BuildRow(row));
            _content.Add(Panel(panel));
        }
    }

    private Grid BuildRow(SampleRow row)
    {
        Label code = NewLabel(M3.OnSurface), note = NewLabel(M3.CardDescription), value = NewLabel(M3.Primary, bold: true);
        code.Text = row.Code;
        code.FontFamily = "monospace";
        note.Text = _state.Text(row.Note);
        var bar = new BoxView { Color = M3.Tertiary, HeightRequest = 4, HorizontalOptions = LayoutOptions.Start };
        _texts.Add((code, 11));
        _texts.Add((note, 10));
        _texts.Add((value, 11));
        _rows.Add((row, value, bar));

        var grid = new Grid { ColumnSpacing = 8, ColumnDefinitions = [new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Auto)] };
        grid.Add(new VerticalStackLayout { Children = { code, note, bar } });
        grid.Add(value, 1);
        return grid;
    }

    private Label Text(SampleText text, double size)
    {
        var label = NewLabel(M3.CardDescription);
        label.Text = _state.Text(text);
        _texts.Add((label, size));
        return label;
    }

    private Label Heading(SampleText text)
    {
        var label = NewLabel(M3.Primary, bold: true);
        label.Text = _state.Text(text);
        _texts.Add((label, 13));
        return label;
    }

    private Picker Choice(SampleText name, string[] items, int index, Action<int> choose)
    {
        var picker = new Picker { ItemsSource = items, SelectedIndex = index, TextColor = M3.Primary };
        picker.SelectedIndexChanged += (_, _) => { choose(Math.Max(0, picker.SelectedIndex)); Refresh(); };
        Named(picker, name);
        return picker;
    }

    private T Named<T>(T view, SampleText name) where T : View
    {
        SemanticProperties.SetDescription(view, _state.Text(name));
        return view;
    }

    private static Label NewLabel(Color color, bool bold = false) => new()
    {
        TextColor = color, FontAttributes = bold ? FontAttributes.Bold : FontAttributes.None,
        LineBreakMode = LineBreakMode.WordWrap, FontAutoScalingEnabled = false,
    };

    private static Border Round(Color color) => new() { BackgroundColor = color, StrokeThickness = 0 };

    private static Border Panel(params View[] content)
    {
        var stack = new VerticalStackLayout { Spacing = 4 };
        foreach (var view in content) stack.Add(view);
        return new Border
        {
            BackgroundColor = Colors.White, Stroke = M3.OutlineVariant, StrokeShape = new RoundRectangle { CornerRadius = 8 },
            Padding = new Thickness(12), Content = stack,
        };
    }

    // ── sizes ───────────────────────────────────────────────────────────────

    /// <summary>Sets every size. Runs when the page opens and after each change of the window or of a choice.</summary>
    private void Refresh()
    {
        var window = AppDimensAmbient.Require();
        var context = _state.Context(window);
        foreach (var (label, size) in _texts) label.FontSize = size.FSsp(window);
        _metrics.Text = SampleCatalog.Describe(context, _state.Portuguese);
        foreach (var (row, value, bar) in _rows)
        {
            value.Text = row.Format(context);
            bar.IsVisible = row.Unit == "dp";
            bar.WidthRequest = Math.Min(row.Value(context), 200);
        }

        var card = SampleCard.Measure(_state.Strategy, context);
        _card.Padding = card.Padding;
        _card.StrokeShape = new RoundRectangle { CornerRadius = card.Corner };
        _cardIcon.WidthRequest = _cardIcon.HeightRequest = card.Icon;
        _cardIcon.StrokeShape = new RoundRectangle { CornerRadius = card.Icon / 2 };
        _cardTop.ColumnSpacing = card.Gap;
        _cardTitle.FontSize = card.Title;
        _cardBody.FontSize = _cardButton.FontSize = card.Body;
        _cardButton.MinimumWidthRequest = card.ButtonWidth;
        _cardButton.MinimumHeightRequest = card.ButtonHeight;
        _cardButton.Margin = new Thickness(0, card.Gap, 0, 0);
        DrawBox(context);
    }

    private void DrawBox(IAppDimensContext context)
    {
        var width = (float)_boxWidth.Value;
        _box.WidthRequest = width;
        _box.HeightRequest = SampleResize.Height;
        _box.Padding = SampleResize.Inset;
        var font = SampleResize.FontSize(_boxText.Text, width, context);
        _boxText.FontSize = Math.Max(1, font);
        var side = SampleResize.Square(width, font, context);
        _boxSquare.WidthRequest = _boxSquare.HeightRequest = side;
        _boxSquareText.Text = side >= 24 ? $"{side:0}" : "";
    }
}
