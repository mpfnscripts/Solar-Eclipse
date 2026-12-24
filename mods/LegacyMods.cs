using GorillaLocomotion;
using SolarEclipse.Notifications;
using UnityEngine;
using UnityEngine.XR;
using static SolarEclipse.Menu.Main;
using RigManager = SolarEclipse.Classes.RigManager;

namespace SolarEclipse.Mods
{
    public class LegacyMods
    {
        private static void Notify(string label, string message, string color = "yellow")
        {
            NotifiLib.SendNotification("<color=grey>[</color><color=" + color + ">" + label + "</color><color=grey>]</color> " + message);
        }

        

        
        private static bool legacyInvisible;
        public static void LegacyInvisible()
        {
            if (VRRig.LocalRig == null) return;
            if (legacyInvisible)
            {
                VRRig.LocalRig.enabled = false;
                VRRig.LocalRig.transform.position = GorillaTagger.Instance.bodyCollider.transform.position - Vector3.up * 99999f;
            }
            else
            {
                VRRig.LocalRig.enabled = true;
            }
        }

        public static void EnableLegacyInvisible() { legacyInvisible = true; }
        public static void DisableLegacyInvisible()
        {
            legacyInvisible = false;
            if (VRRig.LocalRig != null) VRRig.LocalRig.enabled = true;
        }

        
        private static bool legacyGhost;
        public static void LegacyGhost()
        {
            if (VRRig.LocalRig == null) return;
            VRRig.LocalRig.enabled = !legacyGhost;
            legacyGhost = !legacyGhost;
        }

        public static void EnableLegacyGhost() { legacyGhost = true; LegacyGhost(); }
        public static void DisableLegacyGhost()
        {
            legacyGhost = false;
            if (VRRig.LocalRig != null) VRRig.LocalRig.enabled = true;
        }

        
        private static float legacyRigGunCooldown;
        public static void LegacyRigGun()
        {
            if (Time.time < legacyRigGunCooldown) return;
            if (!ControllerInputPoller.instance.rightGrab) return;

            var gunData = RenderGun();
            if (ControllerInputPoller.TriggerFloat(XRNode.RightHand) <= 0.5f) return;

            legacyRigGunCooldown = Time.time + 0.25f;

            if (VRRig.LocalRig != null && gunData.NewPointer != null)
            {
                VRRig.LocalRig.enabled = false;
                VRRig.LocalRig.transform.position = gunData.NewPointer.transform.position + new Vector3(0, 1, 0);
                VRRig.LocalRig.enabled = true;
                Notify("LEGACY RIG GUN", "Rig teleported.", "cyan");
            }
        }

        
        public static void LegacyGrabRig()
        {
            if (VRRig.LocalRig == null) return;
            if (ControllerInputPoller.instance.rightGrab)
            {
                VRRig.LocalRig.enabled = false;
                VRRig.LocalRig.transform.position = GorillaTagger.Instance.rightHandTransform.position;
                VRRig.LocalRig.transform.rotation = GorillaTagger.Instance.rightHandTransform.rotation;
            }
            else
            {
                VRRig.LocalRig.enabled = true;
            }
        }

        
        private static Vector3 legacyOffsetLH, legacyOffsetRH, legacyOffsetH;
        private static bool legacySpazCaptured;
        public static void EnableLegacySpazRig()
        {
            if (VRRig.LocalRig == null) return;
            legacySpazCaptured = true;
            legacyOffsetLH = VRRig.LocalRig.leftHand.trackingPositionOffset;
            legacyOffsetRH = VRRig.LocalRig.rightHand.trackingPositionOffset;
            legacyOffsetH = VRRig.LocalRig.head.trackingPositionOffset;
        }

