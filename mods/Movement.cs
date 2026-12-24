using BepInEx;
using GorillaLocomotion;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR;
using static SolarEclipse.Menu.Main;
using static SolarEclipse.Menu.Buttons;

namespace SolarEclipse.Mods
{
    public class Movement
    {
        public static void Fly()
        {
            if (ControllerInputPoller.instance.rightControllerPrimaryButton)
            {
                GTPlayer.Instance.transform.position += GorillaTagger.Instance.headCollider.transform.forward * Time.deltaTime * Settings.Movement.flySpeed;
                GorillaTagger.Instance.rigidbody.linearVelocity = Vector3.zero;
            }
        }
        
        private static GameObject CreatePlatformOnHand(Transform handTransform)
        {

            GameObject plat = GameObject.CreatePrimitive(PrimitiveType.Cube);
            plat.transform.localScale = new Vector3(0.025f, 0.3f, 0.4f);

            plat.transform.position = handTransform.position;
            plat.transform.rotation = handTransform.rotation;

            float h = (Time.frameCount / 180f) % 1f;
            plat.GetComponent<Renderer>().material.color = UnityEngine.Color.mintCream;
            return plat;
        }


        public static void Platforms()
        {
            if (ControllerInputPoller.instance.leftGrab && leftplat == null)
            {
                leftplat = CreatePlatformOnHand(GorillaTagger.Instance.leftHandTransform);
            }

            if (ControllerInputPoller.instance.rightGrab && rightplat == null)
            {
                rightplat = CreatePlatformOnHand(GorillaTagger.Instance.rightHandTransform);
            }

            if (ControllerInputPoller.instance.rightGrabRelease && rightplat != null)
            {
                rightplat.Disable();
                rightplat = null;
            }

            if (!ControllerInputPoller.instance.leftGrabRelease || leftplat == null)
            {
                return;
            }
            leftplat.Disable();
            ;
            leftplat = null;
        }
        private static GameObject leftplat;
        private static GameObject rightplat;


        public static bool previousTeleportTrigger;
        public static void TeleportGun()
        {
            if (ControllerInputPoller.instance.rightGrab)
            {
                var GunData = RenderGun();
                GameObject NewPointer = GunData.NewPointer;
                NewPointer.name = "GunPointer"; 

                if (ControllerInputPoller.TriggerFloat(XRNode.RightHand) > 0.5f && !previousTeleportTrigger)
                {
                    GTPlayer.Instance.TeleportTo(NewPointer.transform.position + Vector3.up, GTPlayer.Instance.transform.rotation);
                    GorillaTagger.Instance.rigidbody.linearVelocity = Vector3.zero;
                }

                previousTeleportTrigger = ControllerInputPoller.TriggerFloat(XRNode.RightHand) > 0.5f;
            }
        }

        public static float startX = -1f;
        public static float startY = -1f;

        public static float subThingy;
        public static float subThingyZ;

        public static Vector3 lastPosition = Vector3.zero;

