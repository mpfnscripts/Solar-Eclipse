using GorillaLocomotion;
using GorillaNetworking;
using SolarEclipse.Classes;
using SolarEclipse.Notifications;
using System;
using UnityEngine;
using UnityEngine.XR;
using static SolarEclipse.Menu.Main;

namespace SolarEclipse.Mods
{
    public class EclipseExtra
    {
        

        private static void Notify(string label, string message, string color = "yellow")
        {
            NotifiLib.SendNotification("<color=grey>[</color><color=" + color + ">" + label + "</color><color=grey>]</color> " + message);
        }

        
        
        
        
        private static float tagBlasterCooldown;

        public static void TagBlaster()
        {
            if (Time.time < tagBlasterCooldown) return;
            if (!ControllerInputPoller.instance.rightGrab) return;

            var gunData = RenderGun();
            if (ControllerInputPoller.TriggerFloat(XRNode.RightHand) <= 0.5f) return;

            tagBlasterCooldown = Time.time + 0.25f;

            VRRig target = gunData.Ray.collider?.GetComponentInParent<VRRig>();
            if (target == null || target.isLocal || target == VRRig.LocalRig) return;

            NetPlayer targetPlayer = RigManager.GetPlayerFromVRRig(target);
            if (targetPlayer == null) return;

            GorillaGameManager manager = GorillaGameManager.instance;
            if (manager != null && NetworkSystem.Instance.IsMasterClient)
            {
                manager.ReportTag(targetPlayer, NetworkSystem.Instance.LocalPlayer);
                Notify("TAG BLASTER", "Tagged " + targetPlayer.NickName + " (master flow).", "cyan");
            }
            else
            {
                target.SetTaggedBy(VRRig.LocalRig);
                Notify("TAG BLASTER", "Tag state set locally on " + targetPlayer.NickName + ".", "yellow");
            }
        }

        
        
        public static void TagWave()
        {
            if (!NetworkSystem.Instance.InRoom) return;

            GorillaGameManager manager = GorillaGameManager.instance;
            NetPlayer local = NetworkSystem.Instance.LocalPlayer;
            int tagged = 0;

            foreach (VRRig rig in RigManager.GetAllRigs())
            {
                if (rig == null || rig.isLocal || rig == VRRig.LocalRig) continue;
                NetPlayer p = RigManager.GetPlayerFromVRRig(rig);
                if (p == null) continue;

                if (manager != null && NetworkSystem.Instance.IsMasterClient)
                    manager.ReportTag(p, local);
                else
                    rig.SetTaggedBy(VRRig.LocalRig);

                tagged++;
            }

            Notify("TAG WAVE", "Attempted to tag " + tagged + " players.", "cyan");
        }

        
        
        private static float tagAuraCooldown;

        public static void TagAura()
        {
            if (Time.time < tagAuraCooldown) return;
            tagAuraCooldown = Time.time + 0.5f;
            if (!NetworkSystem.Instance.InRoom) return;

            GorillaGameManager manager = GorillaGameManager.instance;
            NetPlayer local = NetworkSystem.Instance.LocalPlayer;
            Vector3 myPos = GorillaTagger.Instance.transform.position;

            foreach (VRRig rig in RigManager.GetAllRigs())
            {
                if (rig == null || rig.isLocal || rig == VRRig.LocalRig) continue;
                if (Vector3.Distance(myPos, rig.transform.position) > 4f) continue;

                NetPlayer p = RigManager.GetPlayerFromVRRig(rig);
                if (p == null) continue;

                if (manager != null && NetworkSystem.Instance.IsMasterClient)
                    manager.ReportTag(p, local);
                else
                    rig.SetTaggedBy(VRRig.LocalRig);
            }
        }

        
        
        private static float tapTagCooldown;

        public static void TapTag()
        {
            if (Time.time < tapTagCooldown) return;
            tapTagCooldown = Time.time + 0.3f;
            if (!NetworkSystem.Instance.InRoom) return;

            GorillaGameManager manager = GorillaGameManager.instance;
            NetPlayer local = NetworkSystem.Instance.LocalPlayer;
            Vector3 myPos = GorillaTagger.Instance.transform.position;

            foreach (VRRig rig in RigManager.GetAllRigs())
            {
                if (rig == null || rig.isLocal || rig == VRRig.LocalRig) continue;
                if (Vector3.Distance(myPos, rig.transform.position) > 0.18f) continue;

                NetPlayer p = RigManager.GetPlayerFromVRRig(rig);
                if (p == null) continue;

                if (manager != null && NetworkSystem.Instance.IsMasterClient)
                    manager.ReportTag(p, local);
                else
                    rig.SetTaggedBy(VRRig.LocalRig);

                tapTagCooldown = Time.time + 1f;
                break;
            }
        }

        
        
