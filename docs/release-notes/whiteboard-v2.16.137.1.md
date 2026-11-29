## What's changed

`Net.Agora.Whiteboard.Android` advances to **2.16.137.1**, on `com.github.netless-io:whiteboard-android`
**2.16.137** (netless released it on 2026-11-13). `DSBridge-Android` stays at `nl_dsb_v3.0.4`. The
binding revision stays at 1 on the new native line. This is the bump the daily upstream check asked
for in [#24](https://github.com/sbokatuk/Net.Agora.Android/issues/24).

### What netless changed

From netless's own changelog and commits, 2.16.135 to 2.16.137:

- **Rejoining a room (2.16.137).** Destroying the board's host now releases its hold on the room
  straight away, so a new board doesn't wait for the old one's leave to time out. Joining again on
  the same view, after leaving, and after the page reloads or navigates all work. If leaving the
  previous room fails or times out, the new join goes ahead and the old room's callbacks are
  ignored.
- **Room API errors (2.16.137).** An error the web side returns is reported as an error, instead of
  being decoded as if it were the result.
- **Optional preloading (2.16.135, 2.16.136).** The SDK can prepare its resources before a room is
  joined: the room model, built-in apps such as Slide, and the appliance plugin's workers. All of it
  is off unless you turn it on, and it never holds up a join.
- **Bridge.** The embedded web bundle moves to `white-web-sdk` 2.16.63, `window-manager` 1.0.29,
  `appliance-plugin` 1.1.49 and `app-slide` 0.2.109.

### .NET API changes

25 public members are added, and nothing is removed or changed. The same on all three target
frameworks:

- `WhiteSdk.PrepareCompletion(IPromise)`, `WhiteSdk.PrepareCompletion(long, IPromise)` and
  `WhiteSdk.CancelPreparation()`, to wait for (or abandon) the preparation the SDK starts when it's
  constructed.
- On `WhiteSdkConfiguration`: `EnableModelPreload`, `PreloadBuiltinApps`,
  `EnablePreLoadAppliancePlugin` and `AppliancePluginOptions`. Set them before constructing the SDK.
- `WhiteSdkConfiguration.SlideAppOptions.EnableSharedMediaVolume`.
- `Agora.Whiteboard.Domain.WhitePreloadResult` (`State`, `Message`, `IsValid`), reported through the
  new `ICommonCallback.OnPreloadStateChange(WhitePreloadResult)`. That method has a default
  implementation, so existing implementers still compile.
- `LifecycleHost.Destroy()` and `DocumentNavigating(Object)`, plus `DocumentNavigating(Object)` on
  `Internal.SdkJsInterfaceImpl`. These are the SDK's own plumbing for the rejoin fix; apps don't
  call them.

The `.pom`'s dependencies are the same as 2.16.134's (`DSBridge-Android` `nl_dsb_v3.0.4`, `gson`
2.10.1, `okhttp` 4.11.0, `webkit` 1.1.0, `annotation` 1.1.0), so no `PackageReference` moves. The
`.aar` still ships no `proguard.txt`, so the keep rules this package carries are still needed.

### Supply chain

`build/checksums.txt` records the new SHA-256 for `whiteboard-android` 2.16.137, and was checked
against the tag: the `.aar`'s hash-named assets are byte-identical to `sdk/src/main/assets/whiteboard/`
at 2.16.137, the annotated tag peels to `61212b9`, and `WhiteSdk` reports that version.

### Fastboard

`Net.Agora.Fastboard.Android` 1.8.2.1 picks this release up: its dependency on this package has a
minimum and no maximum. Joining a room with its toolbar was tested on this pairing.

## Packages

| Package | Version | Native |
| --- | --- | --- |
| `Net.Agora.Whiteboard.Android` | 2.16.137.1 | `com.github.netless-io:whiteboard-android` 2.16.137 + `DSBridge-Android` `nl_dsb_v3.0.4` |

Target frameworks: `net8.0-android34.0`, `net9.0-android35.0`, `net10.0-android36.0`.

## Tested

Before release, on Android emulators: device suites on net8 and net10, and with R8 shrinking. The
sample joined a live room outside China, and strokes went both ways between it and an iOS client
in that room. Leaving and joining again worked, in a Release build as well, and the Fastboard
sample joined the same room on this version.
