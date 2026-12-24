using BepInEx;
using GorillaLocomotion;
using SolarEclipse.Classes;
using SolarEclipse.Notifications;
using UnityEngine;
using UnityEngine.InputSystem;

namespace SolarEclipse.Mods
{
    public class Advantage
    {
        private static Vector3 savedPosition;
        private static bool hasSavedPosition;
        private static Vector3 savedPosition2;
        private static bool hasSavedPosition2;
        private static Vector3 savedPosition3;
        private static bool hasSavedPosition3;
        private static Vector3 savedPosition4;
        private static bool hasSavedPosition4;
        private static Vector3 savedPosition5;
        private static bool hasSavedPosition5;

        

        private static void Notify(string label, string message, string color = "yellow")
        {
            NotifiLib.SendNotification("<color=grey>[</color><color=" + color + ">" + label + "</color><color=grey>]</color> " + message);
        }

        private static string GetPlayerName(VRRig rig)
        {
            if (rig == null)
                return "Player";

            NetPlayer player = RigManager.GetPlayerFromVRRig(rig);
            return player != null && !string.IsNullOrEmpty(player.NickName) ? player.NickName : "Player";
        }

        private static Transform GetHead()
        {
            if (GorillaTagger.Instance == null)
                return null;

            return GorillaTagger.Instance.headCollider != null
                ? GorillaTagger.Instance.headCollider.transform
                : GorillaTagger.Instance.transform;
        }

        private static Vector3 GetFlatForward()
        {
            Transform head = GetHead();
            if (head == null)
                return Vector3.forward;

            Vector3 forward = head.forward;
            forward.y = 0f;
            if (forward.sqrMagnitude < 0.0001f)
            {
                forward = GorillaTagger.Instance.transform.forward;
                forward.y = 0f;
            }

            return forward.sqrMagnitude < 0.0001f ? Vector3.forward : forward.normalized;
        }

        private static Vector3 GetFlatRight()
        {
            Vector3 forward = GetFlatForward();
            return new Vector3(forward.z, 0f, -forward.x);
        }

        private static bool IsGrounded()
        {
            if (GorillaTagger.Instance == null || GorillaTagger.Instance.bodyCollider == null || GTPlayer.Instance == null)
                return false;

            return Physics.Raycast(
                GorillaTagger.Instance.bodyCollider.transform.position,
                Vector3.down,
                1.05f,
                GTPlayer.Instance.locomotionEnabledLayers);
        }

        private static Vector3 lastTeleportPosition;
        private static bool hasLastTeleportPosition;

        private static void TeleportTo(Vector3 position)
        {
            if (GorillaTagger.Instance == null || GTPlayer.Instance == null)
                return;

            lastTeleportPosition = GorillaTagger.Instance.transform.position;
            hasLastTeleportPosition = true;

            GTPlayer.Instance.TeleportTo(position, GorillaTagger.Instance.transform.rotation);
            Rigidbody rb = GorillaTagger.Instance.rigidbody;
            if (rb != null)
                rb.linearVelocity = Vector3.zero;
        }

        private static VRRig GetNearestPlayerRig()
        {
            VRRig nearest = null;
            float best = float.MaxValue;
            Vector3 localPosition = GorillaTagger.Instance.transform.position;

            foreach (VRRig rig in RigManager.GetAllRigs())
            {
                if (rig == null || rig.isLocal || rig == VRRig.LocalRig)
                    continue;

                float distance = Vector3.Distance(localPosition, rig.transform.position);
                if (distance < best)
                {
                    best = distance;
                    nearest = rig;
                }
            }
            return nearest;
        }

        private static VRRig GetFarthestPlayerRig()
        {
            VRRig farthest = null;
            float best = -1f;
            Vector3 localPosition = GorillaTagger.Instance.transform.position;

            foreach (VRRig rig in RigManager.GetAllRigs())
            {
                if (rig == null || rig.isLocal || rig == VRRig.LocalRig)
                    continue;

                float distance = Vector3.Distance(localPosition, rig.transform.position);
                if (distance > best)
                {
                    best = distance;
                    farthest = rig;
                }
            }
            return farthest;
        }

        private static void TeleportToRig(VRRig rig)
        {
            if (rig == null)
            {
                Notify("TELEPORT", "No other players in the room.");
                return;
            }

            TeleportTo(rig.transform.position);
            Notify("TELEPORT", "Teleported to " + GetPlayerName(rig) + ".", "cyan");
        }

