using HarmonyLib;
using SolarEclipse.Notifications;
using UnityEngine;

namespace SolarEclipse.Patches
{
    [HarmonyPatch(typeof(NetworkSystem), "PlayerLeft")]
    public class LeavePatch : MonoBehaviour
    {
        private static void Prefix(NetPlayer netPlayer)
        {
            if (netPlayer == null || netPlayer.IsLocal)
                return;

            NotifiLib.SendNotification("<color=grey>[</color><color=red>LEAVE</color><color=grey>]</color> <color=white>Name: " + netPlayer.NickName + "</color>");
        }
    }
}

