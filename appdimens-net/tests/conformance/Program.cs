// Answers the cases of the AppDimens conformance kit (github.com/bodenberg/appdimens, folder conformance/) with AppDimens.Net.
// Run it with scripts/conformance.sh. The names are found by reflection, so a missing one is reported, not a build error.
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Nodes;
using AppDimens.Net.Code.Resize;
using AppDimens.Net.Code.Units;
using AppDimens.Net.Common;
using AppDimens.Net.Core;
using AppDimens.Net.Custom;

var strategies = new Dictionary<string, (string Module, string Prefix)>
{
    ["scaled"] = ("DynamicScaled", ""), ["auto"] = ("Auto", "A"), ["percent"] = ("Percent", "P"), ["power"] = ("Power", "PW"),
    ["fluid"] = ("Fluid", "F"), ["interpolated"] = ("Interpolated", "I"), ["logarithmic"] = ("Logarithmic", "LOG"),
    ["diagonal"] = ("Diagonal", "DG"), ["perimeter"] = ("Perimeter", "PR"), ["fit"] = ("Fit", "FT"), ["fill"] = ("Fill", "FL"),
    ["density"] = ("Density", "D"),
};
// AppDimens.Net.Custom, .Units and .Resize are used directly; the strategies only by name, so load them all.
var methods = Directory.GetFiles(AppContext.BaseDirectory, "AppDimens.Net*.dll").Select(Assembly.LoadFrom)
    .SelectMany(a => a.GetExportedTypes()).SelectMany(t => t.GetMethods(BindingFlags.Public | BindingFlags.Static)).ToArray();
var documents = new Dictionary<string, IReadOnlyDictionary<string, ScalingStrategy>>();

MethodInfo? Find(string name, Type value) => methods.FirstOrDefault(m => m.Name == name && m.GetParameters() is { Length: > 1 } p
    && p[0].ParameterType == value && p[1].ParameterType == typeof(IAppDimensContext) && p.Skip(2).All(x => x.IsOptional));

float Call(MethodInfo m, params object?[] given) =>
    (float)m.Invoke(null, m.GetParameters().Select((p, i) => i < given.Length ? given[i] : p.DefaultValue).ToArray())!;

// The overload for decimals and, for a whole number, the one for integers: they must agree.
JsonObject Named(string name, float value, Context ctx)
{
    if (Find(name, typeof(double)) is not { } exact) return Unsupported($"no {name}(double, context)");
    var answer = Call(exact, (double)value, ctx);
    if (value != MathF.Floor(value)) return Value(answer);
    if (Find(name, typeof(int)) is not { } whole) return Unsupported($"no {name}(int, context)");
    var same = Call(whole, (int)value, ctx);
    return same.Equals(answer) ? Value(answer) : new() { ["value"] = answer, ["wholeNumber"] = same };
}

JsonObject Unsupported(string why) => new() { ["unsupported"] = why };
JsonObject Value(float v) => float.IsFinite(v) ? new() { ["value"] = v } : new() { ["nonFinite"] = true };

float F(JsonNode? n) => (float)n!.GetValue<double>();
bool B(JsonNode? n) => n!.GetValue<bool>();
string S(JsonNode? n) => n!.GetValue<string>();
T Enumerate<T>(JsonNode? n) where T : struct => Enum.Parse<T>(S(n).Replace("_", ""), ignoreCase: true);

ScreenConfiguration Configuration(JsonNode s) => new((int)F(s["width"]), (int)F(s["height"]), (int)F(s["smallestWidth"]),
    (int)MathF.Round(F(s["density"]) * 160), F(s["fontScale"]),
    B(s["landscape"]) ? ScreenConfiguration.OrientationLandscape : ScreenConfiguration.OrientationPortrait, 0)
    { WidthDp = F(s["width"]), HeightDp = F(s["height"]), SmallestWidthDp = F(s["smallestWidth"]) };

ScreenSnapshot Snapshot(JsonNode s) => new(F(s["width"]), F(s["height"]), F(s["smallestWidth"]), F(s["density"]), F(s["fontScale"]),
    B(s["landscape"]), B(s["multiWindow"]), Enumerate<DeviceClass>(s["device"]));

