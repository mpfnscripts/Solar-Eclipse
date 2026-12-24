using System.Collections.Generic;
using UnityEngine;

namespace SolarEclipse.Classes
{
    public class RigManager
    {
        
        
        public static List<VRRig> GetAllRigs()
        {
            List<VRRig> rigs = new List<VRRig>();
            IReadOnlyList<VRRig> activeRigs = VRRigCache.ActiveRigs;
            if (activeRigs != null)
            {
                foreach (VRRig rig in activeRigs)
                {
                    if (rig != null)
                        rigs.Add(rig);
                }
            }
            return rigs;
        }

        public static VRRig GetVRRigFromPlayer(NetPlayer p)
        {
            if (p == null || GorillaGameManager.instance == null)
                return null;

            return GorillaGameManager.instance.FindPlayerVRRig(p);
        }

        public static VRRig GetRandomVRRig(bool includeSelf)
        {
            List<VRRig> rigs = GetAllRigs();
            if (!includeSelf)
                rigs.RemoveAll(rig => rig.isLocal || rig == VRRig.LocalRig);

            if (rigs.Count == 0)
                return null;

            return rigs[Random.Range(0, rigs.Count)];
        }

        public static VRRig GetClosestVRRig()
        {
            float num = float.MaxValue;
            VRRig outRig = null;
            Vector3 localPosition = GorillaTagger.Instance.bodyCollider.transform.position;

            foreach (VRRig vrrig in GetAllRigs())
            {
                if (vrrig == null)
                    continue;

                float distance = Vector3.Distance(localPosition, vrrig.transform.position);
                if (distance < num)
                {
                    num = distance;
                    outRig = vrrig;
                }
            }
            return outRig;
        }

        public static NetPlayer GetRandomPlayer(bool includeSelf)
        {
            if (NetworkSystem.Instance == null)
                return null;

            NetPlayer[] players = includeSelf
                ? NetworkSystem.Instance.AllNetPlayers
                : NetworkSystem.Instance.PlayerListOthers;

            if (players == null || players.Length == 0)
                return null;

            return players[Random.Range(0, players.Length)];
        }

        public static NetPlayer GetPlayerFromVRRig(VRRig p)
        {
            if (p == null)
                return null;

            return p.Creator;
        }

        public static NetPlayer GetPlayerFromID(string id)
        {
            if (NetworkSystem.Instance == null || string.IsNullOrEmpty(id))
                return null;

            NetPlayer[] players = NetworkSystem.Instance.AllNetPlayers;
            if (players == null)
                return null;

            foreach (NetPlayer target in players)
            {
                if (target != null && target.UserId == id)
                    return target;
            }
            return null;
        }

        public static Color GetPlayerColor(VRRig Player)
        {
            switch (Player.setMatIndex)
            {
                case 1:
                    return Color.red;
                case 2:
                case 11:
                    return new Color32(255, 128, 0, 255);
                case 3:
                case 7:
                    return Color.blue;
                case 12:
                    return Color.green;
                default:
                    return Player.playerColor;
            }
        }
    }
}