        private static void AddImpulse(Vector3 impulse)
        {
            Rigidbody rb = GorillaTagger.Instance != null ? GorillaTagger.Instance.rigidbody : null;
            if (rb == null)
                return;

            Vector3 velocity = rb.linearVelocity;
            rb.linearVelocity = new Vector3(velocity.x + impulse.x, velocity.y + impulse.y, velocity.z + impulse.z);
        }

        

        public static void SavePosition()
        {
            savedPosition = GorillaTagger.Instance.transform.position;
            hasSavedPosition = true;
            Notify("SAVED", "Position 1 saved.", "green");
        }

        public static void TeleportToSavedPosition()
        {
            if (!hasSavedPosition)
            {
                Notify("SAVED", "No saved position yet.");
                return;
            }

            TeleportTo(savedPosition);
        }

        public static void SavePosition2()
        {
            savedPosition2 = GorillaTagger.Instance.transform.position;
            hasSavedPosition2 = true;
            Notify("SAVED", "Position 2 saved.", "green");
        }

        public static void TeleportToSavedPosition2()
        {
            if (!hasSavedPosition2)
            {
                Notify("SAVED", "No second saved position yet.");
                return;
            }

            TeleportTo(savedPosition2);
        }

        public static void Dash()
        {
            AddImpulse(GetFlatForward() * 12f);
        }

        
        public static void InstantStop()
        {
            Rigidbody rb = GorillaTagger.Instance.rigidbody;
            if (rb != null)
                rb.linearVelocity = Vector3.zero;
        }

        
        public static void StepForward()
        {
            TeleportTo(GorillaTagger.Instance.transform.position + GetFlatForward() * 2.5f);
        }

        

        

        public static void DashBack()
        {
            AddImpulse(-GetFlatForward() * 12f);
        }

        public static void DashLeft()
        {
            AddImpulse(-GetFlatRight() * 12f);
        }

        public static void DashRight()
        {
            AddImpulse(GetFlatRight() * 12f);
        }

        public static void LongJump()
        {
            AddImpulse(GetFlatForward() * 11f + Vector3.up * 9f);
        }

        public static void HighLeap()
        {
            AddImpulse(GetFlatForward() * 3f + Vector3.up * 22f);
        }

        
        public static void SprintKey()
        {
            if (!UnityInput.Current.GetKey(KeyCode.LeftShift))
                return;

            Rigidbody rb = GorillaTagger.Instance != null ? GorillaTagger.Instance.rigidbody : null;
            if (rb == null)
                return;

            Vector3 velocity = rb.linearVelocity;
            Vector3 horizontal = new Vector3(velocity.x, 0f, velocity.z);
            const float maxSpeed = 26f;

            if (horizontal.sqrMagnitude > 0.01f && horizontal.magnitude < maxSpeed)
            {
                horizontal = Vector3.ClampMagnitude(horizontal * 1.08f, maxSpeed);
                rb.linearVelocity = new Vector3(horizontal.x, velocity.y, horizontal.z);
            }
        }

        
        public static void AutoRun()
        {
            Rigidbody rb = GorillaTagger.Instance != null ? GorillaTagger.Instance.rigidbody : null;
            if (rb == null)
                return;

            rb.linearVelocity = Vector3.zero;
            rb.transform.position += GetFlatForward() * (7f * Time.deltaTime);
        }

        private static float nextAutoJumpTime;

        public static void AutoJump()
        {
            if (Time.time < nextAutoJumpTime || !IsGrounded())
                return;

            Rigidbody rb = GorillaTagger.Instance.rigidbody;
            if (rb == null)
                return;

            Vector3 velocity = rb.linearVelocity;
            rb.linearVelocity = new Vector3(velocity.x, 8.5f, velocity.z);
            nextAutoJumpTime = Time.time + 0.3f;
        }

