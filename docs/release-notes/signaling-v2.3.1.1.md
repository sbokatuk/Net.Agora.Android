# Agora Signaling 2.3.1.1

The binding uses Agora RTM Lite 2.3.1 for Android. It shares the AOSL 1.3.16 native library with Video and Voice.

RTM 2.3.1 supports multiple clients. Keep the instance returned by `RtmClient.Create(config)` and call `client.Release()` when finished. The native SDK removed the singleton accessor, the old connection-state callback and the presence online-status method. Use the link-state callback for connection changes.
