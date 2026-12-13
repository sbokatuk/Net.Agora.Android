using System.Text;
using Agora.IoT;

namespace Net.Agora.Sample.IoT.Android;

/// <summary>Initialize the Agora Link client, inspect its connections, and release it.</summary>
public partial class MainPage : ContentPage
{
    private readonly StringBuilder _log = new();
    private IAgoraIotAppSdk? _sdk;

    public MainPage()
    {
        InitializeComponent();

        SamplePrefill.Fill(AppIdEntry, "AppId");
        SamplePrefill.Fill(NodeIdEntry, "IoTNodeId");
    }

    private void OnInitClicked(object sender, EventArgs e)
    {
        var appId = AppIdEntry.Text?.Trim();
        var nodeId = NodeIdEntry.Text?.Trim();
        var token = TokenEntry.Text?.Trim();

        if (string.IsNullOrEmpty(appId) || string.IsNullOrEmpty(nodeId) || string.IsNullOrEmpty(token))
        {
            Append("Enter the app ID, local node ID and node token.");
            return;
        }

        var sdk = AIotAppSdkFactory.Instance;
        if (sdk is null)
        {
            Append("AIotAppSdkFactory.Instance returned null");
            return;
        }

        // The SDK takes a Context, like the RTC engines do — hence a sample that is Android-only
        // all the way down rather than a MAUI page with an #if.
        var parameters = new IAgoraIotAppSdk.InitParam
        {
            MContext = Platform.CurrentActivity?.ApplicationContext,
            MAppId = appId,
            MLocalNodeId = nodeId,
            MLocalNodeToken = token,
        };

        var result = sdk.Initialize(parameters);
        Append($"initialize returned {result}");

        if (result != 0)
        {
            return;
        }

        _sdk = sdk;
        InitButton.IsEnabled = false;
        StateButton.IsEnabled = true;
        ReleaseButton.IsEnabled = true;
    }

    private void OnStateClicked(object sender, EventArgs e)
    {
        if (_sdk is null)
        {
            return;
        }

        var connections = _sdk.ConnectionMgr?.ConnectionList;
        Append($"SDK {_sdk.SdkVersion}, active connections: {connections?.Count ?? 0}");
    }

    private void OnReleaseClicked(object sender, EventArgs e)
    {
        _sdk?.Release();
        _sdk = null;

        Append("released");
        InitButton.IsEnabled = true;
        StateButton.IsEnabled = false;
        ReleaseButton.IsEnabled = false;
    }

    private void Append(string message) => MainThread.BeginInvokeOnMainThread(() =>
    {
        _log.AppendLine($"{DateTime.Now:HH:mm:ss}  {message}");
        StatusLabel.Text = _log.ToString();
    });

    protected override void OnHandlerChanged()
    {
        base.OnHandlerChanged();

        if (Handler is null)
        {
            _sdk?.Release();
            _sdk = null;
        }
    }
}
