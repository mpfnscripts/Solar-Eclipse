using BepInEx;
using GorillaLocomotion;
using HarmonyLib;
using SolarEclipse.Classes;
using SolarEclipse.Notifications;
using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.XR;
using static SolarEclipse.Menu.Buttons;
using static SolarEclipse.Settings;



namespace SolarEclipse.Menu
{
    [HarmonyPatch(typeof(GTPlayer), "LateUpdate")]
    public class Main : MonoBehaviour
    {
        
        public static void Prefix()
        {
            
                try
                {
                    bool toOpen = (!rightHanded && ControllerInputPoller.instance.leftControllerSecondaryButton) || (rightHanded && ControllerInputPoller.instance.rightControllerSecondaryButton);
                    bool keyboardOpen = UnityInput.Current.GetKey(keyboardButton);

                    if (menu == null)
                    {
                        if (toOpen || keyboardOpen)
                        {
                            CreateMenu();
                            RecenterMenu(rightHanded, keyboardOpen);
                            if (reference == null)
                                CreateReference(rightHanded);
                        }
                    }
                    else
                    {
                        if (toOpen || keyboardOpen)
                            RecenterMenu(rightHanded, keyboardOpen);
                        else
                        {
                            GameObject.Find("Shoulder Camera").transform.Find("CM vcam1").gameObject.SetActive(true);

                            Rigidbody comp = menu.AddComponent(typeof(Rigidbody)) as Rigidbody;
                            comp.linearVelocity = (rightHanded ? GTPlayer.Instance.LeftHand.velocityTracker : GTPlayer.Instance.RightHand.velocityTracker).GetAverageVelocity(true, 0);

                            Destroy(menu, 2f);
                            menu = null;

                            Destroy(reference);
                            reference = null;
                        }
                    }
                }
                catch (Exception exc)
                {
                    Debug.LogError(string.Format("{0} // Error initializing at {1}: {2}", PluginInfo.Name, exc.StackTrace, exc.Message));
                }

            
                try
                {
                    
                        if (fpsObject != null)
                            fpsObject.text = "FPS " + Mathf.Ceil(1f / Time.unscaledDeltaTime).ToString("F0");

                    
                        foreach (ButtonInfo button in buttons
                            .SelectMany(list => list)
                            .Where(button => button.enabled && button.method != null))
                        {
                            try
                            {
                                button.method.Invoke();
                            }
                            catch (Exception exc)
                            {
                                Debug.LogError(string.Format("{0} // Error with mod {1} at {2}: {3}", PluginInfo.Name, button.buttonText, exc.StackTrace, exc.Message));
                            }
                        }
                } catch (Exception exc)
                {
                    Debug.LogError(string.Format("{0} // Error with executing mods at {1}: {2}", PluginInfo.Name, exc.StackTrace, exc.Message));
                }
        }

        
        private const float MenuDepthOffset = 0.06f;
        
        
        private const float HandPanelClearance = 0.09f;
        private static readonly List<GameObject> hitboxObjects = new List<GameObject>();

        private static string GetCategoryName(int index)
        {
            switch (index)
            {
                case 0: return "Main Menu";
                case 1: return "Settings";
                case 2: return "Menu Settings";
                case 3: return "Movement Settings";
                case 4: return "Room Mods";
                case 5: return "Movement Mods";
                case 6: return "Safety Mods";
                case 7: return "Other Mods";
                case 8: return "Visual Mods";
                case 9: return "Overpowered Mods";
                case 10: return "Advantage Mods";
                case 11: return "Themes";
                default: return "Menu";
            }
        }

        private static MenuTheme FindTheme(string name)
        {
            foreach (MenuTheme candidate in ModernUI.Themes)
            {
                if (candidate.Name == name)
                    return candidate;
            }
            return null;
        }

        private static string BuildTitle(string accentHex)
        {
            string name = string.IsNullOrEmpty(PluginInfo.Name) ? "Menu" : PluginInfo.Name.ToUpperInvariant();
            int space = name.IndexOf(' ');
            if (space > 0)
                return "<color=#" + accentHex + ">" + name.Substring(0, space) + "</color>" + name.Substring(space);
            return "<color=#" + accentHex + ">" + name + "</color>";
        }

