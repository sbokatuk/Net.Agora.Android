## What's changed

`Net.Agora.Whiteboard.Android` advances to **2.16.140.1**, on `com.github.netless-io:whiteboard-android`
**2.16.140** (netless tagged it on 2026-12-03). `DSBridge-Android` stays at `nl_dsb_v3.0.4`. The
binding revision stays at 1 on the new native line. The daily upstream check asked for 2.16.138 in
[#34](https://github.com/sbokatuk/Net.Agora.Android/issues/34); 2.16.139 and 2.16.140 followed within
the week, and this takes the newest.

### Breaking: implement the new listener methods

2.16.140 adds Java default methods that the SDK now calls during a normal session. A .NET class that
implements the listener but leaves one of them out crashes the app with `Java.Lang.AbstractMethodError`
when the SDK calls it. Seen on this release:

- **`IRoomListener`**: `OnIllusionQueuePressure`, `OnActionQueueError` and `OnActionFrameResult`.
  Leaving a room calls `OnIllusionQueuePressure`, so a listener without it crashes on `Disconnect`.
- **`ICommonCallback`**: `OnRoomInitializationProgress`. Joining a room calls it, so a callback passed
  to `WhiteSdk` without it crashes on `JoinRoom`.

Implement them, even as empty methods, in every listener you hand to the SDK. The sample's
`IRoomListener` now does. On 2.16.137.1 the same app, with an empty `ICommonCallback`, joined and left
without a crash, so this is new with this release.

### What netless changed

From netless's own changelog and commits, 2.16.138 to 2.16.140:

- **WebSocket close-wait (2.16.138).** The embedded bridge restores the standard WebSocket state
  constants, so it no longer waits out a close timeout on a socket that's already closed.
- **Room initialization progress (2.16.139).** `ICommonCallback.OnRoomInitializationProgress` reports
  each stage of a join, from the native call through the web side to each component.
- **Upload queue (2.16.139, 2.16.140).** `RoomParams.ActionQueue` configures how local drawing is
  batched and uploaded, per room. The room reports queue pressure, queue errors and, if
  `RoomParams.EnableActionFrameResult` is set, a result per uploaded frame, through the three new
  `IRoomListener` methods. `Room.GetIllusionQueueLength` reads the queue's length, and fails with
  `UnsupportedBridgeMethod` on bridge resources too old to answer. Leaving now preserves the current
  room's queued settlements, in netless's words.
- **Slide (2.16.139).** `SlideAppOptions` gains 19 options: 18 nullable switches and limits, where
  `null` keeps the Slide default, and a fixed frame size in CSS pixels. Volume queries go through
  the current room and reject a value outside 0 to 1 with `InvalidSlideVolume`. An invalid Slide
  error index is reported as -1, and index 0 stays 0. Slide recovery and log export work with older
  WebView message syntax.
- **Bridge.** 2.16.139 embeds `white-web-sdk` 2.16.64, `window-manager` 1.0.30, `appliance-plugin`
  1.1.50 and `app-slide` 0.2.111; 2.16.140 embeds bridge build `adc4096` from netless's master.

On the action queue's default, netless's sources disagree: the Java doc on
`RoomParams.setActionQueue` says leaving it `null` keeps the old behaviour, while Fastboard 1.8.4's
README says the 2.16.140 bundle turns the queue on when it's `null`, and that
`new ActionQueueOptions(false)` turns it off. This wasn't checked here.

### .NET API changes

99 public types and members are added and nothing is removed or changed, the same on all three
target frameworks. This count comes from a metadata dump of the published 2.16.137.1 and of this
package, leaving out each bound class's generated `JniPeerMembers`, `ThresholdClass` and
`ThresholdType`.

- `Agora.Whiteboard.Domain.ActionQueueOptions` and `ActionQueueEvent.Pressure`, `.Error` and
  `.FrameResult`, with `RoomParams.ActionQueue` and `RoomParams.EnableActionFrameResult`.
- The three `IRoomListener` methods above, with `IllusionQueuePressureEventArgs`,
  `ActionQueueErrorEventArgs` and `ActionFrameResultEventArgs`, and `Room.GetIllusionQueueLength`.
- `Agora.Whiteboard.Domain.RoomInitializationProgressEvent` and
  `ICommonCallback.OnRoomInitializationProgress`.
- On `WhiteSdkConfiguration.SlideAppOptions`: `Resize`, `DisableClickDebounce`, `EnableTracking`,
  `EnableAutoForward`, `Antialias`, `AutoFPS`, `AutoResolution`, `EnableNvidiaDetect`,
  `EnableWebAudio`, `UseLocalCache`, `SkipActionWhenFrozen`, `JustSildeReadonly`, `EnableHotKey`,
  `TransitionResolutionLevel`, `LocalGifMaxCompressedBytes`, `LocalGifMaxWorkingSetBytes`,
  `ResourceTimeout`, `SetupReadyTimeout` and `FixedFrameSize`, and the new `SlideFixedFrameSize`.
- The SDK's own plumbing, which apps don't call: `LifecycleHost.AcceptsInitializationEvent` and
  `UnwrapRoomEvent`, `SdkJsInterfaceImpl.RoomInitializationProgress`, three `Fire…` methods on
  `RoomJsInterfaceImpl`, and three abstract `Fire…` methods on `Internal.IRoomDelegate`.

The `.pom`'s dependencies are the same as 2.16.137's (`DSBridge-Android` `nl_dsb_v3.0.4`, `gson`
2.10.1, `okhttp` 4.11.0, `webkit` 1.1.0, `annotation` 1.1.0), so no `PackageReference` moves. The
`.aar` still ships no `proguard.txt`, so the keep rules this package carries are still needed.

### Supply chain

`build/checksums.txt` records the new SHA-256 for `whiteboard-android` 2.16.140, and was checked
against the tag: the `.aar`'s 14 asset entries are byte-identical to `sdk/src/main/assets/whiteboard/`
at 2.16.140, the annotated tag peels to `75ab8e0`, and `WhiteSdk` reports that version.

### Fastboard

`Net.Agora.Fastboard.Android` 1.8.2.1 works with this release: joining, leaving and joining again
with its toolbar were tested on this pairing. It does not bring it in by itself, though. Its
dependency on this package is a minimum of 2.16.134.1, and NuGet restores the lowest version that
satisfies it, so an app gets 2.16.140.1 only by referencing `Net.Agora.Whiteboard.Android`
2.16.140.1 directly, or through `Net.Agora.Fastboard.Android` 1.8.4.1. Either way, the app's room
and callback listeners must then implement the new methods described under Breaking. Fastboard
1.8.4 is built against `whiteboard-android` 2.16.140, so `Net.Agora.Fastboard.Android` 1.8.4.1
needs this release and follows it.

## Packages

| Package | Version | Native |
| --- | --- | --- |
| `Net.Agora.Whiteboard.Android` | 2.16.140.1 | `com.github.netless-io:whiteboard-android` 2.16.140 + `DSBridge-Android` `nl_dsb_v3.0.4` |

Target frameworks: `net8.0-android34.0`, `net9.0-android35.0`, `net10.0-android36.0`.

## Tested

Before release, on Android emulators: device suites on net8 and net10, and with R8 shrinking. Two
copies of the sample joined a live room outside China, and strokes went both ways between them.
Leaving and joining again worked, in a Release build as well, and the Fastboard 1.8.2.1 sample joined
the same room on this version.
