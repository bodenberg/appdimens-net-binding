using System.ComponentModel;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using AppDimens.Net;
using AppDimens.Net.Code.Fluid;
using AppDimens.Net.Code.Scaled;
using AppDimens.Net.Core;
using AppDimens.Net.WinForms;
using AppDimens.Samples;

namespace AppDimens.WinForms.Sample;

/// <summary>
/// The whole sample in one form, without the designer. Windows Forms works in pixels and points, so every size goes
/// through <see cref="DimenPx"/>; <see cref="AppDimensWinForms.Apply"/> sets them again when the form changes.
/// </summary>
public sealed class MainForm : Form
{
    private const string Sans = "Segoe UI", Mono = "Consolas";

    private readonly SampleState _state = new();
    private readonly FormDimensScope _window;
    private readonly List<(Control Control, double Size, string Family, FontStyle Style)> _texts = [];
    private readonly Dictionary<(string Family, float Points, FontStyle Style), Font> _fonts = [];

    private readonly Label _title = NewLabel(SampleColors.OnPrimary), _subtitle = NewLabel(SampleColors.OnPrimarySoft), _metrics = NewLabel(SampleColors.OnPrimary);
    private readonly Label _strategyLabel = NewLabel(), _screenLabel = NewLabel(), _fontScaleLabel = NewLabel();
    private readonly ComboBox _strategy = Choice(), _screen = Choice();
    private readonly TrackBar _fontScale = new() { Minimum = 85, Maximum = 225, TickFrequency = 25, SmallChange = 5, LargeChange = 25, Value = 100, AutoSize = false };
    private readonly CheckBox _portuguese = new() { AutoSize = true, Text = "Português" };
    private readonly TableLayoutPanel _header = Column(SampleColors.Primary);
    private readonly FlowLayoutPanel _choices = new() { AutoSize = true, Dock = DockStyle.Top };
    private readonly TableLayoutPanel _body = new() { Dock = DockStyle.Fill };
    private readonly Panel _leftScroll = NewScroll(), _rightScroll = NewScroll();
    private readonly TableLayoutPanel _left = Column(SampleColors.Background), _catalog = Column(SampleColors.Background);

    private readonly Label _previewTitle = NewLabel(SampleColors.Primary), _resizeTitle = NewLabel(SampleColors.Primary), _resizeHint = NewLabel(SampleColors.TextSoft);
    private readonly RoundPanel _card = new(SampleColors.Code) { Margin = new Padding(0, 8, 0, 0) };
    private readonly RoundPanel _cardIcon = new(SampleColors.Primary);
    private readonly Label _cardTitle = NewLabel(), _cardBody = NewLabel(SampleColors.TextSoft);
    private readonly Button _cardButton = new() { FlatStyle = FlatStyle.Flat, BackColor = Hex(SampleColors.Primary), ForeColor = Color.White };
    private readonly TrackBar _boxWidth = new() { Minimum = (int)SampleResize.MinWidth, Maximum = (int)SampleResize.MaxWidth, TickStyle = TickStyle.None, Value = 280, AutoSize = false, Dock = DockStyle.Top };
    private readonly Panel _box = new() { BackColor = Hex(SampleColors.Code), Margin = Padding.Empty };
    private readonly Label _boxText = new() { AutoSize = false, TextAlign = ContentAlignment.MiddleCenter };
    private readonly RoundPanel _boxSquare = new(SampleColors.Bar);

    private readonly List<(SampleRow Row, Label Value, Panel Bar)> _rows = [];
    private readonly List<TableLayoutPanel> _panels = [];
    private bool _filling;

    public MainForm()
    {
        Text = "AppDimens · Windows Forms";
        AutoScaleMode = AutoScaleMode.None;   // AppDimens already follows the DPI
        BackColor = Hex(SampleColors.Background);
        ForeColor = Hex(SampleColors.Text);
        StartPosition = FormStartPosition.CenterScreen;
        DoubleBuffered = true;
        _window = AppDimensWinForms.Initialize(this);
        ApplyFontScale();
        ClientSize = DimenPx.Size(1000, 700);
        MinimumSize = DimenPx.Size(420, 420);

        Build();
        Translate();
        AppDimensWinForms.Apply(this, RefreshSizes);

        _strategy.SelectedIndexChanged += OnChoice;
        _screen.SelectedIndexChanged += OnChoice;
        _portuguese.CheckedChanged += OnChoice;
        _fontScale.ValueChanged += (_, _) =>
        {
            if (_filling) return;
            _state.FontScale = _fontScale.Value / 100f;
            ApplyFontScale();
            RefreshSizes();
        };
        _boxWidth.ValueChanged += (_, _) => DrawBox(_state.Context(_window));
    }