        private static bool IsNavigationButton(ButtonInfo button)
        {
            if (button == null || button.isTogglable || string.IsNullOrEmpty(button.toolTip))
                return false;

            return button.toolTip.StartsWith("Opens", StringComparison.Ordinal)
                || button.toolTip.StartsWith("Returns", StringComparison.Ordinal);
        }

        private static void SetHitboxLayers(bool keyboardMode)
        {
            int layer = keyboardMode ? 0 : 2;
            for (int i = 0; i < hitboxObjects.Count; i++)
            {
                if (hitboxObjects[i] != null)
                    hitboxObjects[i].layer = layer;
            }
        }

        private static void CreateHitbox(string relatedText, float centerX, float centerY, float width, float height)
        {
            const float thickness = 0.02f;
            
            const float hitboxX = MenuDepthOffset - thickness * 0.5f;

            GameObject hitbox = new GameObject("Hitbox_" + relatedText);
            hitbox.transform.SetParent(menu.transform, false);
            hitbox.transform.localPosition = new Vector3(hitboxX, -centerX * ModernUI.UnitScale, centerY * ModernUI.UnitScale);
            hitbox.transform.localRotation = Quaternion.identity;
            hitbox.transform.localScale = new Vector3(thickness, width * ModernUI.UnitScale, height * ModernUI.UnitScale);
            if (!UnityInput.Current.GetKey(keyboardButton))
                hitbox.layer = 2; 
            BoxCollider collider = hitbox.AddComponent<BoxCollider>();
            collider.isTrigger = true;
            hitbox.AddComponent<Classes.Button>().relatedText = relatedText;
            hitboxObjects.Add(hitbox);
        }

        private static void CreateFooterButton(string relatedText, string label, float centerX, float centerY,
            float width, float height, ThemeSprites sprites, MenuTheme theme)
        {
            Transform root = canvasObject.transform;

            ModernUI.CreateImage(root, "FooterBg_" + relatedText, sprites.SurfaceSmall, Color.white, centerX, centerY, width, height, true);

            TextMeshProUGUI text = ModernUI.CreateText(root, "FooterLabel_" + relatedText, label,
                centerX, centerY, width, height, 8.2f, theme.TextPrimary, TextAlignmentOptions.Center, true);
            text.characterSpacing = 6f;

            CreateHitbox(relatedText, centerX, centerY, width, height);
        }

        private static void CreateButtonVisual(ButtonInfo method, float centerY, ThemeSprites sprites, MenuTheme theme)
        {
            Transform root = canvasObject.transform;

            bool isThemeButton = currentCategory == 11;
            bool isActiveTheme = isThemeButton && method.buttonText == theme.Name;
            bool active = method.enabled || isActiveTheme;

            ModernUI.CreateImage(root, "ButtonBg_" + method.buttonText,
                active ? sprites.Active : sprites.Surface, Color.white, 0f, centerY, 312f, 35f, true);

            TextMeshProUGUI label = ModernUI.CreateText(root, "ButtonLabel_" + method.buttonText,
                method.overlapText ?? method.buttonText,
                -20f, centerY, 240f, 30f, 12.4f,
                active ? theme.TextOnAccent : theme.TextPrimary,
                TextAlignmentOptions.Left, true);
            label.enableAutoSizing = true;
            label.fontSizeMin = 7.5f;
            label.fontSizeMax = 12.4f;
            label.overflowMode = TextOverflowModes.Ellipsis;
            label.characterSpacing = 0.2f;

            if (isActiveTheme)
            {
                ModernUI.CreateImage(root, "Selected_" + method.buttonText, ModernUI.CircleSprite,
                    theme.TextOnAccent, 135f, centerY, 8f, 8f, false);
            }
            else if (method.isTogglable)
            {
                Color trackColor = active ? theme.KnobTrackOn : theme.KnobTrackOff;
                ModernUI.CreateImage(root, "SwitchTrack_" + method.buttonText, ModernUI.WhitePillSprite,
                    trackColor, 125f, centerY, 34f, 16f, true);
                ModernUI.CreateImage(root, "SwitchKnob_" + method.buttonText, ModernUI.CircleSprite,
                    active ? theme.TextOnAccent : ModernUI.Alpha(theme.TextPrimary, 0.55f),
                    125f + (active ? 9f : -9f), centerY, 12f, 12f, false);
            }
            else if (isThemeButton)
            {
                MenuTheme swatch = FindTheme(method.buttonText);
                Color swatchColor = swatch != null ? swatch.Accent : theme.Accent;
                ModernUI.CreateImage(root, "Swatch_" + method.buttonText, ModernUI.CircleSprite,
                    swatchColor, 135f, centerY, 9f, 9f, false);
                if (swatch != null)
                {
                    ModernUI.CreateImage(root, "SwatchCore_" + method.buttonText, ModernUI.CircleSprite,
                        ModernUI.Alpha(swatch.PanelBottom, 0.85f), 135f, centerY, 3.6f, 3.6f, false);
                }
            }
            else if (IsNavigationButton(method))
            {
                ModernUI.CreateText(root, "Arrow_" + method.buttonText, "›",
                    137f, centerY, 22f, 26f, 16f,
                    active ? theme.TextOnAccent : theme.TextMuted, TextAlignmentOptions.Center, true);
            }
            else
            {
                ModernUI.CreateImage(root, "Dot_" + method.buttonText, ModernUI.CircleSprite,
                    active ? ModernUI.Alpha(theme.TextOnAccent, 0.55f) : ModernUI.Alpha(theme.Accent, 0.55f),
                    136f, centerY, 5f, 5f, false);
            }

            CreateHitbox(method.buttonText, 0f, centerY, 312f, 35f);
        }