        public static void WASDFly()
        {


            bool W = UnityInput.Current.GetKey(KeyCode.W);
            bool A = UnityInput.Current.GetKey(KeyCode.A);
            bool S = UnityInput.Current.GetKey(KeyCode.S);
            bool D = UnityInput.Current.GetKey(KeyCode.D);
            bool Space = UnityInput.Current.GetKey(KeyCode.Space);
            bool Ctrl = UnityInput.Current.GetKey(KeyCode.LeftControl);
            bool Shift = UnityInput.Current.GetKey(KeyCode.LeftShift);
            bool Alt = UnityInput.Current.GetKey(KeyCode.LeftAlt);

            if (true || W || A || S || D || Space || Ctrl)
                GorillaTagger.Instance.rigidbody.linearVelocity = Vector3.zero;

            if (true)
            {
                if (Mouse.current.rightButton.isPressed)
                {
                    Transform parentTransform = GTPlayer.Instance.GetControllerTransform(false).parent;
                    Quaternion currentRotation = parentTransform.rotation;
                    Vector3 euler = currentRotation.eulerAngles;

                    if (startX < 0)
                    {
                        startX = euler.y;
                        subThingy = Mouse.current.position.value.x / Screen.width;
                    }
                    if (startY < 0)
                    {
                        startY = euler.x;
                        subThingyZ = Mouse.current.position.value.y / Screen.height;
                    }

                    float newX = startY - (Mouse.current.position.value.y / Screen.height - subThingyZ) * 360 * 1.33f;
                    float newY = startX + (Mouse.current.position.value.x / Screen.width - subThingy) * 360 * 1.33f;

                    newX = newX > 180f ? newX - 360f : newX;
                    newX = Mathf.Clamp(newX, -90f, 90f);

                    parentTransform.rotation = Quaternion.Euler(newX, newY, euler.z);
                }
                else
                {
                    startX = -1;
                    startY = -1;
                }

                float speed = 6f;
                if (Shift)
                    speed *= 2f;
                else if (Alt)
                    speed /= 2;

                if (W)
                    GorillaTagger.Instance.rigidbody.transform.position += GTPlayer.Instance.GetControllerTransform(false).parent.forward * (Time.deltaTime * speed);

                if (S)
                    GorillaTagger.Instance.rigidbody.transform.position += GTPlayer.Instance.GetControllerTransform(false).parent.forward * (Time.deltaTime * -speed);

                if (A)
                    GorillaTagger.Instance.rigidbody.transform.position += GTPlayer.Instance.GetControllerTransform(false).parent.right * (Time.deltaTime * -speed);

                if (D)
                    GorillaTagger.Instance.rigidbody.transform.position += GTPlayer.Instance.GetControllerTransform(false).parent.right * (Time.deltaTime * speed);

                if (Space)
                    GorillaTagger.Instance.rigidbody.transform.position += new Vector3(0f, Time.deltaTime * speed, 0f);

                if (Ctrl)
                    GorillaTagger.Instance.rigidbody.transform.position += new Vector3(0f, Time.deltaTime * -speed, 0f);

                VRRig.LocalRig.head.rigTarget.transform.rotation = GorillaTagger.Instance.headCollider.transform.rotation;
            }

            if (!W && !A && !S && !D && !Space && !Ctrl && lastPosition != Vector3.zero)
                GorillaTagger.Instance.rigidbody.transform.position = lastPosition;
            else
                lastPosition = GorillaTagger.Instance.rigidbody.transform.position;

        }

        

        private static bool wasdLooking;
        private static float wasdLastMouseX;

        
        
        
        public static void WASDMove()
        {
            Rigidbody rb = GorillaTagger.Instance != null ? GorillaTagger.Instance.rigidbody : null;
            if (rb == null || GTPlayer.Instance == null)
                return;

            
            if (Mouse.current != null)
            {
                if (Mouse.current.rightButton.isPressed)
                {
                    float mouseX = Mouse.current.position.ReadValue().x;
                    if (!wasdLooking)
                    {
                        wasdLooking = true;
                        wasdLastMouseX = mouseX;
                    }

                    float deltaX = mouseX - wasdLastMouseX;
                    wasdLastMouseX = mouseX;
                    if (Mathf.Abs(deltaX) > 0.0001f)
                        GTPlayer.Instance.Turn(deltaX * 0.25f);
                }
                else
                {
                    wasdLooking = false;
                }
            }

            bool W = UnityInput.Current.GetKey(KeyCode.W);
            bool A = UnityInput.Current.GetKey(KeyCode.A);
            bool S = UnityInput.Current.GetKey(KeyCode.S);
            bool D = UnityInput.Current.GetKey(KeyCode.D);
            bool Space = UnityInput.Current.GetKey(KeyCode.Space);
            bool Ctrl = UnityInput.Current.GetKey(KeyCode.LeftControl);
            bool Shift = UnityInput.Current.GetKey(KeyCode.LeftShift);
            bool Alt = UnityInput.Current.GetKey(KeyCode.LeftAlt);

            Transform head = GorillaTagger.Instance.headCollider != null
                ? GorillaTagger.Instance.headCollider.transform
                : GorillaTagger.Instance.transform;

            Vector3 forward = head.forward;
            forward.y = 0f;
            if (forward.sqrMagnitude < 0.0001f)
                forward = GorillaTagger.Instance.transform.forward;
            forward.y = 0f;
            forward.Normalize();

            Vector3 right = new Vector3(forward.z, 0f, -forward.x);

            float x = (D ? 1f : 0f) - (A ? 1f : 0f);
            float z = (W ? 1f : 0f) - (S ? 1f : 0f);
            Vector3 direction = forward * z + right * x;
            if (direction.sqrMagnitude > 1f)
                direction.Normalize();

            float speed = wasdSpeed;
            if (Shift)
                speed *= 2f;
            else if (Alt)
                speed *= 0.5f;

            Vector3 movement = direction * (speed * Time.deltaTime);
            if (Space)
                movement += Vector3.up * (speed * Time.deltaTime);
            if (Ctrl)
                movement += Vector3.down * (speed * Time.deltaTime);

            
            rb.linearVelocity = Vector3.zero;
            rb.transform.position += movement;
        }

