## What's changed

`Net.Agora.Fastboard.Android` advances to **1.8.4.1**, on `com.github.netless-io:fastboard-android`
**1.8.4** (netless released it on 2026-12-03). The binding revision resets to 1 with the new native line.
The daily upstream check asked for it in
[#35](https://github.com/sbokatuk/Net.Agora.Android/issues/35). It takes in 1.8.3 as well, which
netless released the day before.

It needs `Net.Agora.Whiteboard.Android` 2.16.140.1. Fastboard 1.8.4 is built against
`whiteboard-android` 2.16.140 and calls API that doesn't exist below it.

### Breaking: implement the new listener methods

`IFastRoomListener` gains `OnIllusionQueuePressure`, `OnActionQueueError` and `OnActionFrameResult`.
They have default bodies in Java, but a .NET class that implements the listener and leaves one of them
out crashes the app with `Java.Lang.AbstractMethodError` when Fastboard forwards that event. Leaving a
room raises `OnIllusionQueuePressure`, so the sample, unchanged, crashed on its first `Disconnect`.
Implement all three, even as empty methods. The sample's listener now does.

Fastboard 1.8.3 also forwards `OnRoomInitializationProgress` and `OnPreloadStateChange` to the
`ICommonCallback` an app passes to `FastRoom.SetCommonCallback`. The Whiteboard 2.16.140.1 release
note shows a .NET `ICommonCallback` without `OnRoomInitializationProgress` crashing on join, so
implement both there too. That path wasn't tested through Fastboard.

### What netless changed

From netless's own changelog and commits, 1.8.3 and 1.8.4:

- **Whiteboard.** 1.8.3 moves to `whiteboard-android` 2.16.139 and 1.8.4 to 2.16.140. The Whiteboard
  2.16.140.1 release note lists what those bring, including the upload queue.
- **Upload queue (1.8.4).** The room's queue pressure, queue errors and per-frame results reach
  `IFastRoomListener` through the three methods above.
- **Frankfurt (1.8.3).** `FastRegion.Eu` joins rooms in netless's Europe (Frankfurt) region.
  `FastRegion.GbLon` is now marked obsolete in favour of it, and still maps to the London region it
  always did.
- **Callbacks (1.8.3).** Room initialization progress and preload results are forwarded to the app's
  common callback, as above.

`Fastboard.Version` now returns `1.8.4`. In 1.8.2.1 it still returned `1.8.1`, netless's
constant that hadn't been updated; 1.8.4 updates it.

### .NET API changes

16 public types and members are added, and nothing is removed or changed, the same on all three target
frameworks. This count comes from a metadata dump of the published 1.8.2.1 and of this package.

- The three `IFastRoomListener` methods above, with `IllusionQueuePressureEventArgs`,
  `ActionQueueErrorEventArgs` and `ActionFrameResultEventArgs`, each with a constructor and an
  `Event` property.
- `FastRegion.Eu`.
- Fastboard's own plumbing, which apps don't call: three `Notify…` methods on
  `Internal.FastRoomContext`.

Code that uses `FastRegion.GbLon` now gets warning `CS0618`.

### Supply chain

`build/checksums.txt` records the new SHA-256 for `fastboard-android` 1.8.4. The `.pom`'s only
dependency change is `whiteboard-android`, from 2.16.131 to 2.16.140, which this package takes from
`Net.Agora.Whiteboard.Android` 2.16.140.1. The `.aar`'s `proguard.txt` is byte-identical to 1.8.2's,
so the keep rules this package carries and its `PackageReference`s stay where they were.

## Packages

| Package | Version | Native |
| --- | --- | --- |
| `Net.Agora.Fastboard.Android` | 1.8.4.1 | `com.github.netless-io:fastboard-android` 1.8.4 |

Target frameworks: `net8.0-android34.0`, `net9.0-android35.0`, `net10.0-android36.0`.

On net9 and net10 the `Xamarin.AndroidX.AppCompat` pin stays on the 1.7.0.x line: 1.7.1 pulls a Lifecycle
newer than .NET MAUI 9 pins and NU1107s any MAUI consumer.

## Tested

Before release, on Android emulators: device suites on net8 and net10 and with R8 shrinking. Two
copies of the sample joined a live room outside China with the toolbar working, drew strokes that
appeared on the other, switched to read-only and back, and left and rejoined, in a Release build as
well.
