# DEAD ZONE: OUTBREAK — Android edition

This is a standalone mobile edition packaged as an offline Android WebView game. It does not require Unity, a Unity license, a remote server, or network access while playing.

The original Unity project remains in `UnityProject/`. This Android edition is a separate 2D top-down adaptation of the prototype's survival loop: movement, infected waves, health, supply collection, and extraction.

## Build

Requires JDK 17, Gradle 8.9, and Android SDK Platform 35.

From this directory run:

`gradle --no-daemon :app:assembleDebug`

Output:

`app/build/outputs/apk/debug/app-debug.apk`

GitHub Actions builds the same APK and uploads it as `DEAD-ZONE-OUTBREAK-APK`.