        public static void ResetWASDMove()
        {
            wasdLooking = false;
            if (GorillaTagger.Instance != null && GorillaTagger.Instance.rigidbody != null)
                GorillaTagger.Instance.rigidbody.linearVelocity = Vector3.zero;
        }

        
        
        
        public static void SpeedBoost()
        {
            if (GTPlayer.Instance == null)
                return;

            
            var disableBtn = GetIndex("Disable Max Speed Modification");
            if (disableBtn == null || !disableBtn.enabled)
                GTPlayer.Instance.maxJumpSpeed = 9f;

            GTPlayer.Instance.jumpMultiplier = 2f;
        }

        
        public static void LowGravity()
        {
            Rigidbody rb = GorillaTagger.Instance.rigidbody;
            if (rb == null)
                return;

            Vector3 velocity = rb.linearVelocity;
            if (velocity.y < 0f)
                rb.linearVelocity = new Vector3(velocity.x, velocity.y * 0.98f, velocity.z);
        }

        private static bool superJumpTriggerHeld;

        
        public static void SuperJump()
        {
            bool trigger = ControllerInputPoller.TriggerFloat(XRNode.RightHand) > 0.5f;

            if (trigger && !superJumpTriggerHeld)
            {
                Rigidbody rb = GorillaTagger.Instance.rigidbody;
                if (rb != null)
                {
                    Vector3 velocity = rb.linearVelocity;
                    rb.linearVelocity = new Vector3(velocity.x, 9f, velocity.z);
                }
            }

            superJumpTriggerHeld = trigger;
        }

        public static void ResetSuperJump()
        {
            superJumpTriggerHeld = false;
        }

        
        public static void Glide()
        {
            if (!(ControllerInputPoller.TriggerFloat(XRNode.RightHand) > 0.5f))
                return;

            Rigidbody rb = GorillaTagger.Instance.rigidbody;
            if (rb == null)
                return;

            Vector3 velocity = rb.linearVelocity;
            if (velocity.y < -1.2f)
                rb.linearVelocity = new Vector3(velocity.x, -1.2f, velocity.z);
        }

        private static bool airJumpTriggerHeld;

        
        public static void AirJump()
        {
            bool trigger = ControllerInputPoller.TriggerFloat(XRNode.LeftHand) > 0.5f;

            if (trigger && !airJumpTriggerHeld)
            {
                Rigidbody rb = GorillaTagger.Instance.rigidbody;
                if (rb != null)
                {
                    bool grounded = Physics.Raycast(
                        GorillaTagger.Instance.bodyCollider.transform.position,
                        Vector3.down,
                        1.05f,
                        GTPlayer.Instance.locomotionEnabledLayers);

                    if (!grounded)
                    {
                        Vector3 velocity = rb.linearVelocity;
                        rb.linearVelocity = new Vector3(velocity.x, 7f, velocity.z);
                    }
                }
            }

            airJumpTriggerHeld = trigger;
        }