        public static void CreateMenu()
        {
            hitboxObjects.Clear();

            MenuTheme theme = Settings.CurrentTheme;
            ThemeSprites sprites = ModernUI.GetSprites(theme);

            
            menu = new GameObject("SolarEclipseMenu");
            menu.transform.localScale = Vector3.one;

            
            canvasObject = new GameObject("MenuCanvas", typeof(RectTransform));
            canvasObject.transform.SetParent(menu.transform, false);
            canvasObject.transform.localPosition = new Vector3(MenuDepthOffset, 0f, 0f);
            canvasObject.transform.localRotation = Quaternion.Euler(180f, 90f, 90f);
            canvasObject.transform.localScale = Vector3.one * ModernUI.UnitScale;

            Canvas canvas = canvasObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;
            canvas.sortingOrder = 1;

            CanvasScaler scaler = canvasObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize;
            scaler.scaleFactor = 1f;
            scaler.dynamicPixelsPerUnit = 1f;
            scaler.referencePixelsPerUnit = 100f;

            RectTransform canvasRect = canvasObject.GetComponent<RectTransform>();
            canvasRect.anchorMin = canvasRect.anchorMax = new Vector2(0.5f, 0.5f);
            canvasRect.pivot = new Vector2(0.5f, 0.5f);
            canvasRect.anchoredPosition = Vector2.zero;
            canvasRect.sizeDelta = new Vector2(420f, 540f);

            Transform root = canvasObject.transform;

            
            ModernUI.CreateImage(root, "DropShadow", ModernUI.ShadowSprite, theme.Shadow, 0f, -5f, 388f, 500f, true);
            ModernUI.CreateImage(root, "AmbientGlow", ModernUI.ShadowSprite, theme.Glow, 0f, 0f, 376f, 488f, true);
            Image panel = ModernUI.CreateImage(root, "Panel", sprites.Panel, Color.white, 0f, 0f, 340f, 452f, true);
            menuBackground = panel.gameObject;

            
            Color accent = theme.Accent;
            Color panelSpot = Color.Lerp(theme.PanelTop, theme.PanelBottom, 0.16f);

            ModernUI.CreateImage(root, "LogoGlow", ModernUI.CircleSprite, ModernUI.Alpha(accent, 0.18f), -146f, 193f, 38f, 38f, false);
            ModernUI.CreateImage(root, "LogoDisc", ModernUI.CircleSprite, accent, -146f, 193f, 22f, 22f, false);
            ModernUI.CreateImage(root, "LogoCut", ModernUI.CircleSprite, panelSpot, -143.4f, 195.6f, 18.5f, 18.5f, false);

            string accentHex = ColorUtility.ToHtmlStringRGB(accent);

            TextMeshProUGUI title = ModernUI.CreateText(root, "Title", BuildTitle(accentHex),
                -25f, 197f, 200f, 28f, 20f, theme.TextPrimary, TextAlignmentOptions.Left, true);
            title.characterSpacing = 6.5f;
            title.enableAutoSizing = true;
            title.fontSizeMin = 11f;
            title.fontSizeMax = 20f;

            string categoryName = GetCategoryName(currentCategory).ToUpperInvariant();
            TextMeshProUGUI subtitle = ModernUI.CreateText(root, "Subtitle",
                "<color=#" + accentHex + ">//</color>  " + categoryName,
                -10f, 174f, 232f, 14f, 8.2f, theme.TextMuted, TextAlignmentOptions.Left, false);
            subtitle.characterSpacing = 10f;

            int pageCount = Mathf.Max(1, Mathf.CeilToInt(buttons[currentCategory].Length / (float)buttonsPerPage));
            int shownPage = Mathf.Clamp(pageNumber, 0, pageCount - 1);

            ModernUI.CreateImage(root, "PagePill", sprites.Pill, Color.white, 136f, 195f, 58f, 22f, true);
            TextMeshProUGUI pageText = ModernUI.CreateText(root, "PageText",
                "<color=#" + accentHex + ">" + (shownPage + 1).ToString("00") + "</color> / " + pageCount.ToString("00"),
                136f, 195f, 58f, 22f, 8.4f, theme.TextPrimary, TextAlignmentOptions.Center, true);
            pageText.characterSpacing = 3f;

            if (fpsCounter)
            {
                ModernUI.CreateImage(root, "FpsPill", sprites.Pill, Color.white, 136f, 170f, 58f, 18f, true);
                fpsObject = ModernUI.CreateText(root, "FpsText",
                    "FPS " + Mathf.Ceil(1f / Time.unscaledDeltaTime).ToString("F0"),
                    136f, 170f, 58f, 18f, 7.2f, theme.TextMuted, TextAlignmentOptions.Center, false);
                fpsObject.characterSpacing = 2f;
            }
            else
            {
                fpsObject = null;
            }

            
            ModernUI.CreateImage(root, "Divider", null, ModernUI.Alpha(theme.TextPrimary, theme.Light ? 0.12f : 0.08f), 0f, 157f, 312f, 1f, false);
            ModernUI.CreateImage(root, "DividerAccent", null, accent, -142f, 157f, 28f, 2f, false);

            
            ButtonInfo[] activeButtons = buttons[currentCategory].Skip(shownPage * buttonsPerPage).Take(buttonsPerPage).ToArray();
            for (int i = 0; i < activeButtons.Length; i++)
            {
                float centerY = 133.5f - i * 41f;
                CreateButtonVisual(activeButtons[i], centerY, sprites, theme);
            }

            
            CreateFooterButton("PreviousPage", "‹  PREV", -100f, -197f, 86f, 28f, sprites, theme);
            CreateFooterButton("NextPage", "NEXT  ›", 100f, -197f, 86f, 28f, sprites, theme);

            if (disconnectButton)
            {
                ModernUI.CreateImage(root, "DisconnectBg", sprites.Danger, Color.white, 0f, -197f, 90f, 28f, true);
                TextMeshProUGUI disconnectText = ModernUI.CreateText(root, "DisconnectText", "DISCONNECT",
                    0f, -197f, 90f, 28f, 7.6f, theme.Danger, TextAlignmentOptions.Center, true);
                disconnectText.characterSpacing = 5f;
                CreateHitbox("Disconnect", 0f, -197f, 90f, 28f);
            }
            else
            {
                float startX = -(pageCount - 1) * 4.5f;
                for (int p = 0; p < pageCount; p++)
                {
                    bool activePage = p == shownPage;
                    float dotSize = activePage ? 6f : 5f;
                    ModernUI.CreateImage(root, "PageDot_" + p, ModernUI.CircleSprite,
                        activePage ? accent : ModernUI.Alpha(theme.TextPrimary, 0.18f),
                        startX + p * 9f, -197f, dotSize, dotSize, false);
                }
            }
        }

