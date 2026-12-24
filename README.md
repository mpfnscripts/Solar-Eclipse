# Solar Eclipse

**Solar Eclipse** is a modern, client-side Gorilla Tag mod menu built on the Stupid Template. It features a world-space uGUI menu with procedural rounded/gradient sprites, 20 theme presets, an always-on Quick Monitor Panel on the in-game computer monitor, a matching desktop overlay, and a large collection of movement, advantage, overpowered, safety, visual, and legacy mods — all client-side with no new RPCs beyond what the game's own GorillaComputer already uses.

## Preview Images
<img width="495" height="316" alt="Screenshot 2026-12-24 163539" src="https://github.com/user-attachments/assets/4d028daa-da9d-4e5a-a3bf-35bb0e2adf9a" />
<img width="744" height="971" alt="Screenshot 2026-12-24 163549" src="https://github.com/user-attachments/assets/a8dd1b9a-efe9-4c7d-854d-666330c48f9f" />

## Menu Name
**Solar Eclipse** (configurable in `PluginInfo.cs`)

## Installation

1. Download or clone this repository
2. Change your `<GamePath>` (Gorilla Tag directory) in `Directory.Build.props` if required
3. Change the menu name in `PluginInfo.cs` if desired
4. Edit the menu visuals in `Menu/Settings.cs` and `Classes/ModernUI.cs`
5. Add buttons in `Menu/Buttons.cs`
6. Build with `dotnet build SolarEclipse.csproj -p:CI=TRUE -t:Rebuild -v:quiet` or `Ctrl` + `Shift` + `B` in Visual Studio — the DLL is copied to your plugins folder automatically unless `CI=TRUE` is set
7. Launch Gorilla Tag — the menu appears when you open your wrist computer

## Menu Controls

**VR (default):** Hold your wrist computer button to open/close the menu. Tap buttons with either hand. The menu floats in front of your holding hand.

**Desktop/Keyboard:** Hold the keyboard button (`Q` by default) to open the menu on screen. Left-click buttons with your mouse.

## Features

### Modern World-Space Menu
- Procedural rounded/gradient sliced sprites, shadow/glow, TextMeshPro text (Bahnschrift Bold/Regular, fallback Segoe UI → Arial → TMP default)
- Invisible `BoxCollider` trigger hitboxes under the menu root (layer 0 keyboard mode / layer 2 VR mode)
- Menu held 15 cm in front of the holding hand so it no longer clips through your palm/fingers
- Hitbox front faces sit flush with the visible panel so taps trigger on contact

### 20 Theme Presets
Solar Eclipse, Midnight, Neon Grape, Cyber Lime, Crimson, Oceanic, Sunset, Glacier, Royal Gold, Emerald, Cotton Candy, Monochrome, Vaporwave, Amber, Blood Moon, Arctic, Paper, Toxic, Cobalt, Aurora

Change themes in **Settings → Theme Presets [20]** or cycle quickly with **Settings → Next Theme**.

### Quick Monitor Panel (Always-On Computer Monitor)
A compact always-on dashboard drawn on the active GorillaComputer monitor screen. Follows the monitor's screen rect and rebuilds with the active theme.
Interaction: left mouse click (desktop) or tap with either hand (VR). Text fields capture physical keyboard while selected (Enter applies, Esc cancels).

### Desktop Overlay (`Classes/DesktopOverlay.cs`)
Same Quick Monitor Panel as a **Screen Space - Overlay** canvas on your PC screen, visible at all times — not just when standing at an in-game computer monitor. Sits in the top-right corner (sorting order 100). All buttons delegate to `QuickMonitorUI.Instance`, so drafts and feedback are shared with the monitor panel.

## Mods by Category

### Movement Mods
WASD Move, WASD Fly, Fly, Teleport Gun, Speed Boost, Low Gravity, Super Jump, Glide, Air Jump, Freeze, Key Turn, Quick Turn, Burst Dash, Double Jump, Wall Jump, Wall Slide, Slide, Auto Step, Grapple Pull, Glide Key, Change WASD Speed

### Advantage Mods
Save Position, Teleport to Saved, Undo Teleport, Dash, Dash Back/Left/Right, Long Jump, High Leap, Sprint Key, Auto Run, Auto Jump, Strafe Boost, Air Control, Save/Teleport Slots 1-5, Teleport Nearest/Farthest Player, Drop to Ground, Long Step, Step Back/Left/Right, Copy Position, Ground Checkpoint, Teleport to Checkpoint, Anchor, Tiny/Small/Big/Giant/Normal Size, Player Count, Nearest Player Distance, Show Speed, Show Heading, Face Nearest Player, Follow Nearest Player, Fall Rescue, Long Arms, Longer Arms, Crazy Arms

### Overpowered Mods
Launch Up, Jetpack, Ground Slam, Zero Gravity, Hyper Speed, Teleport Up, Spin