    /// <summary>Windows Forms ignores the text size of Windows, so the scope carries it and every Ssp follows.</summary>
    private void ApplyFontScale()
    {
        _window.FontScale = _state.FontScale;
        _window.Refresh();
    }

    private void OnChoice(object? sender, EventArgs e)
    {
        if (_filling) return;
        _state.StrategyIndex = Math.Max(0, _strategy.SelectedIndex);
        _state.ScreenIndex = Math.Max(0, _screen.SelectedIndex);
        if (_portuguese.Checked != _state.Portuguese)
        {
            _state.Portuguese = _portuguese.Checked;
            Translate();
        }
        RefreshSizes();
    }

    // ── controls ────────────────────────────────────────────────────────────

    private void Build()
    {
        _title.Text = Text;
        _header.Controls.AddRange([_title, _subtitle, _metrics]);

        _choices.Controls.Add(Pair(_strategyLabel, _strategy));
        _choices.Controls.Add(Pair(_screenLabel, _screen));
        _choices.Controls.Add(Pair(_fontScaleLabel, _fontScale));
        _choices.Controls.Add(_portuguese);
        _strategy.AccessibleName = "Strategy";
        _screen.AccessibleName = "Screen";
        _fontScale.AccessibleName = "Font scale";
        _boxWidth.AccessibleName = "Box width";

        _card.Controls.AddRange([_cardIcon, _cardTitle, _cardBody, _cardButton]);
        _cardButton.FlatAppearance.BorderSize = 0;
        _box.Controls.AddRange([_boxText, _boxSquare]);
        _left.Controls.Add(Section(_previewTitle, _card));
        _left.Controls.Add(Section(_resizeTitle, _resizeHint, _boxWidth, _box));
        _leftScroll.Controls.Add(_left);
        _rightScroll.Controls.Add(_catalog);

        Controls.Add(_body);      // docked last, so it takes what the header and the choices leave
        Controls.Add(_choices);
        Controls.Add(_header);
    }

    private TableLayoutPanel Section(params Control[] content)
    {
        var table = Column(SampleColors.Surface);
        table.Controls.AddRange(content);
        _panels.Add(table);
        return table;
    }

    private void Translate()
    {
        _filling = true;
        Fill(_strategy, SampleState.StrategyNames(), _state.StrategyIndex);
        Fill(_screen, _state.ScreenNames(), _state.ScreenIndex);
        _portuguese.Checked = _state.Portuguese;
        _fontScale.Value = (int)Math.Round(_state.FontScale * 100);
        _filling = false;

        _texts.Clear();
        _texts.Add((_title, 20, Sans, FontStyle.Bold));
        SetText(_subtitle, SampleLabels.Subtitle, 11);
        _texts.Add((_metrics, 11, Mono, FontStyle.Regular));
        SetText(_strategyLabel, SampleLabels.Strategy, 10);
        SetText(_screenLabel, SampleLabels.Screen, 10);
        SetText(_fontScaleLabel, SampleLabels.FontScale, 10);
        SetText(_previewTitle, SampleLabels.Preview, 13, FontStyle.Bold);
        SetText(_resizeTitle, SampleLabels.Resize, 13, FontStyle.Bold);
        SetText(_resizeHint, SampleLabels.ResizeHint, 10);
        foreach (var control in new Control[] { _strategy, _screen, _portuguese }) _texts.Add((control, 11, Sans, FontStyle.Regular));
        _cardTitle.Text = _state.Text(SampleLabels.CardTitle);
        _cardBody.Text = _state.Text(SampleLabels.CardBody);
        _cardButton.Text = _state.Text(SampleLabels.CardButton);
        _boxText.Text = _state.Text(SampleLabels.ResizeSentence);
        BuildCatalog();
    }

    private void SetText(Control control, SampleText text, double size, FontStyle style = FontStyle.Regular)
    {
        control.Text = _state.Text(text);
        _texts.Add((control, size, Sans, style));
    }

