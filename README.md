# solar eclipse

**solar eclipse** is a modern, client-side gorilla tag mod menu built on the stupid template. it features a world-space ugui menu with procedural rounded/gradient sprites, 20 theme presets, an always-on quick monitor panel on the in-game computermonitor screen, a matching desktop overlay, and a large collection of movement, advantage, overpowered, safety, visual, and legacy mods — all client-side with no new rpcs beyond what the game's own gorillacomputer already uses.

## preview images
<img width="495" height="316" alt="screenshot 2026-12-24 163539" src="https://github.com/user-attachments/assets/4d028daa-da9d-4e5a-a3bf-35bb0e2adf9a" />
<img width="250" alt="screenshot 2026-12-24 163549" src="https://github.com/user-attachments/assets/a8dd1b9a-efe9-4c7d-854d-666330c48f9f" />

## menu name
**solar eclipse** (configurable in `plugininfo.cs`)

## installation

1. download or clone this repository
2. change your `<gamepath>` (gorilla tag directory) in `directory.build.props` if required
3. change the menu name in `plugininfo.cs` if desired
4. edit the menu visuals in `menu/settings.cs` and `classes/modernui.cs`
5. add buttons in `menu/buttons.cs`
6. build with `dotnet build solareclipse.csproj -p:ci=true -t:rebuild -v:quiet` or `ctrl` + `shift` + `b` in visual studio — the dll is copied to your plugins folder automatically unless `ci=true` is set
7. launch gorilla tag — the menu appears when you open your wrist computer

## menu controls

**vr (default):** hold your wrist computer button to open/close the menu. tap buttons with either hand. the menu floats in front of your holding hand.

**desktop/keyboard:** hold the keyboard button (`q` by default) to open the menu on screen. left-click buttons with your mouse.

## features

### modern world-space menu
- procedural rounded/gradient sliced sprites, shadow/glow, textmeshpro text (bahnschrift bold/regular, fallback segoe ui → arial → tmp default)
- invisible boxcollider trigger hitboxes under the menu root (layer 0 keyboard mode / layer 2 vr mode)
- menu held 15 cm in front of the holding hand so it no longer clips through your palm/fingers
- hitbox front faces sit flush with the visible panel so taps trigger on contact

### 20 theme presets
solar eclipse, midnight, neon grape, cyber lime, crimson, oceanic, sunset, glacier, royal gold, emerald, cotton candy, monochrome, vaporwave, amber, blood moon, arctic, paper, toxic, cobalt, aurora

change themes in **settings → theme presets [20]** or cycle quickly with **settings → next theme**.

### quick monitor panel (always-on computer monitor)
a compact always-on dashboard drawn on the active gorillacomputer monitor screen. follows the monitor's screen rect and rebuilds with the active theme.
interaction: left mouse click (desktop) or tap with either hand (vr). text fields capture physical keyboard while selected (enter applies, esc cancels).

### desktop overlay (`classes/desktopoverlay.cs`)
same quick monitor panel as a **screen space - overlay** canvas on your pc screen, visible at all times — not just when standing at an in-game computer monitor. sits in the top-right corner (sorting order 100). all buttons delegate to `quickmonitorui.instance`, so drafts and feedback are shared with the monitor panel.

## mods by category

### movement mods
wasd move, wasd fly, fly, teleport gun, speed boost, low gravity, super jump, glide, air jump, freeze, key turn, quick turn, burst dash, double jump, wall jump, wall slide, slide, auto step, grapple pull, glide key, change wasd speed

### advantage mods
save position, teleport to saved, undo teleport, dash, dash back/left/right, long jump, high leap, sprint key, auto run, auto jump, strafe boost, air control, save/teleport slots 1-5, teleport nearest/farthest player, drop to ground, long step, step back/left/right, copy position, ground checkpoint, teleport to checkpoint, anchor, tiny/small/big/giant/normal size, player count, nearest player distance, show speed, show heading, face nearest player, follow nearest player, fall rescue, long arms, longer arms, crazy arms

### overpowered mods
launch up, jetpack, ground slam, zero gravity, hyper speed, teleport up, spin