        public static void RecreateMenu()
        {
            if (menu != null)
            {
                menu.SetActive(false);
                Destroy(menu);
                menu = null;

                CreateMenu();
                RecenterMenu(rightHanded, UnityInput.Current.GetKey(keyboardButton));
            }
        }

        public static void RecenterMenu(bool isRightHanded, bool isKeyboardCondition)
        {
            SetHitboxLayers(isKeyboardCondition);

            if (!isKeyboardCondition)
            {
                if (!isRightHanded)
                {
                    menu.transform.rotation = GorillaTagger.Instance.leftHandTransform.rotation;
                    menu.transform.position = GorillaTagger.Instance.leftHandTransform.position + menu.transform.right * HandPanelClearance;
                }
                else
                {
                    Vector3 rotation = GorillaTagger.Instance.rightHandTransform.rotation.eulerAngles;
                    rotation += new Vector3(0f, 0f, 180f);
                    menu.transform.rotation = Quaternion.Euler(rotation);
                    menu.transform.position = GorillaTagger.Instance.rightHandTransform.position + menu.transform.right * HandPanelClearance;
                }
            }
            else
            {
                try
                {
                    TPC = GameObject.Find("Player Objects/Third Person Camera/Shoulder Camera").GetComponent<Camera>();
                }
                catch { }

                GameObject.Find("Shoulder Camera").transform.Find("CM vcam1").gameObject.SetActive(false);

                if (TPC != null)
                {
                    TPC.transform.position = new Vector3(-999f, -999f, -999f);
                    TPC.transform.rotation = Quaternion.identity;
                    GameObject bg = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    bg.transform.localScale = new Vector3(10f, 10f, 0.01f);
                    bg.transform.transform.position = TPC.transform.position + TPC.transform.forward;
                    Color realcolor = backgroundColor.GetCurrentColor();
                    bg.GetComponent<Renderer>().material.color = new Color32((byte)(realcolor.r * 50), (byte)(realcolor.g * 50), (byte)(realcolor.b * 50), 255);
                    Destroy(bg, 0.05f);
                    menu.transform.parent = TPC.transform;
                    menu.transform.position = TPC.transform.position + (TPC.transform.forward * 0.5f) + (TPC.transform.up * -0.02f);
                    menu.transform.rotation = TPC.transform.rotation * Quaternion.Euler(-90f, 90f, 0f);

                    if (reference != null)
                    {
                        if (Mouse.current.leftButton.isPressed)
                        {
                            Ray ray = TPC.ScreenPointToRay(Mouse.current.position.ReadValue());
                            bool hitButton = Physics.Raycast(ray, out RaycastHit hit, 100);
                            if (hitButton)
                            {
                                Classes.Button collide = hit.transform.gameObject.GetComponent<Classes.Button>();
                                collide?.OnTriggerEnter(buttonCollider);
                            }
                        } 
                        else
                            reference.transform.position = new Vector3(999f, -999f, -999f);
                    }
                }
            }
        }

