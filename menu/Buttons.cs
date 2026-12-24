using SolarEclipse.Classes;
using SolarEclipse.Mods;
using static SolarEclipse.Menu.Main;
using static SolarEclipse.Settings;

namespace SolarEclipse.Menu
{
    public class Buttons
    {


        public static ButtonInfo[][] buttons = new ButtonInfo[][]
        {
            new ButtonInfo[] { 
                new ButtonInfo { buttonText = "Settings", method =() => currentCategory = 1, isTogglable = false, toolTip = "Opens the main settings page for the menu."},

                new ButtonInfo { buttonText = "Room Mods", method =() => currentCategory = 4, isTogglable = false, toolTip = "Opens the room mods tab."},
                new ButtonInfo { buttonText = "Movement Mods", method =() => currentCategory = 5, isTogglable = false, toolTip = "Opens the movement mods tab."},
                new ButtonInfo { buttonText = "Safety Mods", method =() => currentCategory = 6, isTogglable = false, toolTip = "Opens the safety mods tab."},
                new ButtonInfo { buttonText = "Visual Mods", method =() => currentCategory = 8, isTogglable = false, toolTip = "Opens the visual mods tab."},
                new ButtonInfo { buttonText = "Overpowered Mods", method =() => currentCategory = 9, isTogglable = false, toolTip = "Opens the overpowered mods tab."},
                new ButtonInfo { buttonText = "Advantage Mods", method =() => currentCategory = 10, isTogglable = false, toolTip = "Opens the advantage mods tab."},
                new ButtonInfo { buttonText = "Other Mods", method =() => currentCategory = 7, isTogglable = false, toolTip = "Opens the other mods tab."},
            },

            new ButtonInfo[] { 
                new ButtonInfo { buttonText = "Return to Main", method =() => currentCategory = 0, isTogglable = false, toolTip = "Returns to the main page of the menu."},
                new ButtonInfo { buttonText = "Menu", method =() => currentCategory = 2, isTogglable = false, toolTip = "Opens the settings for the menu."},
                new ButtonInfo { buttonText = "Movement", method =() => currentCategory = 3, isTogglable = false, toolTip = "Opens the movement settings for the menu."},
                new ButtonInfo { buttonText = "Themes", overlapText = "Theme Presets [20]", method =() => currentCategory = 11, isTogglable = false, toolTip = "Opens the 20 menu theme presets."},
                new ButtonInfo { buttonText = "Next Theme", method =() => NextTheme(), isTogglable = false, toolTip = "Cycles to the next menu theme preset."},
            },

            new ButtonInfo[] { 
                new ButtonInfo { buttonText = "Return to Settings", method =() => currentCategory = 1, isTogglable = false, toolTip = "Returns to the main settings page for the menu."},
                new ButtonInfo { buttonText = "Right Hand", enableMethod =() => rightHanded = true, disableMethod =() => rightHanded = false, toolTip = "Puts the menu on your right hand."},
                new ButtonInfo { buttonText = "Notifications", enableMethod =() => disableNotifications = false, disableMethod =() => disableNotifications = true, enabled = !disableNotifications, toolTip = "Toggles the notifications."},
                new ButtonInfo { buttonText = "FPS Counter", enableMethod =() => fpsCounter = true, disableMethod =() => fpsCounter = false, enabled = fpsCounter, toolTip = "Toggles the FPS counter."},
                new ButtonInfo { buttonText = "Disconnect Button", enableMethod =() => disconnectButton = true, disableMethod =() => disconnectButton = false, enabled = disconnectButton, toolTip = "Toggles the disconnect button."},
            },

            new ButtonInfo[] { 
                new ButtonInfo { buttonText = "Return to Settings", method =() => currentCategory = 1, isTogglable = false, toolTip = "Returns to the main settings page for the menu."},

                new ButtonInfo { buttonText = "Change Fly Speed", overlapText = "Change Fly Speed [Normal]", method =() => Mods.Settings.Movement.ChangeFlySpeed(), isTogglable = false, toolTip = "Changes the speed of the fly mod."},
            },

            new ButtonInfo[] { 
                new ButtonInfo { buttonText = "Return to Main", method =() => currentCategory = 0, isTogglable = false, toolTip = "Returns to the main page of the menu."},

                new ButtonInfo { buttonText = "Disconnect", method =() => NetworkSystem.Instance.ReturnToSinglePlayer(), isTogglable = false, toolTip = "Disconnects you from the room."},
            },

            new ButtonInfo[] { 
                new ButtonInfo { buttonText = "Return to Main", method =() => currentCategory = 0, isTogglable = false, toolTip = "Returns to the main page of the menu."},

                new ButtonInfo { buttonText = "WASD Move", method =() => Movement.WASDMove(), enableMethod =() => Movement.ResetWASDMove(), disableMethod =() => Movement.ResetWASDMove(), toolTip = "WASD to move, Space/Ctrl up/down, Shift fast, hold right mouse to look around."},
                new ButtonInfo { buttonText = "Platforms", method =() => Movement.Platforms(), toolTip = "Spawns platforms on your hands when pressing grip."},
                new ButtonInfo { buttonText = "Fly", method =() => Movement.Fly(), toolTip = "Sends you forward when holding A."},
                new ButtonInfo { buttonText = "Teleport Gun", method =() => Movement.TeleportGun(), toolTip = "Teleports you to wherever your pointer is when pressing trigger."},
                new ButtonInfo { buttonText = "WASD fly", method =() => Movement.WASDFly(), toolTip = "Allows you to fly with WASD"},
                new ButtonInfo { buttonText = "Speed Boost", method =() => Movement.SpeedBoost(), toolTip = "Raises base locomotion speed (maxJumpSpeed / jumpMultiplier) like the previous menu."},
                new ButtonInfo { buttonText = "Low Gravity", method =() => Movement.LowGravity(), toolTip = "Lets you fall slowly like you're on the moon."},
                new ButtonInfo { buttonText = "Super Jump", method =() => Movement.SuperJump(), enableMethod =() => Movement.ResetSuperJump(), toolTip = "Press the right trigger to jump high."},
                new ButtonInfo { buttonText = "Glide", method =() => Movement.Glide(), toolTip = "Hold right trigger while falling to glide slowly."},
                new ButtonInfo { buttonText = "Air Jump", method =() => Movement.AirJump(), enableMethod =() => Movement.ResetAirJump(), toolTip = "Press left trigger in mid-air to jump again."},
                new ButtonInfo { buttonText = "Freeze", method =() => Movement.Freeze(), enableMethod =() => Movement.EnableFreeze(), toolTip = "Holds you still in the spot where you turned it on."},

                
                new ButtonInfo { buttonText = "Key Turn", method =() => Movement.KeyTurn(), toolTip = "Hold the Left/Right arrow keys to turn left and right."},
                new ButtonInfo { buttonText = "Quick Turn", method =() => Movement.QuickTurn(), enableMethod =() => Movement.ResetQuickTurn(), disableMethod =() => Movement.ResetQuickTurn(), toolTip = "Press R to turn around 180 degrees."},
                new ButtonInfo { buttonText = "Burst Dash", method =() => Movement.BurstDash(), enableMethod =() => Movement.ResetBurstDash(), disableMethod =() => Movement.ResetBurstDash(), toolTip = "Press Left Shift or the right trigger to dash forward (short cooldown)."},
                new ButtonInfo { buttonText = "Double Jump", method =() => Movement.DoubleJump(), enableMethod =() => Movement.ResetDoubleJump(), disableMethod =() => Movement.ResetDoubleJump(), toolTip = "Press Space or the left trigger in mid-air for one extra jump."},
                new ButtonInfo { buttonText = "Wall Jump", method =() => Movement.WallJump(), enableMethod =() => Movement.ResetWallJump(), disableMethod =() => Movement.ResetWallJump(), toolTip = "Press Space or the left trigger while airborne next to a wall to jump off it."},
                new ButtonInfo { buttonText = "Wall Slide", method =() => Movement.WallSlide(), toolTip = "Slows your fall while you are next to a wall."},
                new ButtonInfo { buttonText = "Slide", method =() => Movement.Slide(), toolTip = "Hold Left Control or left grip while moving on the ground to slide faster."},
                new ButtonInfo { buttonText = "Auto Step", method =() => Movement.AutoStep(), enableMethod =() => Movement.ResetAutoStep(), disableMethod =() => Movement.ResetAutoStep(), toolTip = "Automatically climbs small ledges while you move."},
                new ButtonInfo { buttonText = "Grapple Pull", method =() => Movement.GrapplePull(), toolTip = "Hold right grip or G to pull yourself toward where you're looking."},
                new ButtonInfo { buttonText = "Glide Key", method =() => Movement.GlideKey(), toolTip = "Hold Space or right trigger while airborne to fall slowly."},
                new ButtonInfo { buttonText = "WASD Speed", method =() => Movement.ChangeWASDSpeed(), isTogglable = false, toolTip = "Cycles the speed used by WASD Move."},
            },

            new ButtonInfo[] { 
                new ButtonInfo { buttonText = "Return to Main", method =() => currentCategory = 0, isTogglable = false, toolTip = "Returns to the main page of the menu."},

                new ButtonInfo { buttonText = "Anti Report", method =() => Safety.AntiReportDisconnect(), toolTip = "Disconnects you when someone tries to report you."}, 
                new ButtonInfo { buttonText = "Anti Report Alert", method =() => Safety.AntiReportNotify(), toolTip = "Alerts you when someone is near your report button."},
            },

            new ButtonInfo[] { 
                new ButtonInfo { buttonText = "Return To Main", method =() => currentCategory = 0, isTogglable = false, toolTip = "Returns you to the main page of the menu."},
                new ButtonInfo { buttonText = "Gunlib Fix", method =() => Other.GunLibfix(), isTogglable = true, toolTip = "Fixes issue With IItemp Gunlib not disabling", enabled = true },
                new ButtonInfo { buttonText = "Reset All Mods", method =() => Other.ResetAllMods(), isTogglable = false, toolTip = "Disables every togglable mod."},
                new ButtonInfo { buttonText = "Slow Motion", method =() => Other.SlowMotion(), enableMethod =() => Other.EnableSlowMotion(), disableMethod =() => Other.DisableSlowMotion(), toolTip = "Slows the game down."},
                new ButtonInfo { buttonText = "Fast Motion", method =() => Other.FastMotion(), enableMethod =() => Other.EnableFastMotion(), disableMethod =() => Other.DisableFastMotion(), toolTip = "Speeds the game up."},
                new ButtonInfo { buttonText = "Show Position", method =() => Other.ShowPosition(), isTogglable = false, toolTip = "Shows your current coordinates in a notification."},
                new ButtonInfo { buttonText = "Clear Notifications", method =() => Other.ClearNotifications(), isTogglable = false, toolTip = "Clears all notifications from your screen."},

                
                new ButtonInfo { buttonText = "Tag Blaster", method =() => EclipseExtra.TagBlaster(), toolTip = "Hold right grip + trigger to tag the player you point at."},
                new ButtonInfo { buttonText = "Tag Wave", method =() => EclipseExtra.TagWave(), isTogglable = false, toolTip = "Tag every other player in the room once."},
                new ButtonInfo { buttonText = "Tag Aura", method =() => EclipseExtra.TagAura(), enableMethod =() => { }, disableMethod =() => { }, toolTip = "Tags players within 4 m while enabled."},
                new ButtonInfo { buttonText = "Tap Tag", method =() => EclipseExtra.TapTag(), enableMethod =() => { }, disableMethod =() => { }, toolTip = "Tags players you touch while enabled."},
                new ButtonInfo { buttonText = "Vanish", method =() => EclipseExtra.Vanish(), enableMethod =() => EclipseExtra.EnableVanish(), disableMethod =() => EclipseExtra.DisableVanish(), toolTip = "Hides your rig far below the map."},
                new ButtonInfo { buttonText = "Spectre", method =() => EclipseExtra.Spectre(), enableMethod =() => EclipseExtra.EnableSpectre(), disableMethod =() => EclipseExtra.DisableSpectre(), toolTip = "Freezes your body in place for others."},
                new ButtonInfo { buttonText = "Phase Ray", method =() => EclipseExtra.PhaseRay(), toolTip = "Hold right grip + trigger to make a target invisible to you."},
                new ButtonInfo { buttonText = "Restore Ray", method =() => EclipseExtra.RestoreRay(), toolTip = "Hold right grip + trigger to restore a target's visibility."},
                new ButtonInfo { buttonText = "Rig Breaker", method =() => EclipseExtra.RigBreaker(), toolTip = "Breaks your active hand links."},

                
                new ButtonInfo { buttonText = "Legacy Invisible", method =() => LegacyMods.LegacyInvisible(), enableMethod =() => LegacyMods.EnableLegacyInvisible(), disableMethod =() => LegacyMods.DisableLegacyInvisible(), toolTip = "Hides your rig far below the map (legacy style)."},
                new ButtonInfo { buttonText = "Legacy Ghost", method =() => LegacyMods.LegacyGhost(), enableMethod =() => LegacyMods.EnableLegacyGhost(), disableMethod =() => LegacyMods.DisableLegacyGhost(), toolTip = "Toggles your rig enabled/disabled (legacy ghost)."},
                new ButtonInfo { buttonText = "Legacy Rig Gun", method =() => LegacyMods.LegacyRigGun(), toolTip = "Hold right grip + trigger to teleport your rig to where you point."},
                new ButtonInfo { buttonText = "Legacy Grab Rig", method =() => LegacyMods.LegacyGrabRig(), toolTip = "While holding right grip, your rig follows your hand."},
                new ButtonInfo { buttonText = "Legacy Spaz Rig", method =() => LegacyMods.LegacySpazRig(), enableMethod =() => LegacyMods.EnableLegacySpazRig(), disableMethod =() => LegacyMods.DisableLegacySpazRig(), toolTip = "Randomizes hand/head tracking offsets while holding trigger."},
                new ButtonInfo { buttonText = "Legacy Freeze Limbs", method =() => LegacyMods.LegacyFreezeRigLimbs(), toolTip = "Freezes your rig at body position (legacy style)."},
                new ButtonInfo { buttonText = "Legacy Paralyze Rig", method =() => LegacyMods.LegacyParalyzeRig(), toolTip = "Freezes your rig and hands in place."},
                new ButtonInfo { buttonText = "Legacy Chicken Rig", method =() => LegacyMods.LegacyChickenRig(), toolTip = "Puts your hands behind your back like a chicken."},
                new ButtonInfo { buttonText = "Legacy Amputate Rig", method =() => LegacyMods.LegacyAmputateRig(), toolTip = "Detaches your arms at the sides."},
                new ButtonInfo { buttonText = "Legacy Decapitate Rig", method =() => LegacyMods.LegacyDecapitateRig(), toolTip = "Rotates your head backward."},
                new ButtonInfo { buttonText = "Legacy Auto Dance", method =() => LegacyMods.LegacyAutoDance(), toolTip = "Makes your rig dance rhythmically."},
                new ButtonInfo { buttonText = "Legacy Helicopter", method =() => LegacyMods.LegacyHelicopter(), toolTip = "Spins your rig upward like a helicopter."},
                new ButtonInfo { buttonText = "Legacy Beyblade", method =() => LegacyMods.LegacyBeyblade(), toolTip = "Spins your rig in place."},
                new ButtonInfo { buttonText = "Legacy Tiny Size", method =() => LegacyMods.LegacyTinySize(), toolTip = "Sets your size to 0.5x (legacy style)."},
                new ButtonInfo { buttonText = "Legacy Big Size", method =() => LegacyMods.LegacyBigSize(), toolTip = "Sets your size to 1.5x (legacy style)."},
                new ButtonInfo { buttonText = "Legacy Giant Size", method =() => LegacyMods.LegacyGiantSize(), toolTip = "Sets your size to 2x (legacy style)."},
                new ButtonInfo { buttonText = "Legacy Normal Size", method =() => LegacyMods.LegacyNormalSize(), toolTip = "Resets your size to normal (legacy style)."},
                new ButtonInfo { buttonText = "Legacy Backflip", method =() => LegacyMods.LegacyBackflip(), toolTip = "Performs a backflip."},
                new ButtonInfo { buttonText = "Legacy Spin Head", method =() => LegacyMods.LegacySpinHead(), toolTip = "Spins your head around."},
                new ButtonInfo { buttonText = "Legacy Upside Down Head", method =() => LegacyMods.LegacyUpsideDownHead(), toolTip = "Flips your head upside down."},
                new ButtonInfo { buttonText = "Legacy Broken Neck", method =() => LegacyMods.LegacyBrokenNeck(), toolTip = "Breaks your neck."},
                new ButtonInfo { buttonText = "Legacy Backwards Head", method =() => LegacyMods.LegacyBackwardsHead(), toolTip = "Turns your head backwards."},
                new ButtonInfo { buttonText = "Legacy Sideways Head", method =() => LegacyMods.LegacySidewaysHead(), toolTip = "Turns your head sideways."},
                new ButtonInfo { buttonText = "Legacy Boop", method =() => LegacyMods.LegacyBoop(), toolTip = "Taps your nose forward."},
                new ButtonInfo { buttonText = "Legacy Destroy Gun", method =() => LegacyMods.LegacyDestroyGun(), toolTip = "Hold right grip + trigger to destroy a target rig."},
                new ButtonInfo { buttonText = "Legacy Tag Gun", method =() => LegacyMods.LegacyTagGun(), toolTip = "Hold right grip + trigger to tag the player you point at."},
                new ButtonInfo { buttonText = "Legacy Reconnect", method =() => LegacyMods.LegacyReconnect(), toolTip = "Disconnects and reconnects to the room."},

                
                new ButtonInfo { buttonText = "Legacy Fly Towards Gun", method =() => LegacyMods.LegacyFlyTowardsGun(), toolTip = "Fly toward where you point."},
                new ButtonInfo { buttonText = "Legacy Slingshot Fly", method =() => LegacyMods.LegacySlingshotFly(), toolTip = "Slingshot yourself forward."},
                new ButtonInfo { buttonText = "Legacy Reverse Velocity", method =() => LegacyMods.LegacyReverseVelocity(), toolTip = "Reverse your current velocity."},
                new ButtonInfo { buttonText = "Legacy Bird Fly", method =() => LegacyMods.LegacyBirdFly(), toolTip = "Flap to fly upward."},
                new ButtonInfo { buttonText = "Legacy Iron Man", method =() => LegacyMods.LegacyIronMan(), toolTip = "Fly forward with hand thrusters (hold grip)."},
                new ButtonInfo { buttonText = "Legacy Spider Man", method =() => LegacyMods.LegacySpiderMan(), toolTip = "Grapple to where you point."},
                new ButtonInfo { buttonText = "Legacy Wall Walk", method =() => LegacyMods.LegacyWallWalk(), toolTip = "Stick to walls (legacy style)."},
                new ButtonInfo { buttonText = "Legacy Bunny Hop", method =() => LegacyMods.LegacyBunnyHop(), toolTip = "Auto-jump when grounded."},
                new ButtonInfo { buttonText = "Legacy Strafe", method =() => LegacyMods.LegacyStrafe(), toolTip = "Boost strafe movement speed."},
                new ButtonInfo { buttonText = "Legacy Air Swim", method =() => LegacyMods.LegacyAirSwim(), toolTip = "Swim through the air while falling."},
                new ButtonInfo { buttonText = "Legacy Flick Jump", method =() => LegacyMods.LegacyFlickJump(), toolTip = "Jump with extra force."},

                
                new ButtonInfo { buttonText = "Legacy Tag All", method =() => LegacyMods.LegacyTagAll(), toolTip = "Tag every player in the room."},
                new ButtonInfo { buttonText = "Legacy Tag Aura", method =() => LegacyMods.LegacyTagAura(), enableMethod =() => { }, disableMethod =() => { }, toolTip = "Tag players near you while enabled."},

                
                new ButtonInfo { buttonText = "Legacy Fake Report Menu", method =() => LegacyMods.LegacyFakeReportMenu(), toolTip = "Shows a fake report menu (stub)."},

                
                new ButtonInfo { buttonText = "Legacy Head Bang", method =() => LegacyMods.LegacyHeadBang(), toolTip = "Bang your head forward."},
                new ButtonInfo { buttonText = "Legacy Flip Hands", method =() => LegacyMods.LegacyFlipHands(), toolTip = "Flip your hands around."},

                
                new ButtonInfo { buttonText = "Legacy Remove Blindfold", method =() => LegacyMods.LegacyRemoveBlindfold(), toolTip = "Removes prop hunt blindfold."},
            },
            new ButtonInfo[] { 
                new ButtonInfo { buttonText = "Return To Main", method =() => currentCategory = 0, isTogglable = false, toolTip = "Returns you to the main page of the menu."},
                new ButtonInfo { buttonText = "Fullbright", method =() => Visual.Fullbright(), enableMethod =() => Visual.EnableFullbright(), disableMethod =() => Visual.DisableFullbright(), toolTip = "Lights up the whole map."},
                new ButtonInfo { buttonText = "No Fog", method =() => Visual.NoFog(), enableMethod =() => Visual.EnableNoFog(), disableMethod =() => Visual.DisableNoFog(), toolTip = "Removes distance fog."},
                new ButtonInfo { buttonText = "Player Tracers", method =() => Visual.PlayerTracers(), disableMethod =() => Visual.DisablePlayerTracers(), toolTip = "Draws lines to every player in the room."},
                new ButtonInfo { buttonText = "Hand Trails", enableMethod =() => Visual.EnableHandTrails(), disableMethod =() => Visual.DisableHandTrails(), toolTip = "Leaves trails behind your hands."},
                new ButtonInfo { buttonText = "Hide Body", enableMethod =() => Visual.EnableHideBody(), disableMethod =() => Visual.DisableHideBody(), toolTip = "Hides your gorilla body from your own view."},
                new ButtonInfo { buttonText = "Player Name Tags", method =() => Visual.PlayerNameTags(), disableMethod =() => Visual.DisablePlayerNameTags(), toolTip = "Shows player names above their heads."},
                new ButtonInfo { buttonText = "No Shadows", enableMethod =() => Visual.EnableNoShadows(), disableMethod =() => Visual.DisableNoShadows(), toolTip = "Turns off shadows to help performance."},
                new ButtonInfo { buttonText = "Player Beacons", method =() => Visual.PlayerBeacons(), disableMethod =() => Visual.DisablePlayerBeacons(), toolTip = "Draws a tall beam above every player."},
                new ButtonInfo { buttonText = "Player Highlighter", method =() => Visual.PlayerHighlighter(), disableMethod =() => Visual.DisablePlayerHighlighter(), toolTip = "Highlights every player's body through walls."},
            },

            new ButtonInfo[] { 
                new ButtonInfo { buttonText = "Return To Main", method =() => currentCategory = 0, isTogglable = false, toolTip = "Returns you to the main page of the menu."},
                new ButtonInfo { buttonText = "Launch Up", method =() => Overpowered.LaunchUp(), isTogglable = false, toolTip = "Launches you straight up into the sky."},
                new ButtonInfo { buttonText = "Jetpack", method =() => Overpowered.Jetpack(), toolTip = "Hold right grip to fly upward."},
                new ButtonInfo { buttonText = "Ground Slam", method =() => Overpowered.GroundSlam(), toolTip = "Hold right trigger to slam straight down."},
                new ButtonInfo { buttonText = "Zero Gravity", method =() => Overpowered.ZeroGravity(), toolTip = "Stops you from falling so you float in place."},
                new ButtonInfo { buttonText = "Hyper Speed", method =() => Overpowered.HyperSpeed(), toolTip = "Extreme speed boost with a much higher cap."},
                new ButtonInfo { buttonText = "Teleport Up", method =() => Overpowered.TeleportUp(), isTogglable = false, toolTip = "Teleports you straight up by a few meters."},
                new ButtonInfo { buttonText = "Spin", method =() => Overpowered.Spin(), toolTip = "Spins your gorilla around."},
            },

            new ButtonInfo[] { 
                new ButtonInfo { buttonText = "Return To Main", method =() => currentCategory = 0, isTogglable = false, toolTip = "Returns you to the main page of the menu."},
                new ButtonInfo { buttonText = "Save Position", method =() => Advantage.SavePosition(), isTogglable = false, toolTip = "Saves your current position."},
                new ButtonInfo { buttonText = "Teleport to Saved", method =() => Advantage.TeleportToSavedPosition(), isTogglable = false, toolTip = "Teleports you back to your saved position."},
                new ButtonInfo { buttonText = "Dash", method =() => Advantage.Dash(), isTogglable = false, toolTip = "Launches you forward in the direction you're looking."},
                new ButtonInfo { buttonText = "Save Slot 2", method =() => Advantage.SavePosition2(), isTogglable = false, toolTip = "Saves your current position to a second slot."},
                new ButtonInfo { buttonText = "Teleport Slot 2", method =() => Advantage.TeleportToSavedPosition2(), isTogglable = false, toolTip = "Teleports you to your second saved position."},
                new ButtonInfo { buttonText = "Instant Stop", method =() => Advantage.InstantStop(), isTogglable = false, toolTip = "Instantly stops all of your movement."},
                new ButtonInfo { buttonText = "Step Forward", method =() => Advantage.StepForward(), isTogglable = false, toolTip = "Teleports you a short distance forward."},

                
                new ButtonInfo { buttonText = "Dash Back", method =() => Advantage.DashBack(), isTogglable = false, toolTip = "Launches you backward."},
                new ButtonInfo { buttonText = "Dash Left", method =() => Advantage.DashLeft(), isTogglable = false, toolTip = "Launches you to the left."},
                new ButtonInfo { buttonText = "Dash Right", method =() => Advantage.DashRight(), isTogglable = false, toolTip = "Launches you to the right."},
                new ButtonInfo { buttonText = "Long Jump", method =() => Advantage.LongJump(), isTogglable = false, toolTip = "Jumps far forward and upward."},
                new ButtonInfo { buttonText = "High Leap", method =() => Advantage.HighLeap(), isTogglable = false, toolTip = "Launches you very high into the air."},
                new ButtonInfo { buttonText = "Sprint Key", method =() => Advantage.SprintKey(), toolTip = "Hold Left Shift while moving to speed up."},
                new ButtonInfo { buttonText = "Auto Run", method =() => Advantage.AutoRun(), toolTip = "Continuously moves you forward in the direction you look."},
                new ButtonInfo { buttonText = "Auto Jump", method =() => Advantage.AutoJump(), enableMethod =() => Advantage.ResetAutoJump(), disableMethod =() => Advantage.ResetAutoJump(), toolTip = "Automatically jumps whenever you're on the ground."},
                new ButtonInfo { buttonText = "Strafe Boost", method =() => Advantage.StrafeBoost(), toolTip = "Boosts your sideways movement speed."},
                new ButtonInfo { buttonText = "Air Control", method =() => Advantage.AirControl(), toolTip = "Lets you move with WASD while in mid-air."},

                new ButtonInfo { buttonText = "Save Slot 3", method =() => Advantage.SavePosition3(), isTogglable = false, toolTip = "Saves your current position to slot 3."},
                new ButtonInfo { buttonText = "Teleport Slot 3", method =() => Advantage.TeleportToSavedPosition3(), isTogglable = false, toolTip = "Teleports you to saved position 3."},
                new ButtonInfo { buttonText = "Save Slot 4", method =() => Advantage.SavePosition4(), isTogglable = false, toolTip = "Saves your current position to slot 4."},
                new ButtonInfo { buttonText = "Teleport Slot 4", method =() => Advantage.TeleportToSavedPosition4(), isTogglable = false, toolTip = "Teleports you to saved position 4."},
                new ButtonInfo { buttonText = "Save Slot 5", method =() => Advantage.SavePosition5(), isTogglable = false, toolTip = "Saves your current position to slot 5."},
                new ButtonInfo { buttonText = "Teleport Slot 5", method =() => Advantage.TeleportToSavedPosition5(), isTogglable = false, toolTip = "Teleports you to saved position 5."},
                new ButtonInfo { buttonText = "Undo Teleport", method =() => Advantage.UndoTeleport(), isTogglable = false, toolTip = "Teleports you back to where you were before your last teleport."},
                new ButtonInfo { buttonText = "Teleport Nearest Player", method =() => Advantage.TeleportToNearestPlayer(), isTogglable = false, toolTip = "Teleports you to the closest other player."},
                new ButtonInfo { buttonText = "Teleport Farthest Player", method =() => Advantage.TeleportToFarthestPlayer(), isTogglable = false, toolTip = "Teleports you to the farthest other player."},
                new ButtonInfo { buttonText = "Drop to Ground", method =() => Advantage.DropToGround(), isTogglable = false, toolTip = "Teleports you down to the ground below you."},
                new ButtonInfo { buttonText = "Long Step", method =() => Advantage.LongStep(), isTogglable = false, toolTip = "Teleports you 5 meters forward."},
                new ButtonInfo { buttonText = "Step Back", method =() => Advantage.StepBack(), isTogglable = false, toolTip = "Teleports you 2.5 meters backward."},
                new ButtonInfo { buttonText = "Step Left", method =() => Advantage.StepLeft(), isTogglable = false, toolTip = "Teleports you 2.5 meters to the left."},
                new ButtonInfo { buttonText = "Step Right", method =() => Advantage.StepRight(), isTogglable = false, toolTip = "Teleports you 2.5 meters to the right."},
                new ButtonInfo { buttonText = "Copy Position", method =() => Advantage.CopyPosition(), isTogglable = false, toolTip = "Copies your current coordinates to the clipboard."},
                new ButtonInfo { buttonText = "Ground Checkpoint", method =() => Advantage.GroundCheckpoint(), toolTip = "Continuously records your last safe ground position."},
                new ButtonInfo { buttonText = "Teleport to Checkpoint", method =() => Advantage.TeleportToCheckpoint(), isTogglable = false, toolTip = "Teleports you to your last ground checkpoint."},
                new ButtonInfo { buttonText = "Anchor", method =() => Advantage.Anchor(), enableMethod =() => Advantage.EnableAnchor(), disableMethod =() => Advantage.DisableAnchor(), toolTip = "Sets an anchor; pulls you back if you go more than 12m away."},

                new ButtonInfo { buttonText = "Tiny Size", method =() => Advantage.TinySize(), isTogglable = false, toolTip = "Sets your size to 0.5x."},
                new ButtonInfo { buttonText = "Small Size", method =() => Advantage.SmallSize(), isTogglable = false, toolTip = "Sets your size to 0.75x."},
                new ButtonInfo { buttonText = "Big Size", method =() => Advantage.BigSize(), isTogglable = false, toolTip = "Sets your size to 1.5x."},
                new ButtonInfo { buttonText = "Giant Size", method =() => Advantage.GiantSize(), isTogglable = false, toolTip = "Sets your size to 2x."},
                new ButtonInfo { buttonText = "Normal Size", method =() => Advantage.NormalSize(), isTogglable = false, toolTip = "Resets your size back to normal."},

                new ButtonInfo { buttonText = "Player Count", method =() => Advantage.PlayerCount(), isTogglable = false, toolTip = "Shows how many other players are in the room."},
                new ButtonInfo { buttonText = "Nearest Player Distance", method =() => Advantage.NearestPlayerDistance(), isTogglable = false, toolTip = "Shows the name and distance of the closest player."},
                new ButtonInfo { buttonText = "Show Speed", method =() => Advantage.ShowSpeed(), isTogglable = false, toolTip = "Shows your current movement speed."},
                new ButtonInfo { buttonText = "Show Heading", method =() => Advantage.ShowHeading(), isTogglable = false, toolTip = "Shows the direction you are facing in degrees."},
                new ButtonInfo { buttonText = "Face Nearest Player", method =() => Advantage.FaceNearestPlayer(), toolTip = "Turns you to face the closest other player."},
                new ButtonInfo { buttonText = "Follow Nearest Player", method =() => Advantage.FollowNearestPlayer(), toolTip = "Automatically moves you toward the closest other player."},
                new ButtonInfo { buttonText = "Fall Rescue", method =() => Advantage.FallRescue(), toolTip = "Teleports you back to Position 1 if you fall far below it."},

                
                new ButtonInfo { buttonText = "Long Arms", method =() => Advantage.LongArms(), enableMethod =() => Advantage.SetArmReach(0.3f), disableMethod =() => Advantage.ResetArmReach(), toolTip = "Pushes both hands 0.3m forward for extra reach without changing your size."},
                new ButtonInfo { buttonText = "Longer Arms", method =() => Advantage.LongerArms(), enableMethod =() => Advantage.SetArmReach(0.6f), disableMethod =() => Advantage.ResetArmReach(), toolTip = "Pushes both hands 0.6m forward for extra reach without changing your size."},
                new ButtonInfo { buttonText = "Crazy Arms", method =() => Advantage.CrazyArms(), enableMethod =() => Advantage.SetArmReach(1.2f), disableMethod =() => Advantage.ResetArmReach(), toolTip = "Pushes both hands 1.2m forward for extreme reach without changing your size."},
            },

            new ButtonInfo[] { 
                new ButtonInfo { buttonText = "Return to Settings", method =() => currentCategory = 1, isTogglable = false, toolTip = "Returns to the main settings page for the menu."},

                new ButtonInfo { buttonText = "Solar Eclipse", method =() => SetTheme(0), isTogglable = false, toolTip = "Changes the menu theme to Solar Eclipse."},
                new ButtonInfo { buttonText = "Midnight", method =() => SetTheme(1), isTogglable = false, toolTip = "Changes the menu theme to Midnight."},
                new ButtonInfo { buttonText = "Neon Grape", method =() => SetTheme(2), isTogglable = false, toolTip = "Changes the menu theme to Neon Grape."},
                new ButtonInfo { buttonText = "Cyber Lime", method =() => SetTheme(3), isTogglable = false, toolTip = "Changes the menu theme to Cyber Lime."},
                new ButtonInfo { buttonText = "Crimson", method =() => SetTheme(4), isTogglable = false, toolTip = "Changes the menu theme to Crimson."},
                new ButtonInfo { buttonText = "Oceanic", method =() => SetTheme(5), isTogglable = false, toolTip = "Changes the menu theme to Oceanic."},
                new ButtonInfo { buttonText = "Sunset", method =() => SetTheme(6), isTogglable = false, toolTip = "Changes the menu theme to Sunset."},
                new ButtonInfo { buttonText = "Glacier", method =() => SetTheme(7), isTogglable = false, toolTip = "Changes the menu theme to Glacier."},
                new ButtonInfo { buttonText = "Royal Gold", method =() => SetTheme(8), isTogglable = false, toolTip = "Changes the menu theme to Royal Gold."},
                new ButtonInfo { buttonText = "Emerald", method =() => SetTheme(9), isTogglable = false, toolTip = "Changes the menu theme to Emerald."},
                new ButtonInfo { buttonText = "Cotton Candy", method =() => SetTheme(10), isTogglable = false, toolTip = "Changes the menu theme to Cotton Candy."},
                new ButtonInfo { buttonText = "Monochrome", method =() => SetTheme(11), isTogglable = false, toolTip = "Changes the menu theme to Monochrome."},
                new ButtonInfo { buttonText = "Vaporwave", method =() => SetTheme(12), isTogglable = false, toolTip = "Changes the menu theme to Vaporwave."},
                new ButtonInfo { buttonText = "Amber", method =() => SetTheme(13), isTogglable = false, toolTip = "Changes the menu theme to Amber."},
                new ButtonInfo { buttonText = "Blood Moon", method =() => SetTheme(14), isTogglable = false, toolTip = "Changes the menu theme to Blood Moon."},
                new ButtonInfo { buttonText = "Arctic", method =() => SetTheme(15), isTogglable = false, toolTip = "Changes the menu theme to Arctic."},
                new ButtonInfo { buttonText = "Paper", method =() => SetTheme(16), isTogglable = false, toolTip = "Changes the menu theme to Paper."},
                new ButtonInfo { buttonText = "Toxic", method =() => SetTheme(17), isTogglable = false, toolTip = "Changes the menu theme to Toxic."},
                new ButtonInfo { buttonText = "Cobalt", method =() => SetTheme(18), isTogglable = false, toolTip = "Changes the menu theme to Cobalt."},
                new ButtonInfo { buttonText = "Aurora", method =() => SetTheme(19), isTogglable = false, toolTip = "Changes the menu theme to Aurora."},
            },
        };
    }
}