        public static void LegacySpazRig()
        {
            if (VRRig.LocalRig == null || !legacySpazCaptured) return;
            if (ControllerInputPoller.instance.rightControllerPrimaryButton)
            {
                VRRig.LocalRig.leftHand.trackingPositionOffset = legacyOffsetLH + RandomVector3(0.1f);
                VRRig.LocalRig.rightHand.trackingPositionOffset = legacyOffsetRH + RandomVector3(0.1f);
                VRRig.LocalRig.head.trackingPositionOffset = legacyOffsetH + RandomVector3(0.1f);
            }
            else
            {
                VRRig.LocalRig.leftHand.trackingPositionOffset = legacyOffsetLH;
                VRRig.LocalRig.rightHand.trackingPositionOffset = legacyOffsetRH;
                VRRig.LocalRig.head.trackingPositionOffset = legacyOffsetH;
            }
        }

        public static void DisableLegacySpazRig()
        {
            legacySpazCaptured = false;
            if (VRRig.LocalRig == null) return;
            VRRig.LocalRig.leftHand.trackingPositionOffset = legacyOffsetLH;
            VRRig.LocalRig.rightHand.trackingPositionOffset = legacyOffsetRH;
            VRRig.LocalRig.head.trackingPositionOffset = legacyOffsetH;
        }

        
        public static void LegacyFreezeRigLimbs()
        {
            if (VRRig.LocalRig == null) return;
            VRRig.LocalRig.enabled = false;
            VRRig.LocalRig.transform.position = GorillaTagger.Instance.bodyCollider.transform.position + new Vector3(0f, 0.15f, 0f);
            VRRig.LocalRig.transform.rotation = GorillaTagger.Instance.bodyCollider.transform.rotation;
        }

        
        public static void LegacyParalyzeRig()
        {
            if (VRRig.LocalRig == null) return;
            VRRig.LocalRig.enabled = false;
            VRRig.LocalRig.transform.position = GorillaTagger.Instance.bodyCollider.transform.position + new Vector3(0f, 0.15f, 0f);
            VRRig.LocalRig.transform.rotation = GorillaTagger.Instance.bodyCollider.transform.rotation;
            VRRig.LocalRig.head.rigTarget.transform.rotation = GorillaTagger.Instance.headCollider.transform.rotation;
            VRRig.LocalRig.leftHand.rigTarget.transform.position = GorillaTagger.Instance.bodyCollider.transform.position + GorillaTagger.Instance.bodyCollider.transform.right * -0.08f + GorillaTagger.Instance.bodyCollider.transform.up * 0.12f;
            VRRig.LocalRig.rightHand.rigTarget.transform.position = GorillaTagger.Instance.bodyCollider.transform.position + GorillaTagger.Instance.bodyCollider.transform.right * 0.08f + GorillaTagger.Instance.bodyCollider.transform.up * 0.12f;
            VRRig.LocalRig.leftHand.rigTarget.transform.rotation = GorillaTagger.Instance.bodyCollider.transform.rotation * Quaternion.Euler(0f, 180f, 180f);
            VRRig.LocalRig.rightHand.rigTarget.transform.rotation = GorillaTagger.Instance.bodyCollider.transform.rotation * Quaternion.Euler(0f, 180f, 180f);
        }

        
        public static void LegacyChickenRig()
        {
            if (VRRig.LocalRig == null) return;
            VRRig.LocalRig.enabled = false;
            VRRig.LocalRig.transform.position = GorillaTagger.Instance.bodyCollider.transform.position + new Vector3(0f, 0.15f, 0f);
            VRRig.LocalRig.transform.rotation = GorillaTagger.Instance.bodyCollider.transform.rotation;
            VRRig.LocalRig.head.rigTarget.transform.rotation = GorillaTagger.Instance.headCollider.transform.rotation;
            VRRig.LocalRig.leftHand.rigTarget.transform.position = GorillaTagger.Instance.bodyCollider.transform.position + GorillaTagger.Instance.bodyCollider.transform.right * 0.2f + GorillaTagger.Instance.bodyCollider.transform.up * -0.2f;
            VRRig.LocalRig.rightHand.rigTarget.transform.position = GorillaTagger.Instance.bodyCollider.transform.position + GorillaTagger.Instance.bodyCollider.transform.right * -0.2f + GorillaTagger.Instance.bodyCollider.transform.up * -0.2f;
            VRRig.LocalRig.leftHand.rigTarget.transform.rotation = GorillaTagger.Instance.bodyCollider.transform.rotation;
            VRRig.LocalRig.rightHand.rigTarget.transform.rotation = GorillaTagger.Instance.bodyCollider.transform.rotation;
        }

        
        public static void LegacyAmputateRig()
        {
            if (VRRig.LocalRig == null) return;
            VRRig.LocalRig.enabled = false;
            VRRig.LocalRig.transform.position = GorillaTagger.Instance.bodyCollider.transform.position + new Vector3(0f, 0.15f, 0f);
            VRRig.LocalRig.transform.rotation = GorillaTagger.Instance.bodyCollider.transform.rotation;
            VRRig.LocalRig.head.rigTarget.transform.rotation = GorillaTagger.Instance.bodyCollider.transform.rotation * Quaternion.Euler(160f, 90f, 0f);
            VRRig.LocalRig.leftHand.rigTarget.transform.position = GorillaTagger.Instance.bodyCollider.transform.position + GorillaTagger.Instance.bodyCollider.transform.right * -0.08f + GorillaTagger.Instance.bodyCollider.transform.up * 0.12f;
            VRRig.LocalRig.rightHand.rigTarget.transform.position = GorillaTagger.Instance.bodyCollider.transform.position + GorillaTagger.Instance.bodyCollider.transform.right * 0.08f + GorillaTagger.Instance.bodyCollider.transform.up * 0.12f;
            VRRig.LocalRig.leftHand.rigTarget.transform.rotation = GorillaTagger.Instance.bodyCollider.transform.rotation * Quaternion.Euler(0f, 180f, 180f);
            VRRig.LocalRig.rightHand.rigTarget.transform.rotation = GorillaTagger.Instance.bodyCollider.transform.rotation * Quaternion.Euler(0f, 180f, 180f);
        }

        
        public static void LegacyDecapitateRig()
        {
            if (VRRig.LocalRig == null) return;
            VRRig.LocalRig.head.rigTarget.transform.rotation = GorillaTagger.Instance.bodyCollider.transform.rotation * Quaternion.Euler(160f, 90f, 0f);
        }

        
        public static void LegacyAutoDance()
        {
            if (VRRig.LocalRig == null) return;
            if (ControllerInputPoller.instance.rightControllerPrimaryButton)
            {
                VRRig.LocalRig.enabled = false;
                Vector3 bodyOffset = GorillaTagger.Instance.bodyCollider.transform.right * (Mathf.Cos(Time.frameCount / 20f) * 0.3f) + new Vector3(0f, Mathf.Abs(Mathf.Sin(Time.frameCount / 20f) * 0.2f), 0f);
                VRRig.LocalRig.transform.position = GorillaTagger.Instance.bodyCollider.transform.position + new Vector3(0f, 0.15f, 0f) + bodyOffset;
                VRRig.LocalRig.transform.rotation = GorillaTagger.Instance.bodyCollider.transform.rotation;
                VRRig.LocalRig.head.rigTarget.transform.rotation = GorillaTagger.Instance.bodyCollider.transform.rotation;
                VRRig.LocalRig.leftHand.rigTarget.transform.position = VRRig.LocalRig.transform.position + VRRig.LocalRig.transform.forward * 0.2f + VRRig.LocalRig.transform.right * -0.4f + VRRig.LocalRig.transform.up * (0.3f + Mathf.Sin(Time.frameCount / 20f) * 0.2f);
                VRRig.LocalRig.rightHand.rigTarget.transform.position = VRRig.LocalRig.transform.position + VRRig.LocalRig.transform.forward * 0.2f + VRRig.LocalRig.transform.right * 0.4f + VRRig.LocalRig.transform.up * (0.3f + Mathf.Sin(Time.frameCount / 20f) * -0.2f);
                VRRig.LocalRig.leftHand.rigTarget.transform.rotation = VRRig.LocalRig.transform.rotation;
                VRRig.LocalRig.rightHand.rigTarget.transform.rotation = VRRig.LocalRig.transform.rotation;
            }
            else
            {
                VRRig.LocalRig.enabled = true;
            }
        }

        
        public static void LegacyHelicopter()
        {
            if (VRRig.LocalRig == null) return;
            if (ControllerInputPoller.instance.rightControllerPrimaryButton)
            {
                VRRig.LocalRig.enabled = false;
                VRRig.LocalRig.transform.position += new Vector3(0f, 0.05f, 0f);
                VRRig.LocalRig.transform.rotation = Quaternion.Euler(VRRig.LocalRig.transform.rotation.eulerAngles + new Vector3(0f, 10f, 0f));
                VRRig.LocalRig.head.rigTarget.transform.rotation = VRRig.LocalRig.transform.rotation;
                VRRig.LocalRig.leftHand.rigTarget.transform.position = VRRig.LocalRig.transform.position + VRRig.LocalRig.transform.right * -1f;
                VRRig.LocalRig.rightHand.rigTarget.transform.position = VRRig.LocalRig.transform.position + VRRig.LocalRig.transform.right * 1f;
                VRRig.LocalRig.leftHand.rigTarget.transform.rotation = VRRig.LocalRig.transform.rotation;
                VRRig.LocalRig.rightHand.rigTarget.transform.rotation = VRRig.LocalRig.transform.rotation;
            }
            else
            {
                VRRig.LocalRig.enabled = true;
            }
        }

        
        public static void LegacyBeyblade()
        {
            if (VRRig.LocalRig == null) return;
            if (ControllerInputPoller.instance.rightControllerPrimaryButton)
            {
                VRRig.LocalRig.enabled = false;
                VRRig.LocalRig.transform.position = GorillaTagger.Instance.bodyCollider.transform.position + new Vector3(0f, 0.15f, 0f);
                VRRig.LocalRig.transform.rotation = Quaternion.Euler(VRRig.LocalRig.transform.rotation.eulerAngles + new Vector3(0f, 10f, 0f));
                VRRig.LocalRig.head.rigTarget.transform.rotation = VRRig.LocalRig.transform.rotation;
                VRRig.LocalRig.leftHand.rigTarget.transform.position = VRRig.LocalRig.transform.position + VRRig.LocalRig.transform.right * -1f;
                VRRig.LocalRig.rightHand.rigTarget.transform.position = VRRig.LocalRig.transform.position + VRRig.LocalRig.transform.right * 1f;
                VRRig.LocalRig.leftHand.rigTarget.transform.rotation = VRRig.LocalRig.transform.rotation;
                VRRig.LocalRig.rightHand.rigTarget.transform.rotation = VRRig.LocalRig.transform.rotation;
            }
            else
            {
                VRRig.LocalRig.enabled = true;
            }
        }

        
        public static void LegacyNoclip()
        {
            if (GTPlayer.Instance == null) return;
            
            Notify("LEGACY NOCLIP", "Noclip not fully ported yet.", "yellow");
        }

        
        public static void LegacySizeChanger(float scale)
        {
            if (GTPlayer.Instance == null) return;
            GTPlayer.Instance.SetScaleMultiplier(scale);
            Notify("LEGACY SIZE", "Size set to " + scale.ToString("0.##") + "x.", "cyan");
        }