        public static void CreateReference(bool isRightHanded)
        {
            reference = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            reference.transform.parent = isRightHanded ? GorillaTagger.Instance.leftHandTransform : GorillaTagger.Instance.rightHandTransform;
            reference.GetComponent<Renderer>().material.color = backgroundColor.colors[0].color;
            reference.transform.localPosition = new Vector3(0f, -0.1f, 0f);
            reference.transform.localScale = new Vector3(0.01f, 0.01f, 0.01f);
            buttonCollider = reference.GetComponent<SphereCollider>();

            ColorChanger colorChanger = reference.AddComponent<ColorChanger>();
            colorChanger.colors = backgroundColor;
        }

        public static void Toggle(string buttonText)
        {
            int lastPage = ((buttons[currentCategory].Length + buttonsPerPage - 1) / buttonsPerPage) - 1;
            if (buttonText == "PreviousPage")
            {
                pageNumber--;
                if (pageNumber < 0)
                    pageNumber = lastPage;
            } else
            {
                if (buttonText == "NextPage")
                {
                    pageNumber++;
                    if (pageNumber > lastPage)
                        pageNumber = 0;
                } else
                {
                    ButtonInfo target = GetIndex(buttonText);
                    if (target != null)
                    {
                        if (target.isTogglable)
                        {
                            target.enabled = !target.enabled;
                            if (target.enabled)
                            {
                                NotifiLib.SendNotification("<color=grey>[</color><color=green>ENABLE</color><color=grey>]</color> " + target.toolTip);
                                if (target.enableMethod != null)
                                    try { target.enableMethod.Invoke(); } catch { }
                            }
                            else
                            {
                                NotifiLib.SendNotification("<color=grey>[</color><color=red>DISABLE</color><color=grey>]</color> " + target.toolTip);
                                if (target.disableMethod != null)
                                    try { target.disableMethod.Invoke(); } catch { }
                            }
                        }
                        else
                        {
                            NotifiLib.SendNotification("<color=grey>[</color><color=green>ENABLE</color><color=grey>]</color> " + target.toolTip);
                            if (target.method != null)
                                try { target.method.Invoke(); } catch { }
                        }
                    }
                    else
                        Debug.LogError(buttonText + " does not exist");
                }
            }
            RecreateMenu();
        }

