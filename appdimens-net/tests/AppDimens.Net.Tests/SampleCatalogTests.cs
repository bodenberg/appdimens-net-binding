using System.Runtime.CompilerServices;
using AppDimens.Net.Code.Scaled;
using AppDimens.Net.Core;
using AppDimens.Net.Custom;
using AppDimens.Samples;
using Xunit;

namespace AppDimens.Net.Tests;

/// <summary>The sample apps only draw this catalog: checking it here checks what they show, on every system.</summary>
public class SampleCatalogTests
{
    public SampleCatalogTests() => SampleScreens.Install();

    private static SampleSection Section(string title) => SampleCatalog.Sections.Single(s => s.Title.En == title);

    private static IAppDimensContext Screen(string name, float fontScale = 1f) =>
        SampleScreens.All.Single(s => s.Name.En == name).WithFontScale(fontScale);

    private static float Value(string section, string code, IAppDimensContext context) =>
        Section(section).Rows.Single(r => r.Code == code).Value(context);

    [Fact]
    public void Every_row_has_a_usable_value_on_every_screen()
    {
        foreach (var screen in SampleScreens.All)
        foreach (var fontScale in new[] { 0.85f, 1f, 2f })
        foreach (var section in SampleCatalog.Sections)
        foreach (var row in section.Rows)
        {
            var value = row.Value(screen.WithFontScale(fontScale));
            Assert.True(float.IsFinite(value) && value > 0, $"{screen.Name.En}, {row.Code} = {value}");
        }
    }

    [Fact]
    public void Every_strategy_package_is_in_the_samples()
    {
        string[] notStrategies = ["Custom", "Maui", "Resize", "Sdk", "Units", "WinForms", "WinUI", "Wpf"];
        var packages = Directory.GetDirectories(Path.Combine(RepositoryFolder(), "src"), "AppDimens.Net.*")
            .Select(d => Path.GetFileName(d).Replace("AppDimens.Net", "").TrimStart('.'))
            .Where(name => name != "").Except(notStrategies);

        Assert.Equal([.. packages.Append("Scaled").Append("Custom").Order(StringComparer.Ordinal)],
            SampleStrategies.All.Select(s => s.Name).Order(StringComparer.Ordinal));
    }

    [Fact]
    public void The_code_shown_is_the_code_that_runs()
    {
        Assert.Equal(16.Sdp(Screen("TV")), Value("Axes and variants", "16.Sdp(c)", Screen("TV")));
        Assert.All(SampleCatalog.Sections.SelectMany(s => s.Rows), r => Assert.DoesNotContain("=>\n", r.Code));
        Assert.All(SampleCatalog.Sections.SelectMany(s => s.Rows), r => Assert.False(r.Code.StartsWith("c =>")));
    }

    [Fact]
    public void Turning_the_phone_changes_the_orientation_rows()
    {
        var portrait = Screen("Phone, portrait");
        var landscape = Screen("Phone, landscape");
        Assert.Equal(16f * 360 / 300, 16.Sdp(portrait), 3);
        Assert.Equal(16.Sdp(portrait), 16.Sdp(landscape));
        foreach (var code in new[] { "16.SdpPh(c)", "16.SdpLw(c)", "16.SdpRotate(c, 28)" })
            Assert.NotEqual(Value("Orientation", code, portrait), Value("Orientation", code, landscape));
        foreach (var code in new[] { "16.HdpLw(c)", "16.WdpLh(c)", "16.PWHdpLw(c)" })   // same side of the phone
            Assert.Equal(Value("Orientation", code, portrait), Value("Orientation", code, landscape));
        Assert.NotEqual(16.Hdp(portrait), 16.Hdp(landscape));
    }

    [Fact]
    public void The_font_scale_changes_text_and_nothing_else()
    {
        var normal = Screen("Phone, portrait");
        var large = Screen("Phone, portrait", 1.5f);
        Assert.Equal(1.5f, 14.Ssp(large) / 14.Ssp(normal), 3);
        Assert.Equal(14.Sem(normal), 14.Sem(large));
        Assert.All(Section("Strategies").Rows, r => Assert.Equal(r.Value(normal), r.Value(large)));

        // "sample-brand-text" of the JSON file limits the scale to 1.3.
        Assert.Equal(1.3f, 14.CspDp(SampleCustom.BrandText, large) / 14.CspDp(SampleCustom.BrandText, normal), 3);
    }

    [Fact]
    public void The_json_file_gives_the_strategies_it_describes()
    {
        var phone = Screen("Phone, landscape");
        Assert.Equal(16f * 0.9f, 16.Cdp(SampleCustom.Brand, phone), 3);   // sw 360 = reference; rule "landscape phone"
        Assert.Equal(16.Cdp(SampleCustom.Hud, phone), 16.Cdp(SampleCustom.JsonHud, phone), 3);
        Assert.Equal(12f, 4.Cdp(SampleCustom.BrandText, phone));
    }

    [Fact]
    public void Card_and_box_fit_what_they_hold()
    {
        foreach (var screen in SampleScreens.All)
        foreach (var width in new[] { SampleResize.MinWidth, 260f, SampleResize.MaxWidth })
        {
            var context = screen.WithFontScale(1.5f);
            var font = SampleResize.FontSize("This sentence always fits", width, context);
            var square = SampleResize.Square(width, font, context);
            Assert.InRange(font, 1f, 60f);
            Assert.InRange(square + font * 1.5f, 1f, SampleResize.Height - 2 * SampleResize.Inset);
        }

        var state = new SampleState { ScreenIndex = 1, FontScale = 2f };
        Assert.Equal("Fluid", state.Strategy.Name);
        var card = SampleCard.Measure(state.Strategy, state.Context(Screen("TV")));
        Assert.Equal(card, SampleCard.Measure(state.Strategy, Screen("Phone, portrait", 2f)));
    }

    private static string RepositoryFolder([CallerFilePath] string file = "") =>
        Path.GetFullPath(Path.Combine(Path.GetDirectoryName(file)!, "..", ".."));
}