        public static void ResetAirJump()
        {
            airJumpTriggerHeld = false;
        }

        private static Vector3 frozenPosition;
        private static Quaternion frozenRotation;

        public static void EnableFreeze()
        {
            frozenPosition = GorillaTagger.Instance.transform.position;
            frozenRotation = GorillaTagger.Instance.transform.rotation;
        }

        
        public static void Freeze()
        {
            Rigidbody rb = GorillaTagger.Instance.rigidbody;
            if (rb != null)
                rb.linearVelocity = Vector3.zero;

            GorillaTagger.Instance.transform.position = frozenPosition;
            GorillaTagger.Instance.transform.rotation = frozenRotation;
        }

        

        public static float wasdSpeed = 7f;
        public static int wasdSpeedIndex = 1;

        public static void ChangeWASDSpeed()
        {
            string[] speedNames = { "Slow", "Normal", "Fast", "Very Fast", "Extreme" };
            float[] speedValues = { 4f, 7f, 12f, 20f, 35f };

            wasdSpeedIndex++;
            wasdSpeedIndex %= speedValues.Length;
            wasdSpeed = speedValues[wasdSpeedIndex];

            var button = GetIndex("WASD Speed");
            if (button != null)
                button.overlapText = "WASD Speed [" + speedNames[wasdSpeedIndex] + "]";
        }

        