JsonObject Answer(string op, JsonNode c)
{
    Context? ctx = c["screen"] is { } screen ? new Context(Configuration(screen), B(screen["multiWindow"])) : null;
    switch (op)
    {
        case "factor":
        {
            var m = Find($"To{strategies[S(c["strategy"])].Module}Dp", typeof(float))!;
            return Value(Call(m, 1f, ctx, Enumerate<DpQualifier>(c["qualifier"]), Enumerate<Inverter>(c["inverter"]),
                B(c["ignoreMultiWindow"]), B(c["aspectRatio"]), c["sensitivity"] is { } k ? F(k) : (float?)null));
        }
        case "name":
        {
            // PascalCase of the family name: pwhdpLwia -> PWHdpLwia.
            var prefix = strategies[S(c["strategy"])].Prefix;
            var name = prefix + char.ToUpperInvariant(S(c["name"])[prefix.Length]) + S(c["name"])[(prefix.Length + 1)..];
            return Named(name, F(c["base"]), ctx!);
        }
        case "size":
        {
            var (kind, px) = (S(c["kind"]), B(c["px"]) ? "Px" : "");
            return Named($"{strategies[S(c["strategy"])].Prefix}S{kind}{px}", F(c["base"]), ctx!);
        }
        case "space":
        {
            var name = S(c["axis"]) switch { "SMALL_WIDTH" => "SpaceSwDp", "WIDTH" => "SpaceWDp", _ => "SpaceHDp" };
            return Named(name, F(c["percent"]), ctx!);
        }
        case "unit":
        case "radius":
        {
            var unitCtx = new Context(new ScreenConfiguration(300, 533, 300, (int)MathF.Round(F(c["density"]) * 160), F(c["fontScale"]), 1, 0),
                false, F(c["ppi"]));
            if (op == "radius")
                return S(c["from"]) == "diameter"
                    ? Value(DimenPhysicalUnits.RadiusFromDiameter(F(c["value"]), Enumerate<UnitType>(c["unit"]), unitCtx))
                    : Value(DimenPhysicalUnits.RadiusFromCircumference(F(c["value"]), Enumerate<UnitType>(c["unit"]), unitCtx));
            string Title(JsonNode? n) => char.ToUpperInvariant(S(n)[0]) + S(n)[1..];
            return Value((float)typeof(DimenPhysicalUnits).GetMethod($"To{Title(c["to"])}From{Title(c["unit"])}")!.Invoke(null, [F(c["value"]), unitCtx])!);
        }
        case "resize":
            return Value(new ResizeRangePx(F(c["min"]), F(c["max"]), F(c["step"])).ResolveFitting(x => x <= F(c["limit"])));
        case "resizeSteps":
        {
            var steps = new ResizeRangePx(F(c["min"]), F(c["max"]), F(c["step"])).Steps;
            return new() { ["count"] = steps.Length, ["first"] = steps[0], ["last"] = steps[^1] };
        }
        case "expression":
        {
            ScalingStrategy strategy;
            try { strategy = ScalingStrategies.Formula(S(c["formula"])); }
            catch (Exception e) when (e is ArgumentException or FormatException) { return new() { ["error"] = true }; }
            return Value(strategy.Resolve(Snapshot(c["screen"]!)).Scale(F(c["base"])));
        }
        case "document":
            ScalingStrategies.ResetForTesting();
            try { ScalingStrategies.LoadJson(S(c["document"])); return new() { ["accepted"] = true }; }
            catch (Exception e) when (e is ArgumentException or FormatException or JsonException or KeyNotFoundException) { return new() { ["accepted"] = false }; }
        case "custom":
        {
            var text = S(c["document"]);
            if (!documents.TryGetValue(text, out var loaded))
            {
                ScalingStrategies.ResetForTesting();
                documents[text] = loaded = ScalingStrategies.LoadJson(text);
            }
            var r = loaded[S(c["strategy"])].Resolve(Snapshot(c["screen"]!));
            var value = F(c["base"]);
            return new()
            {
                ["factor"] = r.Factor, ["dp"] = r.Scale(value), ["spDp"] = r.ScaleSpDp(value),
                ["rules"] = new JsonArray(r.AppliedRules.Select(x => (JsonNode)x!).ToArray()),
            };
        }
        default:
            return Unsupported(op);
    }
}

using var output = new StreamWriter(args[1]);
foreach (var line in File.ReadLines(args[0]))
{
    var request = JsonNode.Parse(line)!;
    var answer = Answer(S(request["op"]), request["in"]!);
    answer["id"] = S(request["id"]);
    output.WriteLine(answer.ToJsonString());
}

internal sealed class Context(ScreenConfiguration configuration, bool multiWindow, float? xdpi = null) : IAppDimensContext
{
    public ScreenConfiguration Configuration => configuration;
    public float Density => configuration.DensityDpi / 160f;
    public float Xdpi => xdpi ?? configuration.DensityDpi;
    public bool IsInMultiWindowMode => multiWindow;
    public UiModeType UiModeType => UiModeType.Normal;
    public IDisposable RegisterConfigurationListener(Action listener) => new Nothing();

    private sealed class Nothing : IDisposable { public void Dispose() { } }
}
