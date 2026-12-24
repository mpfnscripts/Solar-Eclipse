using System;
using System.Collections.Generic;
using SolarEclipse.Classes;
using UnityEngine;

namespace SolarEclipse.Mods
{
    public class Visual
    {
        

        
        
        private static List<VRRig> GetTrackedRigs()
        {
            List<VRRig> rigs = new List<VRRig>();
            IReadOnlyList<VRRig> activeRigs = VRRigCache.ActiveRigs;
            if (activeRigs == null)
                return rigs;

            foreach (VRRig rig in activeRigs)
            {
                if (rig != null && !rig.isLocal)
                    rigs.Add(rig);
            }
            return rigs;
        }

        

        private static Color originalAmbientLight;
        private static bool originalFog;
        private static bool savedRenderSettings;

        public static void EnableFullbright()
        {
            if (!savedRenderSettings)
            {
                originalAmbientLight = RenderSettings.ambientLight;
                originalFog = RenderSettings.fog;
                savedRenderSettings = true;
            }

            Fullbright();
        }

        public static void Fullbright()
        {
            RenderSettings.ambientLight = Color.white;
            RenderSettings.fog = false;
        }

        public static void DisableFullbright()
        {
            if (!savedRenderSettings)
                return;

            RenderSettings.ambientLight = originalAmbientLight;
            RenderSettings.fog = originalFog;
            savedRenderSettings = false;
        }

        

        private static bool fogWasEnabled;

        public static void EnableNoFog()
        {
            fogWasEnabled = RenderSettings.fog;
            RenderSettings.fog = false;
        }

        public static void NoFog()
        {
            RenderSettings.fog = false;
        }

        public static void DisableNoFog()
        {
            RenderSettings.fog = fogWasEnabled;
        }

        

        private static readonly Dictionary<VRRig, LineRenderer> tracerLines = new Dictionary<VRRig, LineRenderer>();
        private static Material tracerMaterial;

        private static Material GetTracerMaterial()
        {
            if (tracerMaterial != null)
                return tracerMaterial;

            Shader shader = Shader.Find("Sprites/Default");
            if (shader == null)
                shader = Shader.Find("GUI/Text Shader");

            tracerMaterial = new Material(shader);
            return tracerMaterial;
        }

        public static void PlayerTracers()
        {
            List<VRRig> rigs = GetTrackedRigs();
            Material material = GetTracerMaterial();
            Vector3 origin = GorillaTagger.Instance.leftHandTransform.position;

            
            List<VRRig> staleRigs = null;
            foreach (KeyValuePair<VRRig, LineRenderer> pair in tracerLines)
            {
                if (pair.Key == null || pair.Value == null || !rigs.Contains(pair.Key))
                {
                    if (staleRigs == null)
                        staleRigs = new List<VRRig>();
                    staleRigs.Add(pair.Key);
                }
            }

            if (staleRigs != null)
            {
                foreach (VRRig rig in staleRigs)
                {
                    LineRenderer staleLine;
                    if (rig != null && tracerLines.TryGetValue(rig, out staleLine) && staleLine != null)
                        UnityEngine.Object.Destroy(staleLine.gameObject);
                    tracerLines.Remove(rig);
                }
            }

            foreach (VRRig rig in rigs)
            {
                LineRenderer line;
                if (!tracerLines.TryGetValue(rig, out line) || line == null)
                {
                    GameObject lineObject = new GameObject("iiMenu_Tracer");
                    line = lineObject.AddComponent<LineRenderer>();
                    line.material = material;
                    line.positionCount = 2;
                    line.useWorldSpace = true;
                    line.startWidth = 0.02f;
                    line.endWidth = 0.02f;
                    tracerLines[rig] = line;
                }

                Color rigColor = RigManager.GetPlayerColor(rig);
                line.startColor = rigColor;
                line.endColor = rigColor;
                line.SetPosition(0, origin);
                line.SetPosition(1, rig.transform.position + Vector3.up * 0.5f);
            }
        }

        public static void DisablePlayerTracers()
        {
            foreach (LineRenderer line in tracerLines.Values)
            {
                if (line != null)
                    UnityEngine.Object.Destroy(line.gameObject);
            }
            tracerLines.Clear();
        }

        

        private static TrailRenderer leftTrail;
        private static TrailRenderer rightTrail;
        private static Material trailMaterial;

        public static void EnableHandTrails()
        {
            if (GorillaTagger.Instance == null)
                return;

            if (trailMaterial == null)
            {
                Shader shader = Shader.Find("Sprites/Default");
                if (shader == null)
                    shader = Shader.Find("GUI/Text Shader");
                trailMaterial = new Material(shader);
            }

            if (leftTrail == null)
                leftTrail = CreateTrail(GorillaTagger.Instance.leftHandTransform);
            if (rightTrail == null)
                rightTrail = CreateTrail(GorillaTagger.Instance.rightHandTransform);
        }