        private static readonly Dictionary<string, (int Category, int Index)> cacheGetIndex = new Dictionary<string, (int Category, int Index)>(); 
        public static ButtonInfo GetIndex(string buttonText)
        {
            if (buttonText == null)
                return null;

            if (cacheGetIndex.ContainsKey(buttonText))
            {
                var CacheData = cacheGetIndex[buttonText];
                try
                {
                    if (buttons[CacheData.Category][CacheData.Index].buttonText == buttonText)
                        return buttons[CacheData.Category][CacheData.Index];
                }
                catch { cacheGetIndex.Remove(buttonText); }
            }

            int categoryIndex = 0;
            foreach (ButtonInfo[] buttons in buttons)
            {
                int buttonIndex = 0;
                foreach (ButtonInfo button in buttons)
                {
                    if (button.buttonText == buttonText)
                    {
                        try
                        {
                            cacheGetIndex.Add(buttonText, (categoryIndex, buttonIndex));
                        }
                        catch
                        {
                            if (cacheGetIndex.ContainsKey(buttonText))
                                cacheGetIndex.Remove(buttonText);
                        }

                        return button;
                    }
                    buttonIndex++;
                }
                categoryIndex++;
            }

            return null;
        }

        public static Vector3 RandomVector3(float range = 1f) =>
            new Vector3(UnityEngine.Random.Range(-range, range),
                        UnityEngine.Random.Range(-range, range),
                        UnityEngine.Random.Range(-range, range));

        public static Quaternion RandomQuaternion(float range = 360f) =>
            Quaternion.Euler(UnityEngine.Random.Range(0f, range),
                        UnityEngine.Random.Range(0f, range),
                        UnityEngine.Random.Range(0f, range));

        public static Color RandomColor(byte range = 255, byte alpha = 255) =>
            new Color32((byte)UnityEngine.Random.Range(0, range),
                        (byte)UnityEngine.Random.Range(0, range),
                        (byte)UnityEngine.Random.Range(0, range),
                        alpha);

        public static (Vector3 position, Quaternion rotation, Vector3 up, Vector3 forward, Vector3 right) TrueLeftHand()
        {
            Quaternion rot = GorillaTagger.Instance.leftHandTransform.rotation * GTPlayer.Instance.LeftHand.handRotOffset;
            return (GorillaTagger.Instance.leftHandTransform.position + GorillaTagger.Instance.leftHandTransform.rotation * GTPlayer.Instance.LeftHand.handOffset, rot, rot * Vector3.up, rot * Vector3.forward, rot * Vector3.right);
        }

        public static (Vector3 position, Quaternion rotation, Vector3 up, Vector3 forward, Vector3 right) TrueRightHand()
        {
            Quaternion rot = GorillaTagger.Instance.rightHandTransform.rotation * GTPlayer.Instance.RightHand.handRotOffset;
            return (GorillaTagger.Instance.rightHandTransform.position + GorillaTagger.Instance.rightHandTransform.rotation * GTPlayer.Instance.RightHand.handOffset, rot, rot * Vector3.up, rot * Vector3.forward, rot * Vector3.right);
        }

        public static void WorldScale(GameObject obj, Vector3 targetWorldScale)
        {
            Vector3 parentScale = obj.transform.parent.lossyScale;
            obj.transform.localScale = new Vector3(
                targetWorldScale.x / parentScale.x,
                targetWorldScale.y / parentScale.y,
                targetWorldScale.z / parentScale.z
            );
        }