        private static Vector3 GetFlatForward()
        {
            if (GorillaTagger.Instance == null)
                return Vector3.forward;

            Transform head = GorillaTagger.Instance.headCollider != null
                ? GorillaTagger.Instance.headCollider.transform
                : GorillaTagger.Instance.transform;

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

        private static bool IsOnGround()
        {
            if (GorillaTagger.Instance == null || GorillaTagger.Instance.bodyCollider == null || GTPlayer.Instance == null)
                return false;

            return Physics.Raycast(
                GorillaTagger.Instance.bodyCollider.transform.position,
                Vector3.down,
                1.05f,
                GTPlayer.Instance.locomotionEnabledLayers,
                QueryTriggerInteraction.Ignore);
        }

        private static bool FindWall(out Vector3 wallNormal)
        {
            wallNormal = Vector3.zero;
            if (GorillaTagger.Instance == null || GorillaTagger.Instance.bodyCollider == null || GTPlayer.Instance == null)
                return false;

            Vector3 origin = GorillaTagger.Instance.bodyCollider.transform.position + Vector3.up * 0.3f;
            Vector3 forward = GetFlatForward();
            Vector3 right = GetFlatRight();
            Vector3[] directions = { forward, -forward, right, -right };
            int mask = GTPlayer.Instance.locomotionEnabledLayers;

            foreach (Vector3 direction in directions)
            {
                if (!Physics.Raycast(origin, direction, out RaycastHit hit, 0.9f, mask, QueryTriggerInteraction.Ignore))
                    continue;

                Vector3 normal = hit.normal;
                normal.y = 0f;
                if (normal.sqrMagnitude < 0.04f)
                    continue;

                wallNormal = normal.normalized;
                return true;
            }
            return false;
        }

        
        public static void KeyTurn()
        {
            if (GTPlayer.Instance == null)
                return;

            float turn = 0f;
            if (UnityInput.Current.GetKey(KeyCode.LeftArrow)) turn -= 1f;
            if (UnityInput.Current.GetKey(KeyCode.RightArrow)) turn += 1f;

            if (Mathf.Abs(turn) > 0.01f)
                GTPlayer.Instance.Turn(turn * 110f * Time.deltaTime);
        }

        private static bool quickTurnWasDown;

        
        public static void QuickTurn()
        {
            bool pressed = UnityInput.Current.GetKey(KeyCode.R);
            if (pressed && !quickTurnWasDown && GTPlayer.Instance != null)
                GTPlayer.Instance.Turn(180f);
            quickTurnWasDown = pressed;
        }

        public static void ResetQuickTurn()
        {
            quickTurnWasDown = false;
        }

        private static bool burstDashWasDown;
        private static float nextBurstDashTime;

        
        public static void BurstDash()
        {
            bool pressed = UnityInput.Current.GetKey(KeyCode.LeftShift)
                || ControllerInputPoller.TriggerFloat(XRNode.RightHand) > 0.5f;

            if (pressed && !burstDashWasDown && Time.time >= nextBurstDashTime && GorillaTagger.Instance != null)
            {
                Rigidbody rb = GorillaTagger.Instance.rigidbody;
                if (rb != null)
                {
                    Vector3 velocity = rb.linearVelocity;
                    rb.linearVelocity = new Vector3(velocity.x, 0f, velocity.z)
                        + GetFlatForward() * 12f
                        + Vector3.up * 2f;
                    nextBurstDashTime = Time.time + 0.8f;
                }
            }
            burstDashWasDown = pressed;
        }

        public static void ResetBurstDash()
        {
            burstDashWasDown = false;
            nextBurstDashTime = 0f;
        }

        private static bool doubleJumpWasDown;
        private static bool doubleJumpUsed;

        
        public static void DoubleJump()
        {
            bool grounded = IsOnGround();
            if (grounded)
                doubleJumpUsed = false;

            bool pressed = UnityInput.Current.GetKey(KeyCode.Space)
                || ControllerInputPoller.TriggerFloat(XRNode.LeftHand) > 0.5f;

            if (pressed && !doubleJumpWasDown && !grounded && !doubleJumpUsed && GorillaTagger.Instance != null)
            {
                Rigidbody rb = GorillaTagger.Instance.rigidbody;
                if (rb != null)
                {
                    Vector3 velocity = rb.linearVelocity;
                    rb.linearVelocity = new Vector3(velocity.x, 8.5f, velocity.z);
                    doubleJumpUsed = true;
                }
            }
            doubleJumpWasDown = pressed;
        }

        public static void ResetDoubleJump()
        {
            doubleJumpWasDown = false;
            doubleJumpUsed = false;
        }

        private static bool wallJumpWasDown;

        
        public static void WallJump()
        {
            bool pressed = UnityInput.Current.GetKey(KeyCode.Space)
                || ControllerInputPoller.TriggerFloat(XRNode.LeftHand) > 0.5f;

            if (!IsOnGround() && pressed && !wallJumpWasDown && GorillaTagger.Instance != null
                && FindWall(out Vector3 wallNormal))
            {
                Rigidbody rb = GorillaTagger.Instance.rigidbody;
                if (rb != null)
                    rb.linearVelocity = new Vector3(wallNormal.x * 7f, 8f, wallNormal.z * 7f);
            }
            wallJumpWasDown = pressed;
        }

        public static void ResetWallJump()
        {
            wallJumpWasDown = false;
        }

        
        public static void WallSlide()
        {
            if (IsOnGround() || GorillaTagger.Instance == null)
                return;

            Rigidbody rb = GorillaTagger.Instance.rigidbody;
            if (rb == null || !FindWall(out _))
                return;

            Vector3 velocity = rb.linearVelocity;
            if (velocity.y < -2.2f)
                rb.linearVelocity = new Vector3(velocity.x, -2.2f, velocity.z);
        }

        
        public static void Slide()
        {
            if (!IsOnGround() || GorillaTagger.Instance == null)
                return;

            bool active = UnityInput.Current.GetKey(KeyCode.LeftControl)
                || (ControllerInputPoller.instance != null && ControllerInputPoller.instance.leftGrab);
            if (!active)
                return;

            Rigidbody rb = GorillaTagger.Instance.rigidbody;
            if (rb == null)
                return;

            Vector3 velocity = rb.linearVelocity;
            Vector3 horizontal = new Vector3(velocity.x, 0f, velocity.z);
            if (horizontal.sqrMagnitude < 1f)
                return;

            horizontal = Vector3.ClampMagnitude(horizontal * 1.05f, 16f);
            rb.linearVelocity = new Vector3(horizontal.x, velocity.y, horizontal.z);
        }

        private static float nextAutoStepTime;

        
        public static void AutoStep()
        {
            if (Time.time < nextAutoStepTime || !IsOnGround() || GorillaTagger.Instance == null || GTPlayer.Instance == null)
                return;

            Rigidbody rb = GorillaTagger.Instance.rigidbody;
            if (rb == null)
                return;

            Vector3 velocity = rb.linearVelocity;
            Vector3 direction = new Vector3(velocity.x, 0f, velocity.z);
            if (direction.sqrMagnitude < 0.25f)
            {
                float x = (UnityInput.Current.GetKey(KeyCode.D) ? 1f : 0f) - (UnityInput.Current.GetKey(KeyCode.A) ? 1f : 0f);
                float z = (UnityInput.Current.GetKey(KeyCode.W) ? 1f : 0f) - (UnityInput.Current.GetKey(KeyCode.S) ? 1f : 0f);
                direction = GetFlatForward() * z + GetFlatRight() * x;
            }
            if (direction.sqrMagnitude < 0.0001f)
                return;

            direction.Normalize();
            Bounds bounds = GorillaTagger.Instance.bodyCollider.bounds;
            Vector3 feet = new Vector3(bounds.center.x, bounds.min.y, bounds.center.z);
            int mask = GTPlayer.Instance.locomotionEnabledLayers;

            Vector3 wallOrigin = feet + Vector3.up * 0.25f + direction * 0.55f;
            if (!Physics.Raycast(wallOrigin, direction, out RaycastHit wallHit, 0.5f, mask, QueryTriggerInteraction.Ignore))
                return;

            Vector3 wallNormal = wallHit.normal;
            wallNormal.y = 0f;
            if (wallNormal.sqrMagnitude < 0.04f)
                return;

            Vector3 topOrigin = wallHit.point + direction * 0.3f + Vector3.up * 1.35f;
            if (!Physics.Raycast(topOrigin, Vector3.down, out RaycastHit topHit, 1.6f, mask, QueryTriggerInteraction.Ignore))
                return;

            float stepUp = topHit.point.y - feet.y;
            if (stepUp < 0.08f || stepUp > 1.1f)
                return;

            rb.linearVelocity = new Vector3(velocity.x, 0f, velocity.z);
            rb.transform.position += Vector3.up * (stepUp + 0.03f) + direction * 0.12f;
            nextAutoStepTime = Time.time + 0.12f;
        }

        public static void ResetAutoStep()
        {
            nextAutoStepTime = 0f;
        }

        
        public static void GrapplePull()
        {
            if (GTPlayer.Instance == null || GorillaTagger.Instance == null)
                return;

            bool pulling = (ControllerInputPoller.instance != null && ControllerInputPoller.instance.rightGrab)
                || UnityInput.Current.GetKey(KeyCode.G);
            if (!pulling)
                return;

            Rigidbody rb = GorillaTagger.Instance.rigidbody;
            if (rb == null)
                return;

            Transform head = GorillaTagger.Instance.headCollider != null
                ? GorillaTagger.Instance.headCollider.transform
                : GorillaTagger.Instance.transform;

            if (!Physics.Raycast(head.position, head.forward, out RaycastHit hit, 45f,
                GTPlayer.Instance.locomotionEnabledLayers, QueryTriggerInteraction.Ignore))
                return;

            Vector3 to = hit.point - head.position;
            if (to.sqrMagnitude < 2.25f)
                return;

            rb.linearVelocity = to.normalized * 16f;
        }

        
        public static void GlideKey()
        {
            if (IsOnGround() || GorillaTagger.Instance == null)
                return;

            bool holding = UnityInput.Current.GetKey(KeyCode.Space)
                || ControllerInputPoller.TriggerFloat(XRNode.RightHand) > 0.5f;
            if (!holding)
                return;

            Rigidbody rb = GorillaTagger.Instance.rigidbody;
            if (rb == null)
                return;

            Vector3 velocity = rb.linearVelocity;
            if (velocity.y < -1.8f)
                rb.linearVelocity = new Vector3(velocity.x, -1.8f, velocity.z);
        }
    }
}