        private static TrailRenderer CreateTrail(Transform hand)
        {
            TrailRenderer trail = hand.gameObject.AddComponent<TrailRenderer>();
            trail.time = 0.5f;
            trail.startWidth = 0.05f;
            trail.endWidth = 0f;
            trail.material = trailMaterial;
            trail.startColor = new Color(0.2f, 0.85f, 1f, 1f);
            trail.endColor = new Color(0.2f, 0.85f, 1f, 0f);
            trail.minVertexDistance = 0.02f;
            return trail;
        }

        public static void DisableHandTrails()
        {
            if (leftTrail != null)
                UnityEngine.Object.Destroy(leftTrail);
            if (rightTrail != null)
                UnityEngine.Object.Destroy(rightTrail);

            leftTrail = null;
            rightTrail = null;
        }

        

        public static void EnableHideBody()
        {
            if (VRRig.LocalRig != null && VRRig.LocalRig.mainSkin != null)
                VRRig.LocalRig.mainSkin.enabled = false;
        }

        public static void DisableHideBody()
        {
            if (VRRig.LocalRig != null && VRRig.LocalRig.mainSkin != null)
                VRRig.LocalRig.mainSkin.enabled = true;
        }

        

        private static readonly Dictionary<VRRig, TextMesh> nameTags = new Dictionary<VRRig, TextMesh>();

        public static void PlayerNameTags()
        {
            List<VRRig> rigs = GetTrackedRigs();

            List<VRRig> staleRigs = null;
            foreach (KeyValuePair<VRRig, TextMesh> pair in nameTags)
            {
                if (pair.Key == null || pair.Value == null || !rigs.Contains(pair.Key))
                {
                    if (staleRigs == null)
                        staleRigs = new List<VRRig>();
                    staleRigs.Add(pair.Key);
                }
            }

            if (staleRigs != null)
            {
                foreach (VRRig rig in staleRigs)
                {
                    TextMesh staleTag;
                    if (rig != null && nameTags.TryGetValue(rig, out staleTag) && staleTag != null)
                        UnityEngine.Object.Destroy(staleTag.gameObject);
                    nameTags.Remove(rig);
                }
            }

            Vector3 cameraPosition = GorillaTagger.Instance.headCollider.transform.position;

            foreach (VRRig rig in rigs)
            {
                TextMesh tag;
                if (!nameTags.TryGetValue(rig, out tag) || tag == null)
                {
                    GameObject tagObject = new GameObject("iiMenu_NameTag");
                    tag = tagObject.AddComponent<TextMesh>();
                    tag.font = SolarEclipse.Settings.currentFont;
                    tag.fontSize = 48;
                    tag.characterSize = 0.03f;
                    tag.anchor = TextAnchor.LowerCenter;
                    tag.alignment = TextAlignment.Center;
                    tag.color = Color.white;

                    var player = RigManager.GetPlayerFromVRRig(rig);
                    tag.text = player != null && !string.IsNullOrEmpty(player.NickName) ? player.NickName : "Player";

                    nameTags[rig] = tag;
                }

                Vector3 tagPosition = rig.transform.position + Vector3.up * 0.6f;
                tag.transform.position = tagPosition;

                Vector3 lookDirection = tagPosition - cameraPosition;
                if (lookDirection.sqrMagnitude > 0.0001f)
                    tag.transform.rotation = Quaternion.LookRotation(lookDirection);
            }
        }

        public static void DisablePlayerNameTags()
        {
            foreach (TextMesh tag in nameTags.Values)
            {
                if (tag != null)
                    UnityEngine.Object.Destroy(tag.gameObject);
            }
            nameTags.Clear();
        }

        

        private static ShadowQuality previousShadows;
        private static bool savedShadowQuality;

        public static void EnableNoShadows()
        {
            if (!savedShadowQuality)
            {
                previousShadows = QualitySettings.shadows;
                savedShadowQuality = true;
            }
            QualitySettings.shadows = ShadowQuality.Disable;
        }

        public static void DisableNoShadows()
        {
            if (!savedShadowQuality)
                return;

            QualitySettings.shadows = previousShadows;
            savedShadowQuality = false;
        }

        

        private static readonly Dictionary<VRRig, LineRenderer> beaconLines = new Dictionary<VRRig, LineRenderer>();

        public static void PlayerBeacons()
        {
            List<VRRig> rigs = GetTrackedRigs();
            Material material = GetTracerMaterial();

            
            List<VRRig> staleRigs = null;
            foreach (KeyValuePair<VRRig, LineRenderer> pair in beaconLines)
            {
                if (pair.Key == null || pair.Value == null || !rigs.Contains(pair.Key))
                {
                    if (staleRigs == null)
                        staleRigs = new List<VRRig>();
                    staleRigs.Add(pair.Key);
                }
            }

            if (staleRigs != null)
            {
                foreach (VRRig rig in staleRigs)
                {
                    LineRenderer staleLine;
                    if (rig != null && beaconLines.TryGetValue(rig, out staleLine) && staleLine != null)
                        UnityEngine.Object.Destroy(staleLine.gameObject);
                    beaconLines.Remove(rig);
                }
            }

            foreach (VRRig rig in rigs)
            {
                LineRenderer line;
                if (!beaconLines.TryGetValue(rig, out line) || line == null)
                {
                    GameObject lineObject = new GameObject("iiMenu_Beacon");
                    line = lineObject.AddComponent<LineRenderer>();
                    line.material = material;
                    line.positionCount = 2;
                    line.useWorldSpace = true;
                    line.startWidth = 0.05f;
                    line.endWidth = 0.05f;
                    beaconLines[rig] = line;
                }

                Color rigColor = RigManager.GetPlayerColor(rig);
                line.startColor = rigColor;
                line.endColor = rigColor;

                Vector3 basePosition = rig.transform.position;
                line.SetPosition(0, basePosition);
                line.SetPosition(1, basePosition + Vector3.up * 3f);
            }
        }