        public static void FixStickyColliders(GameObject platform)
        {
            Vector3[] localPositions = new Vector3[]
            {
                new Vector3(0, 1f, 0),
                new Vector3(0, -1f, 0),
                new Vector3(1f, 0, 0),
                new Vector3(-1f, 0, 0),
                new Vector3(0, 0, 1f),
                new Vector3(0, 0, -1f)
            };
            Quaternion[] localRotations = new Quaternion[]
            {
                Quaternion.Euler(90, 0, 0),
                Quaternion.Euler(-90, 0, 0),
                Quaternion.Euler(0, -90, 0),
                Quaternion.Euler(0, 90, 0),
                Quaternion.identity,
                Quaternion.Euler(0, 180, 0)
            };
            for (int i = 0; i < localPositions.Length; i++)
            {
                GameObject side = GameObject.CreatePrimitive(PrimitiveType.Cube);
                try
                {
                    if (platform.GetComponent<GorillaSurfaceOverride>() != null)
                    {
                        side.AddComponent<GorillaSurfaceOverride>().overrideIndex = platform.GetComponent<GorillaSurfaceOverride>().overrideIndex;
                    }
                }
                catch { }
                float size = 0.025f;
                side.transform.SetParent(platform.transform);
                side.transform.position = localPositions[i] * (size / 2);
                side.transform.rotation = localRotations[i];
                WorldScale(side, new Vector3(size, size, 0.01f));
                side.GetComponent<Renderer>().enabled = false;
            }
        }

        private static int? noInvisLayerMask;
        public static int NoInvisLayerMask()
        {
            noInvisLayerMask ??= ~(
                1 << LayerMask.NameToLayer("TransparentFX") |
                1 << LayerMask.NameToLayer("Ignore Raycast") |
                1 << LayerMask.NameToLayer("Zone") |
                1 << LayerMask.NameToLayer("Gorilla Trigger") |
                1 << LayerMask.NameToLayer("Gorilla Boundary") |
                1 << LayerMask.NameToLayer("GorillaCosmetics") |
                1 << LayerMask.NameToLayer("GorillaParticle"));

            return noInvisLayerMask ?? GTPlayer.Instance.locomotionEnabledLayers;
        }

        public static bool gunLocked;
        public static VRRig lockTarget;

        public static (RaycastHit Ray, GameObject NewPointer) RenderGun(int? overrideLayerMask = null)
        {
            Transform GunTransform = GorillaTagger.Instance.rightHandTransform;

            Vector3 StartPosition = GunTransform.position;
            Vector3 Direction = GunTransform.forward;

            Physics.Raycast(StartPosition + Direction / 4f, Direction, out var Ray, 512f, overrideLayerMask ?? NoInvisLayerMask());
            Vector3 EndPosition = gunLocked ? lockTarget.transform.position : Ray.point;

            if (EndPosition == Vector3.zero)
                EndPosition = StartPosition + Direction * 512f;

            if (GunPointer == null)
                GunPointer = GameObject.CreatePrimitive(PrimitiveType.Sphere);

            GunPointer.SetActive(true);
            GunPointer.transform.localScale = new Vector3(0.2f, 0.2f, 0.2f);
            GunPointer.transform.position = EndPosition;

            Renderer PointerRenderer = GunPointer.GetComponent<Renderer>();
            PointerRenderer.material.shader = Shader.Find("GUI/Text Shader");
            PointerRenderer.material.color = gunLocked || ControllerInputPoller.TriggerFloat(XRNode.RightHand) > 0.5f ? buttonColors[1].GetCurrentColor() : buttonColors[0].GetCurrentColor();

            Destroy(GunPointer.GetComponent<Collider>());

            if (GunLine == null)
            {
                GameObject line = new GameObject("iiMenu_GunLine");
                GunLine = line.AddComponent<LineRenderer>();
            }

            GunLine.gameObject.SetActive(true);
            GunLine.material.shader = Shader.Find("GUI/Text Shader");
            GunLine.startColor = backgroundColor.GetCurrentColor();
            GunLine.endColor = backgroundColor.GetCurrentColor(0.5f);
            GunLine.startWidth = 0.025f;
            GunLine.endWidth = 0.025f;
            GunLine.positionCount = 2;
            GunLine.useWorldSpace = true;

            GunLine.SetPosition(0, StartPosition);
            GunLine.SetPosition(1, EndPosition);

            return (Ray, GunPointer);
        }

        
        
        
        public static GameObject menu;
        public static GameObject menuBackground;   
        public static GameObject reference;
        public static GameObject canvasObject;

        public static SphereCollider buttonCollider;
        public static Camera TPC;
        public static TextMeshProUGUI fpsObject;

        private static GameObject GunPointer;
        private static LineRenderer GunLine;

        
        public static int pageNumber = 0;
        public static int _currentCategory;
        public static int currentCategory
        {
            get => _currentCategory;
            set
            {
                _currentCategory = value;
                pageNumber = 0;
            }
        }
    }
}

