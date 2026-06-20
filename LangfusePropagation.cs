using System.Diagnostics;
using OpenTelemetry;

namespace OpenTelemetryLangFuseRepro;

internal static class LangfuseContext
{
    private static readonly AsyncLocal<IReadOnlyDictionary<string, object?>?> _current = new();
    public static IReadOnlyDictionary<string, object?>? Current
    {
        get => _current.Value;
        set => _current.Value = value;
    }
}

internal sealed class LangfuseBaggageProcessor : BaseProcessor<Activity>
{
    public override void OnStart(Activity activity)
    {
        if (LangfuseContext.Current is not { } ctx) return;
        foreach (var kv in ctx)
            activity.SetTag(kv.Key, kv.Value);
    }
}