        private static Vector3 vanishSavedPosition;
        private static bool vanishWasEnabled;

        public static void EnableVanish()
        {
            vanishSavedPosition = GorillaTagger.Instance.transform.position;
            vanishWasEnabled = VRRig.LocalRig != null && VRRig.LocalRig.enabled;
            if (VRRig.LocalRig != null)
                VRRig.LocalRig.enabled = false;
        }

        public static void Vanish()
        {
            if (VRRig.LocalRig == null || VRRig.LocalRig.enabled) return;
            VRRig.LocalRig.transform.position = GorillaTagger.Instance.bodyCollider.transform.position - Vector3.up * 99999f;
        }

        public static void DisableVanish()
        {
            if (VRRig.LocalRig == null) return;
            VRRig.LocalRig.enabled = vanishWasEnabled;
            VRRig.LocalRig.transform.position = vanishSavedPosition;
        }

        
        
        private static Vector3 spectreSavedPosition;
        private static bool spectreWasEnabled;

        public static void EnableSpectre()
        {
            spectreSavedPosition = GorillaTagger.Instance.bodyCollider.transform.position + new Vector3(0f, 0.15f, 0f);
            spectreWasEnabled = VRRig.LocalRig != null && VRRig.LocalRig.enabled;
            if (VRRig.LocalRig != null)
                VRRig.LocalRig.enabled = false;
        }

        public static void Spectre()
        {
            if (VRRig.LocalRig == null || VRRig.LocalRig.enabled) return;
            VRRig.LocalRig.transform.position = spectreSavedPosition;
            VRRig.LocalRig.transform.rotation = GorillaTagger.Instance.bodyCollider.transform.rotation;
        }

        public static void DisableSpectre()
        {
            if (VRRig.LocalRig == null) return;
            VRRig.LocalRig.enabled = spectreWasEnabled;
            VRRig.LocalRig.transform.position = spectreSavedPosition;
        }

        
        
        private static float phaseRayCooldown;

        public static void PhaseRay()
        {
            if (Time.time < phaseRayCooldown) return;
            if (!ControllerInputPoller.instance.rightGrab) return;

            var gunData = RenderGun();
            if (ControllerInputPoller.TriggerFloat(XRNode.RightHand) <= 0.5f) return;

            phaseRayCooldown = Time.time + 0.25f;

            VRRig target = gunData.Ray.collider?.GetComponentInParent<VRRig>();
            if (target == null || target.isLocal || target == VRRig.LocalRig) return;

            target.SetInvisibleToLocalPlayer(true);
            Notify("PHASE RAY", "Target is now invisible to you.", "cyan");
        }

        
        
        private static float restoreRayCooldown;

        public static void RestoreRay()
        {
            if (Time.time < restoreRayCooldown) return;
            if (!ControllerInputPoller.instance.rightGrab) return;

            var gunData = RenderGun();
            if (ControllerInputPoller.TriggerFloat(XRNode.RightHand) <= 0.5f) return;

            restoreRayCooldown = Time.time + 0.25f;

            VRRig target = gunData.Ray.collider?.GetComponentInParent<VRRig>();
            if (target == null || target.isLocal || target == VRRig.LocalRig) return;

            target.SetInvisibleToLocalPlayer(false);
            Notify("RESTORE RAY", "Target visibility restored.", "cyan");
        }

        
        
        private static float rigBreakerCooldown;

        public static void RigBreaker()
        {
            if (Time.time < rigBreakerCooldown) return;
            rigBreakerCooldown = Time.time + 0.5f;

            VRRig localRig = VRRig.LocalRig;
            if (localRig == null) return;

            bool broke = false;
            if (localRig.leftHandLink != null)
            {
                localRig.leftHandLink.BreakLink();
                broke = true;
            }
            if (localRig.rightHandLink != null)
            {
                localRig.rightHandLink.BreakLink();
                broke = true;
            }

            if (broke)
                Notify("RIG BREAKER", "Hand links broken.", "cyan");
        }
    }
}