        public static void ResetAutoJump()
        {
            nextAutoJumpTime = 0f;
        }

        
        public static void StrafeBoost()
        {
            Rigidbody rb = GorillaTagger.Instance != null ? GorillaTagger.Instance.rigidbody : null;
            if (rb == null)
                return;

            Vector3 right = GetFlatRight();
            Vector3 velocity = rb.linearVelocity;
            float lateral = Vector3.Dot(velocity, right);
            if (Mathf.Abs(lateral) < 0.5f)
                return;

            Vector3 sideways = right * lateral;
            Vector3 rest = velocity - sideways;
            sideways = Vector3.ClampMagnitude(sideways * 1.08f, 26f);
            rb.linearVelocity = rest + sideways;
        }

        
        public static void AirControl()
        {
            if (IsGrounded())
                return;

            Rigidbody rb = GorillaTagger.Instance != null ? GorillaTagger.Instance.rigidbody : null;
            if (rb == null)
                return;

            float x = (UnityInput.Current.GetKey(KeyCode.D) ? 1f : 0f) - (UnityInput.Current.GetKey(KeyCode.A) ? 1f : 0f);
            float z = (UnityInput.Current.GetKey(KeyCode.W) ? 1f : 0f) - (UnityInput.Current.GetKey(KeyCode.S) ? 1f : 0f);
            Vector3 direction = GetFlatForward() * z + GetFlatRight() * x;
            if (direction.sqrMagnitude < 0.0001f)
                return;

            if (direction.sqrMagnitude > 1f)
                direction.Normalize();

            Vector3 velocity = rb.linearVelocity;
            Vector3 horizontal = new Vector3(velocity.x, 0f, velocity.z) + direction * (14f * Time.deltaTime);
            horizontal = Vector3.ClampMagnitude(horizontal, 12f);
            rb.linearVelocity = new Vector3(horizontal.x, velocity.y, horizontal.z);
        }

        

        public static void SavePosition3()
        {
            savedPosition3 = GorillaTagger.Instance.transform.position;
            hasSavedPosition3 = true;
            Notify("SAVED", "Position 3 saved.", "green");
        }

        public static void TeleportToSavedPosition3()
        {
            if (!hasSavedPosition3)
            {
                Notify("SAVED", "No third saved position yet.");
                return;
            }

            TeleportTo(savedPosition3);
        }

        public static void SavePosition4()
        {
            savedPosition4 = GorillaTagger.Instance.transform.position;
            hasSavedPosition4 = true;
            Notify("SAVED", "Position 4 saved.", "green");
        }

        public static void TeleportToSavedPosition4()
        {
            if (!hasSavedPosition4)
            {
                Notify("SAVED", "No fourth saved position yet.");
                return;
            }

            TeleportTo(savedPosition4);
        }

        public static void SavePosition5()
        {
            savedPosition5 = GorillaTagger.Instance.transform.position;
            hasSavedPosition5 = true;
            Notify("SAVED", "Position 5 saved.", "green");
        }

        public static void TeleportToSavedPosition5()
        {
            if (!hasSavedPosition5)
            {
                Notify("SAVED", "No fifth saved position yet.");
                return;
            }

            TeleportTo(savedPosition5);
        }

        
        public static void UndoTeleport()
        {
            if (!hasLastTeleportPosition || GorillaTagger.Instance == null || GTPlayer.Instance == null)
            {
                Notify("TELEPORT", "No previous teleport to undo.");
                return;
            }

            Vector3 previous = lastTeleportPosition;
            lastTeleportPosition = GorillaTagger.Instance.transform.position;
            GTPlayer.Instance.TeleportTo(previous, GorillaTagger.Instance.transform.rotation);
            if (GorillaTagger.Instance.rigidbody != null)
                GorillaTagger.Instance.rigidbody.linearVelocity = Vector3.zero;
            Notify("TELEPORT", "Undid last teleport.", "cyan");
        }

        public static void TeleportToNearestPlayer()
        {
            TeleportToRig(GetNearestPlayerRig());
        }

        public static void TeleportToFarthestPlayer()
        {
            TeleportToRig(GetFarthestPlayerRig());
        }

        
        public static void DropToGround()
        {
            if (GorillaTagger.Instance == null || GTPlayer.Instance == null)
                return;

            Vector3 start = GorillaTagger.Instance.transform.position + Vector3.up * 0.5f;
            if (Physics.Raycast(start, Vector3.down, out RaycastHit hit, 500f, GTPlayer.Instance.locomotionEnabledLayers, QueryTriggerInteraction.Ignore))
            {
                TeleportTo(hit.point + Vector3.up * 0.05f);
                Notify("TELEPORT", "Dropped to the ground below.", "cyan");
            }
            else
            {
                Notify("TELEPORT", "No ground found below.");
            }
        }

        public static void LongStep()
        {
            TeleportTo(GorillaTagger.Instance.transform.position + GetFlatForward() * 5f);
        }

        public static void StepBack()
        {
            TeleportTo(GorillaTagger.Instance.transform.position - GetFlatForward() * 2.5f);
        }