### Safety Mods
Anti Report Disconnect, Anti Report Alert

### Visual Mods
Fullbright, No Fog, Player Tracers, Hand Trails, Hide Body, Player Name Tags, No Shadows, Player Beacons, Player Highlighter

### Other Mods
Reset All Mods, Slow Motion, Fast Motion, Show Position, Clear Notifications, Gunlib Fix

### Eclipse Extra Mods (ported & renamed)
Tag Blaster, Tag Wave, Tag Aura, Tap Tag, Vanish, Spectre, Phase Ray, Restore Ray, Rig Breaker

### Legacy Mods (ported from previous menu)
Legacy Invisible, Legacy Ghost, Legacy Rig Gun, Legacy Grab Rig, Legacy Spaz Rig, Legacy Freeze Limbs, Legacy Paralyze Rig, Legacy Chicken Rig, Legacy Amputate Rig, Legacy Decapitate Rig, Legacy Auto Dance, Legacy Helicopter, Legacy Beyblade, Legacy Noclip, Legacy Tiny Size, Legacy Big Size, Legacy Giant Size, Legacy Normal Size, Legacy Backflip, Legacy Spin Head, Legacy Upside Down Head, Legacy Broken Neck, Legacy Backwards Head, Legacy Sideways Head, Legacy Boop, Legacy Destroy Gun, Legacy Anti Report, Legacy Tag Gun, Legacy Reconnect, Legacy Fly Towards Gun, Legacy Slingshot Fly, Legacy Reverse Velocity, Legacy Bird Fly, Legacy Iron Man, Legacy Spider Man, Legacy Wall Walk, Legacy Bunny Hop, Legacy Strafe, Legacy Air Swim, Legacy Flick Jump, Legacy Tag All, Legacy Tag Aura, Legacy Fake Report Menu, Legacy Head Bang, Legacy Flip Hands, Legacy Remove Blindfold, Legacy Chams/Xray/NameTags/PlayerTracers (stubs)

## Technical Notes

- **Client-side only:** All mods run locally. No new RPCs or network calls beyond what the game's own `GorillaComputer` already does.
- **BepInEx AssemblyPublicizer:** Enabled in `SolarEclipse.csproj` for `Assembly-CSharp` so the panel can reuse the computer's own client-side name/room check and color/queue routines.
- **Build target:** `netstandard2.1`, C# 8 compatible.
- **Compile-verified:** Logic-reviewed and build-tested. No live VR runtime testing available.

## File Structure

```
SolarEclipse.Menu-v1.0.0/
├── Plugin.cs                # Plugin entry point, starts Quick Monitor + Desktop Overlay
├── PluginInfo.cs            # Plugin metadata (name, GUID, version)
├── SolarEclipse.csproj      # Project file (netstandard2.1, AssemblyPublicizer)
├── readme.md                # This file
├── Classes/
│   ├── ModernUI.cs          # Procedural sprites, 20 theme presets, UI helpers
│   ├── QuickMonitorUI.cs    # In-game monitor dashboard
│   ├── DesktopOverlay.cs    # PC screen overlay mirroring Quick Monitor
│   ├── RigManager.cs        # Rig lookup helpers
│   ├── ButtonInfo.cs        # Button data structure
│   ├── ButtonCollider.cs    # Invisible hitbox trigger handler
│   ├── ColorChanger.cs      # Gradient color cycling
│   └── ExtGradient.cs       # Gradient sprite generation
├── Menu/
│   ├── Main.cs              # Menu creation, positioning, hitboxes
│   ├── Buttons.cs           # All button definitions by category
│   └── Settings.cs          # Themes, legacy color sync, misc settings
├── Mods/
│   ├── Advantage.cs         # Teleport, save positions, arm reach, size, info
│   ├── Movement.cs          # WASD, fly, platforms, grapple, freeze, speed
│   ├── Overpowered.cs       # Launch, jetpack, slam, zero-G, spin
│   ├── EclipseExtra.cs      # Tag gun/wave/aura/tap, vanish, spectre, phase/restore ray, rig breaker
│   ├── LegacyMods.cs        # Ported mods from previous menu (rig/fun/visual/safety/room)
│   ├── Safety.cs            # Anti-report
│   ├── Visual.cs            # Fullbright, fog, tracers, name tags, beacons, highlighter
│   ├── Other.cs             # Slow/fast motion, position, notifications, gunlib fix
│   └── Settings/
│       └── Movement.cs      # Movement settings (fly speed)
├── Notifications/
│   ├── Library.cs           # Notification system
│   ├── PlayerJoin.cs        # Join notifications
│   └── PlayerLeave.cs       # Leave notifications
└── Patches/
    └── Internal/            # Harmony patches for game integration
```

---

**Compile-verified only.** No live VR runtime testing is available. Test in a private room before using in public.