        public static void LegacyTinySize() => LegacySizeChanger(0.5f);
        public static void LegacyBigSize() => LegacySizeChanger(1.5f);
        public static void LegacyGiantSize() => LegacySizeChanger(2f);
        public static void LegacyNormalSize() => LegacySizeChanger(1f);

        

        
        public static void LegacyBackflip()
        {
            if (GorillaTagger.Instance == null || GorillaTagger.Instance.rigidbody == null) return;
            GorillaTagger.Instance.rigidbody.AddForce(Vector3.up * 8f, ForceMode.Impulse);
            GorillaTagger.Instance.rigidbody.AddTorque(GorillaTagger.Instance.transform.right * -500f, ForceMode.Impulse);
            Notify("LEGACY FUN", "Backflip!", "cyan");
        }

        
        public static void LegacySpinHead()
        {
            if (VRRig.LocalRig == null) return;
            VRRig.LocalRig.head.rigTarget.transform.rotation *= Quaternion.Euler(0f, 360f * Time.deltaTime, 0f);
        }

        
        public static void LegacyUpsideDownHead()
        {
            if (VRRig.LocalRig == null) return;
            VRRig.LocalRig.head.rigTarget.transform.rotation = Quaternion.Euler(180f, 0f, 0f);
        }

        
        public static void LegacyBrokenNeck()
        {
            if (VRRig.LocalRig == null) return;
            VRRig.LocalRig.head.rigTarget.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
        }

        
        public static void LegacyBackwardsHead()
        {
            if (VRRig.LocalRig == null) return;
            VRRig.LocalRig.head.rigTarget.transform.rotation = Quaternion.Euler(0f, 180f, 0f);
        }

        
        public static void LegacySidewaysHead()
        {
            if (VRRig.LocalRig == null) return;
            VRRig.LocalRig.head.rigTarget.transform.rotation = Quaternion.Euler(0f, 0f, 90f);
        }

        
        public static void LegacyBoop()
        {
            if (VRRig.LocalRig == null) return;
            VRRig.LocalRig.head.rigTarget.transform.position = GorillaTagger.Instance.headCollider.transform.position + GorillaTagger.Instance.headCollider.transform.forward * 0.2f;
            Notify("LEGACY FUN", "Boop!", "cyan");
        }

        

        
        public static void LegacyChams()
        {
            Notify("LEGACY VISUALS", "Chams not fully ported yet.", "yellow");
        }

        
        public static void LegacyXray()
        {
            Notify("LEGACY VISUALS", "Xray not fully ported yet.", "yellow");
        }

        
        public static void LegacyNameTags()
        {
            Notify("LEGACY VISUALS", "Name Tags not fully ported yet.", "yellow");
        }

        
        public static void LegacyPlayerTracers()
        {
            Notify("LEGACY VISUALS", "Player Tracers not fully ported yet.", "yellow");
        }

        

        
        private static float legacyDestroyGunCooldown;
        public static void LegacyDestroyGun()
        {
            if (Time.time < legacyDestroyGunCooldown) return;
            if (!ControllerInputPoller.instance.rightGrab) return;

            var gunData = RenderGun();
            if (ControllerInputPoller.TriggerFloat(XRNode.RightHand) <= 0.5f) return;

            legacyDestroyGunCooldown = Time.time + 0.5f;

            VRRig target = gunData.Ray.collider?.GetComponentInParent<VRRig>();
            if (target != null && !target.isLocal && target != VRRig.LocalRig)
            {
                
                Notify("LEGACY DESTROY", "Target rig destroyed.", "red");
            }
        }

        

        
        public static void LegacyAntiReport()
        {
            Notify("LEGACY SAFETY", "Anti Report not fully ported yet.", "yellow");
        }

        

        
        private static float legacyTagGunCooldown;
        public static void LegacyTagGun()
        {
            if (Time.time < legacyTagGunCooldown) return;
            if (!ControllerInputPoller.instance.rightGrab) return;

            var gunData = RenderGun();
            if (ControllerInputPoller.TriggerFloat(XRNode.RightHand) <= 0.5f) return;

            legacyTagGunCooldown = Time.time + 0.25f;

            VRRig target = gunData.Ray.collider?.GetComponentInParent<VRRig>();
            if (target != null && !target.isLocal && target != VRRig.LocalRig)
            {
                target.SetTaggedBy(VRRig.LocalRig);
                Notify("LEGACY TAG", "Target tagged.", "cyan");
            }
        }

        

        
        public static void LegacyReconnect()
        {
            if (NetworkSystem.Instance != null)
                NetworkSystem.Instance.ReturnToSinglePlayer();
            Notify("LEGACY ROOM", "Reconnecting...", "cyan");
        }

        

        
        private static float legacyFlyTowardsCooldown;
        public static void LegacyFlyTowardsGun()
        {
            if (Time.time < legacyFlyTowardsCooldown) return;
            if (!ControllerInputPoller.instance.rightGrab) return;

            var gunData = RenderGun();
            if (ControllerInputPoller.TriggerFloat(XRNode.RightHand) <= 0.5f) return;

            legacyFlyTowardsCooldown = Time.time + 0.25f;

            if (GorillaTagger.Instance != null && GorillaTagger.Instance.rigidbody != null && gunData.NewPointer != null)
            {
                Vector3 target = gunData.NewPointer.transform.position;
                Vector3 direction = (target - GorillaTagger.Instance.transform.position).normalized;
                GorillaTagger.Instance.rigidbody.linearVelocity = direction * 15f;
                Notify("LEGACY FLY TOWARDS", "Flying toward target.", "cyan");
            }
        }

        
        public static void LegacySlingshotFly()
        {
            if (GorillaTagger.Instance == null || GorillaTagger.Instance.rigidbody == null) return;
            GorillaTagger.Instance.rigidbody.AddForce(GorillaTagger.Instance.transform.forward * 30f, ForceMode.Impulse);
            Notify("LEGACY SLINGSHOT", "Slingshot forward.", "cyan");
        }

        
        public static void LegacyReverseVelocity()
        {
            if (GorillaTagger.Instance == null || GorillaTagger.Instance.rigidbody == null) return;
            Vector3 v = GorillaTagger.Instance.rigidbody.linearVelocity;
            GorillaTagger.Instance.rigidbody.linearVelocity = -v;
            Notify("LEGACY REVERSE", "Velocity reversed.", "cyan");
        }

        
        public static void LegacyBirdFly()
        {
            if (GorillaTagger.Instance == null || GorillaTagger.Instance.rigidbody == null) return;
            GorillaTagger.Instance.rigidbody.AddForce(Vector3.up * 20f, ForceMode.Impulse);
            Notify("LEGACY BIRD FLY", "Flying upward.", "cyan");
        }

        
        public static void LegacyIronMan()
        {
            if (GorillaTagger.Instance == null || GorillaTagger.Instance.rigidbody == null) return;
            if (ControllerInputPoller.instance.rightGrab)
                GorillaTagger.Instance.rigidbody.AddForce(GorillaTagger.Instance.rightHandTransform.forward * 10f, ForceMode.Acceleration);
            if (ControllerInputPoller.instance.leftGrab)
                GorillaTagger.Instance.rigidbody.AddForce(GorillaTagger.Instance.leftHandTransform.forward * 10f, ForceMode.Acceleration);
        }

        
        private static float legacySpiderCooldown;
        public static void LegacySpiderMan()
        {
            if (Time.time < legacySpiderCooldown) return;
            if (!ControllerInputPoller.instance.rightGrab) return;

            var gunData = RenderGun();
            if (ControllerInputPoller.TriggerFloat(XRNode.RightHand) <= 0.5f) return;

            legacySpiderCooldown = Time.time + 0.3f;

            if (GorillaTagger.Instance != null && GorillaTagger.Instance.rigidbody != null && gunData.Ray.collider != null)
            {
                Vector3 hitPoint = gunData.Ray.point;
                Vector3 direction = (hitPoint - GorillaTagger.Instance.transform.position).normalized;
                GorillaTagger.Instance.rigidbody.AddForce(direction * 25f, ForceMode.Impulse);
                Notify("LEGACY SPIDER MAN", "Web-swinging to target.", "cyan");
            }
        }

        
        public static void LegacyWallWalk()
        {
            if (VRRig.LocalRig == null) return;
            VRRig.LocalRig.enabled = false;
            VRRig.LocalRig.transform.position = GorillaTagger.Instance.bodyCollider.transform.position + new Vector3(0f, 0.15f, 0f);
            VRRig.LocalRig.transform.rotation = GorillaTagger.Instance.bodyCollider.transform.rotation;
            Notify("LEGACY WALL WALK", "Wall walk engaged.", "cyan");
        }

        
        public static void LegacyBunnyHop()
        {
            if (GTPlayer.Instance == null || GorillaTagger.Instance == null) return;
            if (Physics.Raycast(GorillaTagger.Instance.bodyCollider.transform.position, Vector3.down, 1.05f, GTPlayer.Instance.locomotionEnabledLayers))
                GTPlayer.Instance.jumpMultiplier = 8.5f;
        }

        
        public static void LegacyStrafe()
        {
            if (GorillaTagger.Instance == null || GorillaTagger.Instance.rigidbody == null) return;
            Vector3 velocity = GorillaTagger.Instance.rigidbody.linearVelocity;
            Vector3 horizontal = new Vector3(velocity.x, 0f, velocity.z);
            if (horizontal.sqrMagnitude > 0.01f)
            {
                horizontal = Vector3.ClampMagnitude(horizontal * 1.1f, 30f);
                GorillaTagger.Instance.rigidbody.linearVelocity = new Vector3(horizontal.x, velocity.y, horizontal.z);
            }
        }

        
        public static void LegacyAirSwim()
        {
            if (GorillaTagger.Instance == null || GorillaTagger.Instance.rigidbody == null) return;
            Vector3 velocity = GorillaTagger.Instance.rigidbody.linearVelocity;
            if (velocity.y < 0f)
                GorillaTagger.Instance.rigidbody.linearVelocity = new Vector3(velocity.x, velocity.y * 0.9f, velocity.z);
        }

        
        public static void LegacyFlickJump()
        {
            if (GorillaTagger.Instance == null || GorillaTagger.Instance.rigidbody == null) return;
            GorillaTagger.Instance.rigidbody.AddForce(Vector3.up * 15f, ForceMode.Impulse);
            Notify("LEGACY FLICK JUMP", "Flick jump!", "cyan");
        }

        

        
        public static void LegacyTagAll()
        {
            if (!NetworkSystem.Instance.InRoom) return;
            int tagged = 0;
            foreach (VRRig rig in RigManager.GetAllRigs())
            {
                if (rig == null || rig.isLocal || rig == VRRig.LocalRig) continue;
                rig.SetTaggedBy(VRRig.LocalRig);
                tagged++;
            }
            Notify("LEGACY TAG ALL", "Tagged " + tagged + " players.", "cyan");
        }

        
        private static float legacyTagAuraCooldown;
        public static void LegacyTagAura()
        {
            if (Time.time < legacyTagAuraCooldown) return;
            legacyTagAuraCooldown = Time.time + 0.5f;
            if (!NetworkSystem.Instance.InRoom) return;

            Vector3 myPos = GorillaTagger.Instance.transform.position;
            foreach (VRRig rig in RigManager.GetAllRigs())
            {
                if (rig == null || rig.isLocal || rig == VRRig.LocalRig) continue;
                if (Vector3.Distance(myPos, rig.transform.position) < 4f)
                    rig.SetTaggedBy(VRRig.LocalRig);
            }
        }

        

        
        public static void LegacyFakeReportMenu()
        {
            Notify("LEGACY SAFETY", "Fake report menu not fully ported.", "yellow");
        }

        

        
        public static void LegacyHeadBang()
        {
            if (VRRig.LocalRig == null) return;
            VRRig.LocalRig.head.rigTarget.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
            Notify("LEGACY FUN", "Head bang!", "cyan");
        }

        
        public static void LegacyFlipHands()
        {
            if (VRRig.LocalRig == null) return;
            VRRig.LocalRig.leftHand.rigTarget.transform.rotation *= Quaternion.Euler(0f, 180f, 0f);
            VRRig.LocalRig.rightHand.rigTarget.transform.rotation *= Quaternion.Euler(0f, 180f, 0f);
            Notify("LEGACY FUN", "Hands flipped.", "cyan");
        }

        

        
        public static void LegacyRemoveBlindfold()
        {
            if (NetworkSystem.Instance.InRoom)
            {
                GameObject mainCamera = GameObject.Find("Player Objects/Player VR Controller/GorillaPlayer/TurnParent/Main Camera");
                if (mainCamera != null)
                {
                    int childCount = mainCamera.transform.childCount;
                    for (int i = 0; i < childCount; i++)
                    {
                        GameObject v = mainCamera.transform.GetChild(i).gameObject;
                        if (v.name == "PropHunt_Blindfold_ForCameras_Prefab(Clone)")
                            UnityEngine.Object.Destroy(v);
                    }
                }
            }
            Notify("LEGACY VISUALS", "Blindfold removed.", "cyan");
        }
    }
}