### safety mods
anti report disconnect, anti report alert

### visual mods
fullbright, no fog, player tracers, hand trails, hide body, player name tags, no shadows, player beacons, player highlighter

### other mods
reset all mods, slow motion, fast motion, show position, clear notifications, gunlib fix

### eclipse extra mods (ported & renamed)
tag blaster, tag wave, tag aura, tap tag, vanish, spectre, phase ray, restore ray, rig breaker

### legacy mods (ported from previous menu)
legacy invisible, legacy ghost, legacy rig gun, legacy grab rig, legacy spaz rig, legacy freeze limbs, legacy paralyze rig, legacy chicken rig, legacy amputate rig, legacy decapitate rig, legacy auto dance, legacy helicopter, legacy beyblade, legacy noclip, legacy tiny size, legacy big size, legacy giant size, legacy normal size, legacy backflip, legacy spin head, legacy upside down head, legacy broken neck, legacy backwards head, legacy sideways head, legacy boop, legacy destroy gun, legacy anti report, legacy tag gun, legacy reconnect, legacy fly towards gun, legacy slingshot fly, legacy reverse velocity, legacy bird fly, legacy iron man, legacy spider man, legacy wall walk, legacy bunny hop, legacy strafe, legacy air swim, legacy flick jump, legacy tag all, legacy tag aura, legacy fake report menu, legacy head bang, legacy flip hands, legacy remove blindfold, legacy chams/xray/nametags/playertracers (stubs)

## technical notes

- **client-side only:** all mods run locally. no new rpcs or network calls beyond what the game's own gorillacomputer already does.
- **bepinex assemblypublicizer:** enabled in `solareclipse.csproj` for `assembly-csharp` so the panel can reuse the computer's own client-side name/room check and color/queue routines.
- **build target:** `netstandard2.1`, c# 8 compatible.
- **compile-verified:** logic-reviewed and build-tested. no live vr runtime testing available.

## file structure

```
solareclipse.menu-v1.0.0/
├── plugin.cs                # plugin entry point, starts quick monitor + desktop overlay
├── plugininfo.cs            # plugin metadata (name, guid, version)
├── solareclipse.csproj      # project file (netstandard2.1, assemblypublicizer)
├── readme.md                # this file
├── classes/
│   ├── modernui.cs          # procedural sprites, 20 theme presets, ui helpers
│   ├── quickmonitorui.cs    # in-game monitor dashboard
│   ├── desktopoverlay.cs    # pc screen overlay mirroring quick monitor
│   ├── rigmanager.cs        # rig lookup helpers
│   ├── buttoninfo.cs        # button data structure
│   ├── buttoncollider.cs    # invisible hitbox trigger handler
│   ├── colorchanger.cs      # gradient color cycling
│   └── extgradient.cs       # gradient sprite generation
├── menu/
│   ├── main.cs              # menu creation, positioning, hitboxes
│   ├── buttons.cs           # all button definitions by category
│   └── settings.cs          # themes, legacy color sync, misc settings
├── mods/
│   ├── advantage.cs         # teleport, save positions, arm reach, size, info
│   ├── movement.cs          # wasd, fly, platforms, grapple, freeze, speed
│   ├── overpowered.cs       # launch, jetpack, slam, zero-g, spin
│   ├── eclipseextra.cs      # tag gun/wave/aura/tap, vanish, spectre, phase/restore ray, rig breaker
│   ├── legacymods.cs        # ported mods from previous menu (rig/fun/visual/safety/room)
│   ├── safety.cs            # anti-report
│   ├── visual.cs            # fullbright, fog, tracers, name tags, beacons, highlighter
│   ├── other.cs             # slow/fast motion, position, notifications, gunlib fix
│   └── settings/
│       └── movement.cs      # movement settings (fly speed)
├── notifications/
│   ├── library.cs           # notification system
│   ├── playerjoin.cs        # join notifications
│   └── playerleave.cs       # leave notifications
└── patches/
    └── internal/            # harmony patches for game integration
```

---

**compile-verified only.** no live vr runtime testing is available. test in a private room before using in public.