    private void BuildCatalog()
    {
        _catalog.SuspendLayout();
        _rows.Clear();
        _panels.RemoveAll(p => p.Parent == _catalog);
        foreach (var old in _catalog.Controls.Cast<Control>().ToArray()) old.Dispose();

        foreach (var section in SampleCatalog.Sections)
        {
            Label title = NewLabel(SampleColors.Primary), text = NewLabel(SampleColors.TextSoft);
            SetText(title, section.Title, 13, FontStyle.Bold);
            SetText(text, section.Text, 10);
            var panel = Section(title, text);
            if (section.Source is { } source)
            {
                var code = NewLabel();
                code.Text = source.ReplaceLineEndings();
                code.BackColor = Hex(SampleColors.Code);
                code.Padding = new Padding(8);
                code.UseMnemonic = false;
                _texts.Add((code, 9, Mono, FontStyle.Regular));
                panel.Controls.Add(code);
            }
            foreach (var row in section.Rows) panel.Controls.Add(BuildRow(row));
            _catalog.Controls.Add(panel);
        }
        _catalog.ResumeLayout();
    }

    private TableLayoutPanel BuildRow(SampleRow row)
    {
        Label code = NewLabel(), note = NewLabel(SampleColors.TextSoft), value = NewLabel();
        code.Text = row.Code.ReplaceLineEndings();
        note.Text = _state.Text(row.Note);
        value.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        var bar = new Panel { BackColor = Hex(SampleColors.Bar), Margin = new Padding(3, 2, 0, 0) };
        _texts.Add((code, 11, Mono, FontStyle.Regular));
        _texts.Add((note, 10, Sans, FontStyle.Regular));
        _texts.Add((value, 11, Sans, FontStyle.Bold));
        _rows.Add((row, value, bar));

        var table = Column(SampleColors.Surface);
        table.Margin = new Padding(0, 6, 0, 0);
        table.ColumnCount = 2;
        table.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        table.Controls.Add(code, 0, 0);
        table.Controls.Add(value, 1, 0);
        table.Controls.Add(note, 0, 1);
        table.Controls.Add(bar, 0, 2);
        return table;
    }

    // ── sizes ───────────────────────────────────────────────────────────────

    /// <summary>Sets every size. Runs at the start and after each change of the form, its DPI or a choice.</summary>
    private void RefreshSizes()
    {
        var context = _state.Context(_window);
        SuspendLayout();
        PlacePanels();

        foreach (var (control, size, family, style) in _texts) control.Font = FontOf(family, size.FSsp(), style);
        _header.Padding = _choices.Padding = DimenPx.Padding(12.FSdp());
        _boxWidth.Height = DimenPx.ToPx(28);
        foreach (var panel in _panels)
        {
            panel.Padding = DimenPx.Padding(12.FSdp());
            panel.Margin = DimenPx.Padding(6.FSdp());
        }

        _metrics.Text = SampleCatalog.Describe(context, _state.Portuguese);
        foreach (var (row, value, bar) in _rows)
        {
            value.Text = row.Format(context);
            bar.Size = DimenPx.Size(row.Unit == "dp" ? Math.Min(row.Value(context), 200) : 0, row.Unit == "dp" ? 4 : 0);
        }
        ResumeLayout(true);
        PlaceChoices();
        DrawCard(SampleCard.Measure(_state.Strategy, context));
        DrawBox(context);
    }

    /// <summary>Each label over its control, with room for the text at any font scale.</summary>
    private void PlaceChoices()
    {
        var width = DimenPx.ToPx(170 * Math.Max(1, _state.FontScale));
        foreach (var (label, control) in new (Label, Control)[] { (_strategyLabel, _strategy), (_screenLabel, _screen), (_fontScaleLabel, _fontScale) })
        {
            var height = Math.Max(_strategy.Height, _strategy.PreferredHeight);
            label.Location = Point.Empty;
            control.SetBounds(0, label.PreferredHeight, width, height);
            control.Parent!.Size = new Size(Math.Max(width, label.PreferredWidth), label.PreferredHeight + height + 2);
        }
        _choices.PerformLayout();
    }

