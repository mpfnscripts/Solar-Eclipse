using GorillaLocomotion;
using SolarEclipse.Classes;
using SolarEclipse.Notifications;
using System.Linq;
using UnityEngine;
using UnityEngine.XR;
using static SolarEclipse.Classes.RigManager;
using static SolarEclipse.Menu.Main;

namespace SolarEclipse.Mods
{
    public class Safety
    {
        public static VRRig reportRig; 
        public static void AntiReport(System.Action<VRRig, Vector3> onReport)
        {
            if (NetworkSystem.Instance == null || !NetworkSystem.Instance.InRoom) return;

            if (reportRig != null)
            {
                onReport?.Invoke(reportRig, reportRig.transform.position);
                reportRig = null;
                return;
            }

            if (GorillaScoreboardTotalUpdater.allScoreboardLines == null) return;

            foreach (GorillaPlayerScoreboardLine line in GorillaScoreboardTotalUpdater.allScoreboardLines)
            {
                if (line == null || line.linePlayer != NetworkSystem.Instance.LocalPlayer || line.reportButton == null) continue;
                Transform report = line.reportButton.gameObject.transform;

                foreach (var vrrig in from vrrig in GetAllRigs() where !vrrig.isLocal let D1 = Vector3.Distance(vrrig.rightHandTransform.position, report.position) let D2 = Vector3.Distance(vrrig.leftHandTransform.position, report.position) where D1 < 0.35f || D2 < 0.35f select vrrig)
                    onReport?.Invoke(vrrig, report.transform.position);
            }
        }

        public static float antiReportDelay;
        public static void AntiReportDisconnect()
        {
            AntiReport((vrrig, position) =>
            {
                NetworkSystem.Instance.ReturnToSinglePlayer();

                if (!(Time.time > antiReportDelay)) return;
                antiReportDelay = Time.time + 1f;
                NotifiLib.SendNotification("<color=grey>[</color><color=purple>ANTI-REPORT</color><color=grey>]</color> " + GetPlayerName(vrrig) + " attempted to report you, you have been disconnected.");
            });
        }

        private static string GetPlayerName(VRRig vrrig)
        {
            NetPlayer player = GetPlayerFromVRRig(vrrig);
            return player != null && !string.IsNullOrEmpty(player.NickName) ? player.NickName : "Player";
        }

        public static float antiReportNotifyDelay;
        public static void AntiReportNotify()
        {
            AntiReport((vrrig, position) =>
            {
                if (!(Time.time > antiReportNotifyDelay)) return;
                antiReportNotifyDelay = Time.time + 2f;
                NotifiLib.SendNotification("<color=grey>[</color><color=purple>ANTI-REPORT</color><color=grey>]</color> " + GetPlayerName(vrrig) + " is near your report button!");
            });
        }
    }
}

