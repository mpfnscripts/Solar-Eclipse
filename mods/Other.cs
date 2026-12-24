using System;
using System.Collections;
using System.Linq;
using SolarEclipse.Classes;
using SolarEclipse.Notifications;
using UnityEngine;

namespace SolarEclipse.Mods
{
    public class Other
    {
        
        public static void ResetAllMods()
        {
            foreach (ButtonInfo button in SolarEclipse.Menu.Buttons.buttons.SelectMany(list => list))
            {
                if (!button.isTogglable || !button.enabled)
                    continue;
                if (button.buttonText == "Gunlib Fix")
                    continue;

                button.enabled = false;
                try
                {
                    button.disableMethod?.Invoke();
                }
                catch (Exception)
                {
                }
            }

            NotifiLib.SendNotification("<color=grey>[</color><color=yellow>RESET</color><color=grey>]</color> All togglable mods disabled.");
        }

        

        private static bool slowMotionActive;
        private static bool fastMotionActive;

        private static void ApplyTimeScale()
        {
            Time.timeScale = fastMotionActive ? 2f : slowMotionActive ? 0.5f : 1f;
        }

        public static void EnableSlowMotion()
        {
            slowMotionActive = true;
            ApplyTimeScale();
        }

        public static void SlowMotion()
        {
            ApplyTimeScale();
        }

        public static void DisableSlowMotion()
        {
            slowMotionActive = false;
            ApplyTimeScale();
        }

        public static void EnableFastMotion()
        {
            fastMotionActive = true;
            ApplyTimeScale();
        }

        public static void FastMotion()
        {
            ApplyTimeScale();
        }

        public static void DisableFastMotion()
        {
            fastMotionActive = false;
            ApplyTimeScale();
        }

        

        
        public static void ShowPosition()
        {
            Vector3 position = GorillaTagger.Instance.transform.position;
            NotifiLib.SendNotification($"<color=grey>[</color><color=cyan>POSITION</color><color=grey>]</color> X: {position.x:F1} Y: {position.y:F1} Z: {position.z:F1}");
        }

        public static void ClearNotifications()
        {
            try
            {
                NotifiLib.ClearAllNotifications();
            }
            catch (Exception)
            {
            }
        }

        #region Gunlib fix
        public static void GunLibfix()
        {
            GunLibfixStarter.EnsureStarted();
        }

        private static class GunLibfixStarter
        {
            private static GameObject _go;
            private const float DefaultPollInterval = 0.05f;

            public static void EnsureStarted()
            {
                if (_go != null)
                    return;

                _go = new GameObject("Gunlibfixver1");
                UnityEngine.Object.DontDestroyOnLoad(_go);
                var comp = _go.AddComponent<GunLibfixBehaviour>();
                comp.PollInterval = DefaultPollInterval;
            }
        }
        private class GunLibfixBehaviour : MonoBehaviour
        {
            public float PollInterval = 0.05f;
            private bool _prevRightGrab = false;
            private bool _initialized = false;

            private void Start()
            {
                StartCoroutine(Polldatshizx());
            }

            private IEnumerator Polldatshizx()
            {

                while (ControllerInputPoller.instance == null)
                {
                    yield return null;
                }

                _prevRightGrab = ControllerInputPoller.instance.rightGrab;
                _initialized = true;

                var wait = new WaitForSecondsRealtime(Mathf.Max(0.001f, PollInterval));
                while (true)
                {
                    bool currRightGrab = ControllerInputPoller.instance.rightGrab;


                    if (currRightGrab && !_prevRightGrab)
                    {
                        try
                        {
                            Yesyesgunfrfrfrfrfrfrfrfrfrfrfrfr();
                        }
                        catch (Exception)
                        {

                        }
                    }
                    else if (!currRightGrab && _prevRightGrab)
                    {
                        try
                        {
                            Nonomoregunfrfrfrfrfrfrfrfrfrfrfr();
                        }
                        catch (Exception)
                        {

                        }
                    }

                    _prevRightGrab = currRightGrab;

                    yield return wait;
                }
            }
            private void OnDestroy()
            {
                StopAllCoroutines();
            }
            #endregion
            #region Voids for gunlib fix
            public static void Nonomoregunfrfrfrfrfrfrfrfrfrfrfr() 
            {
                GameObject.Find("iiMenu_GunLine").SetActive(false);
                GameObject.Find("Gunpointer").SetActive(false);
            }
            public static void Yesyesgunfrfrfrfrfrfrfrfrfrfrfrfr()
            {
                GameObject.Find("iiMenu_GunLine").SetActive(true);
                GameObject.Find("GunPointer").SetActive(true);

            }
            #endregion
        }
    }
}