    /// <summary>Side by side when the form is wider than tall, one above the other when it is not.</summary>
    private void PlacePanels()
    {
        var landscape = _window.Configuration.IsLandscape;
        var columns = landscape ? 2 : 1;
        if (_body.ColumnCount == columns && _body.Controls.Count == 2) return;
        _body.Controls.Clear();
        _body.ColumnStyles.Clear();
        _body.RowStyles.Clear();
        _body.ColumnCount = columns;
        _body.RowCount = 3 - columns;
        for (var i = 0; i < columns; i++) _body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, columns == 1 ? 100 : i == 0 ? 40 : 60));
        for (var i = 0; i < 3 - columns; i++) _body.RowStyles.Add(new RowStyle(SizeType.Percent, columns == 1 ? 50 : 100));
        _body.Controls.Add(_leftScroll, 0, 0);
        _body.Controls.Add(_rightScroll, landscape ? 1 : 0, landscape ? 0 : 1);
    }

    private void DrawCard(SampleCard card)
    {
        int padding = DimenPx.ToPx(card.Padding), gap = DimenPx.ToPx(card.Gap), icon = DimenPx.ToPx(card.Icon);
        _cardTitle.Font = FontOf(Sans, card.Title, FontStyle.Bold);
        _cardBody.Font = _cardButton.Font = FontOf(Sans, card.Body, FontStyle.Regular);

        // Labels wrap at MaximumSize; the card takes what its panel has.
        var width = Math.Max(DimenPx.ToPx(200), _card.Parent!.ClientSize.Width - _card.Parent.Padding.Horizontal);
        var left = padding + icon + gap;
        var text = new Size(Math.Max(DimenPx.ToPx(80), width - left - padding), 0);
        _cardTitle.MaximumSize = _cardBody.MaximumSize = text;

        _cardIcon.Radius = icon / 2;
        _cardIcon.SetBounds(padding, padding, icon, icon);
        _cardTitle.Location = new Point(left, padding);
        _cardBody.Location = new Point(left, _cardTitle.Top + _cardTitle.PreferredHeight);
        var label = _cardButton.GetPreferredSize(Size.Empty);
        var button = new Size(Math.Max(DimenPx.ToPx(card.ButtonWidth), label.Width), Math.Max(DimenPx.ToPx(card.ButtonHeight), label.Height));
        var top = Math.Max(_cardIcon.Bottom, _cardBody.Top + _cardBody.PreferredHeight) + gap;
        _card.Radius = DimenPx.ToPx(card.Corner);
        _card.Size = new Size(Math.Max(width, button.Width + 2 * padding), top + button.Height + padding);
        _cardButton.SetBounds(_card.Width - padding - button.Width, top, button.Width, button.Height);
    }

    private void DrawBox(IAppDimensContext context)
    {
        float width = _boxWidth.Value;
        var font = SampleResize.FontSize(_boxText.Text, width, context);
        var side = SampleResize.Square(width, font, context);
        _box.Size = DimenPx.Size(width, SampleResize.Height);
        _boxText.Font = FontOf(Sans, Math.Max(1, font), FontStyle.Regular);
        _boxText.SetBounds(0, DimenPx.ToPx(SampleResize.Inset), _box.Width, DimenPx.ToPx(font * 1.5));
        _boxSquare.Radius = 0;
        _boxSquare.SetBounds((_box.Width - DimenPx.ToPx(side)) / 2, _boxText.Bottom, DimenPx.ToPx(side), DimenPx.ToPx(side));
    }

    /// <summary>dp → font, in points. Kept, because each font is a system handle.</summary>
    private Font FontOf(string family, double dp, FontStyle style)
    {
        var points = Math.Max(1f, MathF.Round(DimenPx.ToPt(dp), 1));
        if (!_fonts.TryGetValue((family, points, style), out var font))
            _fonts[(family, points, style)] = font = new Font(family, points, style);
        return font;
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (!disposing) return;
        foreach (var font in _fonts.Values) font.Dispose();
        _fonts.Clear();
    }

    // ── small helpers ───────────────────────────────────────────────────────

    private static Color Hex(string color) => ColorTranslator.FromHtml(color);

    private static Label NewLabel(string color = SampleColors.Text) =>
        new() { AutoSize = true, ForeColor = Hex(color), Margin = new Padding(0, 0, 0, 2), Anchor = AnchorStyles.Left | AnchorStyles.Top, UseMnemonic = false };

    private static ComboBox Choice() => new() { DropDownStyle = ComboBoxStyle.DropDownList };

    private static void Fill(ComboBox box, string[] items, int index)
    {
        box.Items.Clear();
        box.Items.AddRange(items);
        box.SelectedIndex = index;
    }

    private static Panel NewScroll() => new() { AutoScroll = true, Dock = DockStyle.Fill, Margin = Padding.Empty };

    private static TableLayoutPanel Column(string color)
    {
        var table = new TableLayoutPanel
        {
            AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, Dock = DockStyle.Top,
            ColumnCount = 1, BackColor = Hex(color), Margin = Padding.Empty,
        };
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        return table;
    }

    /// <summary>Placed by <see cref="PlaceChoices"/>.</summary>
    private static Panel Pair(Label label, Control control)
    {
        var panel = new Panel { Margin = new Padding(0, 0, 12, 4) };
        panel.Controls.AddRange([label, control]);
        return panel;
    }

    /// <summary>A panel with rounded corners.</summary>
    private sealed class RoundPanel(string color) : Panel
    {
        private int _radius;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int Radius { get => _radius; set { _radius = value; Invalidate(); } }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using var brush = new SolidBrush(Hex(color));
            var d = Math.Min(2 * _radius, Math.Min(Width, Height));
            if (d < 2) { e.Graphics.FillRectangle(brush, ClientRectangle); return; }
            using var path = new GraphicsPath();
            path.AddArc(0, 0, d, d, 180, 90);
            path.AddArc(Width - d - 1, 0, d, d, 270, 90);
            path.AddArc(Width - d - 1, Height - d - 1, d, d, 0, 90);
            path.AddArc(0, Height - d - 1, d, d, 90, 90);
            path.CloseFigure();
            e.Graphics.FillPath(brush, path);
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            Invalidate();
        }
    }

    // ── --snapshot ──────────────────────────────────────────────────────────

    /// <summary>Opens each case of <see cref="SampleSnapshot"/>, checks that the sizes followed and saves a picture.</summary>
    public void TakeSnapshots(string folder)
    {
        var problems = new List<string>();
        foreach (var shot in SampleSnapshot.All)
        {
            _state.ScreenIndex = 0;
            _state.StrategyIndex = SampleStrategies.DefaultIndex;
            _state.FontScale = 1f;
            _state.Portuguese = false;
            shot.Choose(_state);
            Size += DimenPx.Size(shot.WidthDp, shot.HeightDp) - ClientSize;
            ApplyFontScale();
            Translate();
            RefreshSizes();
            Application.DoEvents();

            var c = _window.Configuration;
            SampleSnapshot.Check($"{shot.Name}, form width", shot.WidthDp, c.ScreenWidthDp);
            SampleSnapshot.Check($"{shot.Name}, title", DimenPx.ToPt(20.FSsp()), _title.Font.SizeInPoints);
            SampleSnapshot.Check($"{shot.Name}, columns", c.IsLandscape ? 2 : 1, _body.ColumnCount);
            CheckLayout(shot.Name, this, problems);
            Save(this, Path.Combine(folder, $"winforms-{shot.Name}.png"));
        }
        Save(_catalog, Path.Combine(folder, "winforms-6-catalog.png"));
        if (problems.Count > 0) throw new InvalidOperationException(string.Join(Environment.NewLine, problems));
    }

    /// <summary>
    /// Notes each control that leaves its parent (panels that scroll may be longer, not wider), covers a sibling or cuts its text.
    /// </summary>
    private static void CheckLayout(string shot, Control parent, List<string> problems)
    {
        var area = parent.ClientSize;
        var children = parent.Controls.Cast<Control>().Where(c => c is { Visible: true, Width: > 0, Height: > 0 }).ToArray();
        var scrolls = parent is ScrollableControl { AutoScroll: true };
        foreach (var child in children)
        {
            var name = $"{shot}: {child.GetType().Name} \"{child.Text}\" {child.Bounds} in {parent.GetType().Name} {area}";
            if (child.Left < -1 || child.Right > area.Width + 1 || (!scrolls && child.Bottom > area.Height + 1))
                problems.Add($"{name}: outside");
            if (child is Label { AutoSize: false } label && label.Text != "" && TextRenderer.MeasureText(label.Text, label.Font).Height > label.Height + 2)
                problems.Add($"{name}: text cut");
            if (children.FirstOrDefault(c => c != child && Rectangle.Inflate(c.Bounds, -1, -1).IntersectsWith(child.Bounds)) is { } other)
                problems.Add($"{name}: covers {other.GetType().Name} \"{other.Text}\" {other.Bounds}");
            CheckLayout(shot, child, problems);
        }
    }

    private static void Save(Control control, string file)
    {
        using var bitmap = new Bitmap(control.Width, control.Height);
        control.DrawToBitmap(bitmap, new Rectangle(Point.Empty, control.Size));
        bitmap.Save(file, ImageFormat.Png);
    }
}