        public static void DisablePlayerBeacons()
        {
            foreach (LineRenderer line in beaconLines.Values)
            {
                if (line != null)
                    UnityEngine.Object.Destroy(line.gameObject);
            }
            beaconLines.Clear();
        }

        

        private class HighlightEntry
        {
            public GameObject Object;
            public MeshFilter Filter;
            public MeshRenderer Renderer;
            public Mesh Mesh;
            public Material Material;
            public SkinnedMeshRenderer Source;
        }

        private static readonly Dictionary<VRRig, HighlightEntry> highlights = new Dictionary<VRRig, HighlightEntry>();
        private static Shader highlightShader;

        private static Shader GetHighlightShader()
        {
            if (highlightShader == null)
                highlightShader = Shader.Find("GUI/Text Shader");
            return highlightShader;
        }

        public static void PlayerHighlighter()
        {
            List<VRRig> rigs = GetTrackedRigs();

            
            List<VRRig> staleRigs = null;
            foreach (KeyValuePair<VRRig, HighlightEntry> pair in highlights)
            {
                if (pair.Key == null || pair.Value == null || pair.Value.Object == null || pair.Value.Renderer == null || pair.Value.Source == null || !rigs.Contains(pair.Key))
                {
                    if (staleRigs == null)
                        staleRigs = new List<VRRig>();
                    staleRigs.Add(pair.Key);
                }
            }

            if (staleRigs != null)
            {
                foreach (VRRig rig in staleRigs)
                {
                    HighlightEntry staleEntry;
                    if (rig != null && highlights.TryGetValue(rig, out staleEntry) && staleEntry != null)
                        DestroyHighlight(staleEntry);
                    highlights.Remove(rig);
                }
            }

            foreach (VRRig rig in rigs)
            {
                SkinnedMeshRenderer skin = rig.mainSkin;
                if (skin == null || skin.sharedMesh == null)
                    continue;

                HighlightEntry entry;
                if (!highlights.TryGetValue(rig, out entry) || entry == null || entry.Object == null || entry.Source != skin)
                {
                    if (entry != null)
                        DestroyHighlight(entry);

                    entry = CreateHighlight(rig, skin);
                    if (entry == null)
                        continue;

                    highlights[rig] = entry;
                }

                
                if (entry.Mesh != null)
                {
                    try
                    {
                        skin.BakeMesh(entry.Mesh);
                        entry.Mesh.RecalculateBounds();
                    }
                    catch (Exception)
                    {
                    }
                }

                Color rigColor = RigManager.GetPlayerColor(rig);
                entry.Material.color = new Color(rigColor.r, rigColor.g, rigColor.b, 0.55f);
            }
        }

        private static HighlightEntry CreateHighlight(VRRig rig, SkinnedMeshRenderer skin)
        {
            Shader shader = GetHighlightShader();
            if (shader == null)
                return null;

            GameObject obj = new GameObject("iiMenu_Highlight");
            obj.transform.SetParent(skin.transform, false);
            obj.transform.localPosition = Vector3.zero;
            obj.transform.localRotation = Quaternion.identity;
            obj.transform.localScale = Vector3.one;

            MeshFilter filter = obj.AddComponent<MeshFilter>();
            MeshRenderer renderer = obj.AddComponent<MeshRenderer>();

            Mesh mesh = new Mesh();
            mesh.name = "iiMenu_HighlightMesh";
            skin.BakeMesh(mesh);
            filter.sharedMesh = mesh;

            Material material = new Material(shader);
            Color rigColor = RigManager.GetPlayerColor(rig);
            material.color = new Color(rigColor.r, rigColor.g, rigColor.b, 0.55f);
            renderer.material = material;
            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            renderer.receiveShadows = false;

            return new HighlightEntry
            {
                Object = obj,
                Filter = filter,
                Renderer = renderer,
                Mesh = mesh,
                Material = material,
                Source = skin
            };
        }

        private static void DestroyHighlight(HighlightEntry entry)
        {
            if (entry == null)
                return;

            if (entry.Object != null)
                UnityEngine.Object.Destroy(entry.Object);
            if (entry.Mesh != null)
                UnityEngine.Object.Destroy(entry.Mesh);
            if (entry.Material != null)
                UnityEngine.Object.Destroy(entry.Material);
        }

        public static void DisablePlayerHighlighter()
        {
            foreach (HighlightEntry entry in highlights.Values)
                DestroyHighlight(entry);
            highlights.Clear();
        }
    }
}

