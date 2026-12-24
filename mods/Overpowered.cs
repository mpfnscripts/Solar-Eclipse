using GorillaLocomotion;
using UnityEngine;
using UnityEngine.XR;

namespace SolarEclipse.Mods
{
    public class Overpowered
    {
        
        public static void LaunchUp()
        {
            Rigidbody rb = GorillaTagger.Instance.rigidbody;
            if (rb == null)
                return;

            Vector3 velocity = rb.linearVelocity;
            rb.linearVelocity = new Vector3(velocity.x, 18f, velocity.z);
        }

        
        public static void Jetpack()
        {
            if (ControllerInputPoller.instance == null || !ControllerInputPoller.instance.rightGrab)
                return;

            Rigidbody rb = GorillaTagger.Instance.rigidbody;
            if (rb == null)
                return;

            Vector3 velocity = rb.linearVelocity;
            float newY = Mathf.Min(velocity.y + 22f * Time.deltaTime, 7f);
            rb.linearVelocity = new Vector3(velocity.x, newY, velocity.z);
        }

        
        public static void GroundSlam()
        {
            if (ControllerInputPoller.instance == null || ControllerInputPoller.TriggerFloat(XRNode.RightHand) <= 0.5f)
                return;

            Rigidbody rb = GorillaTagger.Instance.rigidbody;
            if (rb == null)
                return;

            Vector3 velocity = rb.linearVelocity;
            if (velocity.y > -18f)
                rb.linearVelocity = new Vector3(velocity.x, -18f, velocity.z);
        }

        
        public static void ZeroGravity()
        {
            Rigidbody rb = GorillaTagger.Instance.rigidbody;
            if (rb == null)
                return;

            Vector3 velocity = rb.linearVelocity;
            if (velocity.y < 0f)
                rb.linearVelocity = new Vector3(velocity.x, 0f, velocity.z);
        }

        
        public static void HyperSpeed()
        {
            Rigidbody rb = GorillaTagger.Instance.rigidbody;
            if (rb == null)
                return;

            Vector3 velocity = rb.linearVelocity;
            Vector3 horizontal = new Vector3(velocity.x, 0f, velocity.z);
            const float maxSpeed = 35f;

            if (horizontal.sqrMagnitude > 0.01f && horizontal.magnitude < maxSpeed)
            {
                horizontal = Vector3.ClampMagnitude(horizontal * 1.05f, maxSpeed);
                rb.linearVelocity = new Vector3(horizontal.x, velocity.y, horizontal.z);
            }
        }

        
        public static void TeleportUp()
        {
            Vector3 position = GorillaTagger.Instance.transform.position + Vector3.up * 4f;
            GTPlayer.Instance.TeleportTo(position, GorillaTagger.Instance.transform.rotation);
            GorillaTagger.Instance.rigidbody.linearVelocity = Vector3.zero;
        }

        
        public static void Spin()
        {
            if (VRRig.LocalRig == null)
                return;

            VRRig.LocalRig.transform.Rotate(0f, 720f * Time.deltaTime, 0f, Space.World);
        }
    }
}