        public static void StepLeft()
        {
            TeleportTo(GorillaTagger.Instance.transform.position - GetFlatRight() * 2.5f);
        }

        public static void StepRight()
        {
            TeleportTo(GorillaTagger.Instance.transform.position + GetFlatRight() * 2.5f);
        }

        public static void CopyPosition()
        {
            Vector3 position = GorillaTagger.Instance.transform.position;
            string text = position.x.ToString("F2") + ", " + position.y.ToString("F2") + ", " + position.z.ToString("F2");
            GUIUtility.systemCopyBuffer = text;
            Notify("COPIED", "Position copied to clipboard: " + text, "cyan");
        }

        private static Vector3 groundCheckpoint;
        private static bool hasGroundCheckpoint;

        
        public static void GroundCheckpoint()
        {
            if (!IsGrounded())
                return;

            Rigidbody rb = GorillaTagger.Instance.rigidbody;
            if (rb != null && Mathf.Abs(rb.linearVelocity.y) > 2.5f)
                return;

            groundCheckpoint = GorillaTagger.Instance.transform.position;
            hasGroundCheckpoint = true;
        }

        public static void TeleportToCheckpoint()
        {
            if (!hasGroundCheckpoint)
            {
                Notify("CHECKPOINT", "No ground checkpoint saved yet. Enable Ground Checkpoint first.");
                return;
            }

            TeleportTo(groundCheckpoint);
            Notify("CHECKPOINT", "Teleported to your last ground checkpoint.", "cyan");
        }

        private static Vector3 anchorPosition;
        private static bool hasAnchor;

        public static void EnableAnchor()
        {
            anchorPosition = GorillaTagger.Instance.transform.position;
            hasAnchor = true;
            Notify("ANCHOR", "Anchor set. You'll be pulled back if you go more than 12m away.", "orange");
        }

        public static void Anchor()
        {
            if (!hasAnchor)
                return;

            if (Vector3.Distance(GorillaTagger.Instance.transform.position, anchorPosition) > 12f)
                TeleportTo(anchorPosition);
        }

        public static void DisableAnchor()
        {
            hasAnchor = false;
        }

        

        public static void SetSize(float scale, string label)
        {
            if (GTPlayer.Instance == null)
                return;

            GTPlayer.Instance.SetScaleMultiplier(scale);
            Notify("SIZE", "Size set to " + label + " (" + scale.ToString("0.##") + "x).", "cyan");
        }

        public static void TinySize()
        {
            SetSize(0.5f, "Tiny");
        }

        public static void SmallSize()
        {
            SetSize(0.75f, "Small");
        }

        public static void BigSize()
        {
            SetSize(1.5f, "Big");
        }

        public static void GiantSize()
        {
            SetSize(2f, "Giant");
        }

        public static void NormalSize()
        {
            SetSize(1f, "Normal");
        }

        

        public static void PlayerCount()
        {
            int count = 0;
            foreach (VRRig rig in RigManager.GetAllRigs())
            {
                if (rig != null && !rig.isLocal && rig != VRRig.LocalRig)
                    count++;
            }
            Notify("PLAYERS", "Other players in room: " + count, "cyan");
        }

        public static void NearestPlayerDistance()
        {
            VRRig rig = GetNearestPlayerRig();
            if (rig == null)
            {
                Notify("PLAYERS", "No other players in the room.");
                return;
            }

            float distance = Vector3.Distance(GorillaTagger.Instance.transform.position, rig.transform.position);
            Notify("PLAYERS", GetPlayerName(rig) + " is " + distance.ToString("F1") + "m away.", "cyan");
        }

        public static void ShowSpeed()
        {
            Rigidbody rb = GorillaTagger.Instance != null ? GorillaTagger.Instance.rigidbody : null;
            float speed = rb != null ? rb.linearVelocity.magnitude : 0f;
            Notify("SPEED", "Current speed: " + speed.ToString("F1") + " m/s", "cyan");
        }

