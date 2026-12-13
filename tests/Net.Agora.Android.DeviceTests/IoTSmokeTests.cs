#if AGORA_IOT
using Agora.IoT;

namespace Net.Agora.Android.DeviceTests;

public static class SmokeTests
{
    public static Action<string> Reporter { get; set; } = _ => { };

    public static SmokeTest[] All =>
    [
        new("queries the bundled native RTC engine", ReportsRtcVersion),
        new("reads the Agora Link client version", ReportsSdkVersion),
    ];

    private static void ReportsRtcVersion()
    {
        using var engine = Java.Lang.Class.ForName("io.agora.rtc2.RtcEngine", true, Application.Context.ClassLoader);
        using var getter = engine.GetMethod("getSdkVersion");
        using var result = getter.Invoke(null);
        var version = result?.ToString();
        if (string.IsNullOrWhiteSpace(version))
            throw new InvalidOperationException("The bundled native RTC engine returned no SDK version.");

        Reporter(version);
    }

    private static void ReportsSdkVersion()
    {
        var sdk = AIotAppSdkFactory.Instance ?? throw new InvalidOperationException("Agora Link factory returned null.");
        var version = sdk.SdkVersion;
        if (string.IsNullOrWhiteSpace(version))
            throw new InvalidOperationException("Agora Link did not return its SDK version.");

        Reporter(version);
    }
}
#endif
