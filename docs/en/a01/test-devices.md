# Test Devices and Android API Levels

> Results of tasks COL-06 (test devices) and COL-10 (Minimum and Target API Level) in `task-split.md`, for A01 section 3.4 and NFR-08. Owner: Huy, with Hưng helping. Started 2026-11-03.
> Friends who lend a phone are named by letter only (A, B, C); no real names go into A01.

## Test Devices (COL-06)

| ID | Owner | Model | OS version | Chip | RAM | Screen | Covers |
| --- | --- | --- | --- | --- | --- | --- | --- |
| DEV-01 | Hưng | Apple iPhone 17 (2025) | iOS 26 (ships with it) | Apple A19, 3 nm, 6-core CPU, 5-core GPU | 8 GB | 6.3" OLED, 2622 × 1206, ProMotion up to 120 Hz | iOS, high end |
| DEV-02 | Friend A | Samsung Galaxy S23+ (2023) | Shipped with Android 13; One UI 8 (Android 16) has reached the S23 series. Exact version `TODO(team)` | Snapdragon 8 Gen 2 for Galaxy, 4 nm, 8-core CPU, Adreno 740 GPU | 8 GB | 6.6" Dynamic AMOLED 2X, 2340 × 1080, 48–120 Hz | Android, high end |
| DEV-03 | Friend B | `TODO(team)` | Android `TODO(team)` | | | | Android |
| DEV-04 | Friend C | `TODO(team)` | iOS `TODO(team)` | | | | iOS |
| DEV-05 | Emulator (Android Studio) | Android Virtual Device (suggested settings) | Android 8.0 (API 26) | x86_64 image | 2 GB | 1920 × 1080 | Oldest Android the game supports (O-9, NFR-08) |

Sources for DEV-01: [AppleInsider, 2025-09-09](https://appleinsider.com/articles/25/09/09/apples-base-iphone-17-grows-up-with-a-better-screen-improved-cameras), [Engadget](https://www.engadget.com/mobile/smartphones/the-iphone-17-boasts-a-larger-display-with-promotion-support-and-a-120hz-refresh-rate-173429663.html). For DEV-02: [Tom's Guide](https://www.tomsguide.com/news/samsung-galaxy-s23-plus-specs), [GSMArena](https://m.gsmarena.com/_galaxy_s23+-12083.php), [Notebookcheck on One UI 8](https://www.notebookcheck.net/Samsung-Galaxy-S23-including-the-S23-FE-gets-the-One-UI-8-update.1127288.0.html). Read the exact OS version on each phone before measuring (iPhone: Settings > General > About; Samsung: Settings > About phone > Software information), since it changes with updates.

Still to check once the models of DEV-02–DEV-04 are known:

- NFR-01 is measured "on a mid-range Android phone (4 GB RAM)". DEV-02 is a high-end phone (8 GB), so DEV-03 should fit that class; if it is high end too, add an emulator or borrow a 4 GB phone and say so in section 3.4.
- DEV-05 only proves that the game installs and starts on API 26. An emulator says nothing about FPS or battery, so COL-09 measures on DEV-01–DEV-04 only.
- iOS on a real device is Could in the outline (section 2). With two iPhones now available, the team can test it; whether that raises its priority is a decision for `decisions.md`.

## Minimum and Target API Level (COL-10)

Checked on Hưng's machine on 2026-11-03; Player Settings fixed in the Unity Editor on 2026-11-04.

| Item | Value | Note |
| --- | --- | --- |
| Unity Editor | 6000.3.26f1 | |
| Android SDK platforms installed with Unity | android-34, 35, 36, 37.0 | Folder `PlaybackEngines/AndroidPlayer/SDK/platforms` of the Editor |
| Android build-tools | 36.0.0 | |
| Minimum API Level wanted | 26 (Android 8.0) | Decision O-9 |
| Target API Level wanted | 36 (Android 16) | Google Play requirement since 2026-08-31 (NFR-08) |
| Minimum API Level in Player Settings | 26 (`AndroidMinSdkVersion: 26`) | Set 2026-11-04. On 2026-11-03 it was wrongly 36 (only Android 16 phones could install) |
| Target API Level in Player Settings | 36 (`AndroidTargetSdkVersion: 36`) | Set 2026-11-04. On 2026-11-03 it was "Automatic", which builds against API 37 on this machine |
| Build test | Pending | Khôi builds and installs on DEV-02, DEV-03 and DEV-05 |

Fixed in the Unity Editor (not by editing `ProjectSettings.asset`) on 2026-11-04: Edit > Project Settings > Player > Android > Other Settings > Identification:

- Minimum API Level: **Android 8.0 'Oreo' (API level 26)**.
- Target API Level: **Android 16.0 (API level 36)**, chosen by number, not Automatic, so every machine builds the same target whatever SDKs it has.

Still to do in Khôi's test build: check the merged manifest of the build `minSdkVersion 26`, `targetSdkVersion 36`.
