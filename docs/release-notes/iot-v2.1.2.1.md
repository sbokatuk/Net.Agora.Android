# Agora Link 2.1.2.1 for Android

Ships the app-side SDK from the upstream 2.1.2 release, including its embedded RTC and RTM engines. Its native libraries support arm64-v8a and armeabi-v7a. Use the matching device-side SDK specified by Agora.

The 2.x client exposes connection and stream operations through `IConnectionMgr` and `IConnectionObj`. Applications using the 1.x account, device, call or alarm managers should stay on 1.3.0.2 until they migrate. The separate embedded-device RTSALite SDK has a different API.

The release AAR returns `AIotSdk_2.1.0.0` from its client version getter and contains RTC 4.2.6.231. Its ARM shared libraries are built for 4 KB pages. Applications requiring 16 KB page support need updated native binaries from Agora.

[Upstream 2.1.2 release](https://github.com/AgoraIO-Community/ag-iot-android-app/releases/tag/release_2.1.2)
