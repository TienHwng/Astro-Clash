# Astro-Clash Mobile: Recoil Arena — Installation and Play

Draft by TV1 (Core & Integration). Items marked **[TO FILL IN]** (NEEDS FILLING IN) or **[TO CONFIRM]** (NEEDS CONFIRMATION) or **[TO TEST]** / **[TO MEASURE]** (NEEDS TESTING / MEASURING) must be updated after the release is finalized.

## 1. Build Information

| Item | Value |
| --- | --- |
| Unity | 6000.3.26f1 |
| Netcode for GameObjects | 2.13.3 |
| Package name (Android / iOS) | `com.astroclash.mobile` |
| Version | 1.0 (Android version code 1) |
| Screen orientation | Landscape |
| APK commit / tag | **[TO FILL IN]** |
| Tested devices | **[CẦN ĐIỀN: phone model, Android version]** |

All devices playing together must use a build from the **same commit**. Different NGO versions or different code will not connect.

## 2. Installation

### Android
1. Copy `AstroClash_Mobile_v1.0.apk` to the phone.
2. Allow installation from unknown sources when the system asks.
3. Open **Astro-Clash**.

### PC / Mac (to host or test)
Open the build file in the `Builds/` folder. Or open the project with Unity 6000.3.26f1 and press Play.

## 3. How to Play

- Use the joystick to rotate the ship. The ship fires in that direction and is pushed back (recoil).
- Use recoil to move in the zero-gravity arena.
- Each ship has 3 HP. Being hit costs 1 HP; at 0 the ship explodes and respawns after about 3 seconds.
- Ammo is limited and slowly reloads.

### Match Rules
- Each match lasts **120 seconds**.
- Destroying an opponent adds 1 kill.
- When time runs out, the player with more kills wins. Equal kills, or no kills at all, is a draw (DRAW). Playing alone shows TIME UP.
- The result screen shows each player's kills. The **host** presses **Play Again** to start a new match (resets time, kills and HP). Clients wait at *Waiting for host...*.

### Controls
All platforms use the same interface: joystick at the bottom left; **FIRE**, **DASH** and **POWER** buttons at the bottom right.

| Action | Phone | PC |
| --- | --- | --- |
| Rotate ship and aim | Drag the joystick | **W A S D** or arrow keys (or drag the joystick with the mouse) |
| Fire | FIRE button | **Enter** or click the FIRE button with the mouse |
| Dash (hold to orbit, release to stop) | DASH button | **Space**, right mouse button or the DASH button |
| Use Power-Up | POWER button | the **'** key (single quote), **Q** or the POWER button |

## 4. Multiplayer

### Same Wi-Fi (LAN)
1. Both devices connect to the same Wi-Fi network.
2. The host device chooses **Host**. Enter the IP and port if needed (default port **[CẦN XÁC NHẬN: 7777]**).
3. The other device enters the host's IP and chooses **Join**.
4. If the connection fails, check whether the host's firewall blocks UDP traffic to that port.

### Over the Internet via Tailscale
A TV1 friend tried it and reported success. There are no accompanying logs yet. When data is available, fill in here:
- Host's Tailscale IP: **[TO FILL IN]**
- Port: **[TO FILL IN]**
- Whether the UDP firewall needs to be opened: **[TO FILL IN]**

### iOS
The iOS build has not yet been tested on a real iPhone. During the build, the post-build script `Assets/_Project/Scripts/Editor/IOSPostBuild.cs` adds `NSLocalNetworkUsageDescription` so iOS allows local network connections.

## 5. Building from Source

1. Install Unity 6000.3.26f1 (with Android Build Support, and iOS Build Support if needed).
2. Install **Git LFS** (`git lfs install`) before cloning, because the repo stores `.png` and `.wav` files with LFS.
3. Open the project and select the scene `GameScene_Quang`.
4. **File → Build Profiles**, select Android (or iOS), then Build.
5. Do not update packages (Input System, Multiplayer Services...) between builds, so the versions stay the same.

## 6. Known Issues

Only what has actually been observed is recorded here.

| Issue | Impact | Notes |
| --- | --- | --- |
| TMP warning *No Font Asset* | Does not block play | Waiting for TV2 to assign a font |
| Warning *Rigidbody2D but no NetworkRigidbody2D* on the ship prefab | No error seen | Component not added because it would change how physics is synced. Only consider it if ships stutter over the network |
| iOS not tested on a real device | Unknown | Only a plan to build for the iOS Simulator so far |
| Tailscale has no logs | Not confirmed with data | See section 4 |
| Losing connection mid-match (TC-06) | **[TO TEST]** | |
| Playing 10 matches in a row (TC-07) | **[TO TEST]** | |
| FPS and memory on a real device (TC-09) | **[TO MEASURE]** | Record KPIs only after real measurement |