        public static void ShowHeading()
        {
            Vector3 forward = GetFlatForward();
            float yaw = Mathf.Atan2(forward.x, forward.z) * Mathf.Rad2Deg;
            if (yaw < 0f)
                yaw += 360f;
            Notify("HEADING", "Facing " + yaw.ToString("F0") + " degrees.", "cyan");
        }

        
        public static void FaceNearestPlayer()
        {
            VRRig rig = GetNearestPlayerRig();
            if (rig == null || GTPlayer.Instance == null)
                return;

            Vector3 to = rig.transform.position - GorillaTagger.Instance.transform.position;
            to.y = 0f;
            if (to.sqrMagnitude < 0.0001f)
                return;

            Vector3 forward = GetFlatForward();
            float currentYaw = Mathf.Atan2(forward.x, forward.z) * Mathf.Rad2Deg;
            float targetYaw = Mathf.Atan2(to.x, to.z) * Mathf.Rad2Deg;
            float delta = Mathf.DeltaAngle(currentYaw, targetYaw);
            if (Mathf.Abs(delta) > 0.5f)
                GTPlayer.Instance.Turn(Mathf.Clamp(delta, -360f * Time.deltaTime, 360f * Time.deltaTime));
        }

        
        public static void FollowNearestPlayer()
        {
            VRRig rig = GetNearestPlayerRig();
            Rigidbody rb = GorillaTagger.Instance != null ? GorillaTagger.Instance.rigidbody : null;
            if (rig == null || rb == null)
                return;

            Vector3 to = rig.transform.position - GorillaTagger.Instance.transform.position;
            float distance = to.magnitude;
            if (distance < 2f || distance < 0.001f)
                return;

            float stepLength = Mathf.Min(7f * Time.deltaTime, distance - 1.5f);
            rb.linearVelocity = Vector3.zero;
            rb.transform.position += to.normalized * stepLength;
        }

        
        public static void FallRescue()
        {
            if (!hasSavedPosition || GorillaTagger.Instance == null)
                return;

            Vector3 position = GorillaTagger.Instance.transform.position;
            if (position.y < savedPosition.y - 15f || position.y < -35f)
            {
                TeleportTo(savedPosition);
                Notify("FALL RESCUE", "You fell too far and were teleported back to Position 1.", "green");
            }
        }

        

        private static bool armBasesCaptured;
        private static Vector3 baseLeftHandOffset;
        private static Vector3 baseRightHandOffset;
        private static Quaternion baseLeftHandRotOffset;
        private static Quaternion baseRightHandRotOffset;
        private static float baseMaxArmLength = 1f;

        private static void EnsureArmBases()
        {
            if (armBasesCaptured || GTPlayer.Instance == null)
                return;

            baseLeftHandOffset = GTPlayer.Instance.GetHandOffset(true);
            baseRightHandOffset = GTPlayer.Instance.GetHandOffset(false);
            baseLeftHandRotOffset = GTPlayer.Instance.GetHandRotOffset(true);
            baseRightHandRotOffset = GTPlayer.Instance.GetHandRotOffset(false);
            baseMaxArmLength = GTPlayer.Instance.MaxArmLengthAllowed;
            armBasesCaptured = true;
        }

        private static void ApplyHandOffset(bool isLeft, Vector3 forward, float extraReach)
        {
            Transform controller = GTPlayer.Instance.GetControllerTransform(isLeft);
            Vector3 baseOffset = isLeft ? baseLeftHandOffset : baseRightHandOffset;
            Quaternion baseRotation = isLeft ? baseLeftHandRotOffset : baseRightHandRotOffset;

            
            
            Vector3 localDelta = controller != null
                ? Quaternion.Inverse(controller.rotation) * (forward * extraReach)
                : Vector3.zero;

            GTPlayer.Instance.SetHandOffsets(isLeft, baseOffset + localDelta, baseRotation);
        }

        
        
        public static void SetArmReach(float extraReach)
        {
            if (GTPlayer.Instance == null)
                return;

            EnsureArmBases();

            Vector3 forward = GetFlatForward();
            GTPlayer.Instance.MaxArmLengthAllowed = baseMaxArmLength + extraReach + 0.25f;
            ApplyHandOffset(true, forward, extraReach);
            ApplyHandOffset(false, forward, extraReach);
        }

        public static void ResetArmReach()
        {
            if (GTPlayer.Instance == null || !armBasesCaptured)
                return;

            GTPlayer.Instance.MaxArmLengthAllowed = baseMaxArmLength;
            GTPlayer.Instance.SetHandOffsets(true, baseLeftHandOffset, baseLeftHandRotOffset);
            GTPlayer.Instance.SetHandOffsets(false, baseRightHandOffset, baseRightHandRotOffset);
        }

        
        public static void LongArms()
        {
            SetArmReach(0.3f);
        }

        public static void LongerArms()
        {
            SetArmReach(0.6f);
        }

        public static void CrazyArms()
        {
            SetArmReach(1.2f);
        }
    }
}

