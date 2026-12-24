using System;
using System.Collections.Generic;
using System.Text;
using GorillaNetworking;
using GorillaTagScripts;
using Photon.Pun;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace SolarEclipse.Classes
{
    public class QuickMonitorUI : MonoBehaviour
    {
        

        private const float PanelWidth = 468f;
        private const float PanelHeight = 320f;
        private const float SurfaceOffset = 0.006f; 
        private const float FitFactor = 0.97f;

        private const float RowColorY = 100f;
        private const float RowNameY = 60f;
        private const float RowRoomY = 20f;
        private const float RowModeY = -20f;
        private const float RowLobbyY = -60f;
        private const float ControlHeight = 30f;

        private const float SwatchStartX = -93f;
        private const float SwatchStepX = 27.1f;
        private const float SwatchSize = 18f;
        private const float SwatchRingSize = 26f;

        private const float NameFieldX = 21f;
        private const float NameFieldWidth = 246f;
        private const float ApplyButtonX = 183f;
        private const float ApplyButtonWidth = 70f;

        private const float RoomFieldX = -24f;
        private const float RoomFieldWidth = 156f;
        private const float JoinButtonX = 89f;
        private const float JoinButtonWidth = 62f;
        private const float LeaveButtonX = 171f;
        private const float LeaveButtonWidth = 94f;

        private const float StepperLeftX = -82f;
        private const float StepperRightX = 198f;
        private const float StepperButtonWidth = 40f;
        private const float ValuePillX = 58f;
        private const float ValuePillWidth = 232f;

        private const int LoadingState = 14; 
        private const int NameMaxLength = 12;
        private const int RoomMaxLength = 10;
        private const float PendingTimeout = 3.5f;
        private const float ModePendingTime = 3f;
        private const float FeedbackDuration = 4.5f;

        private const float VrProbeForward = 0.04f;
        private const float VrMinZ = -50f;        
        private const float VrMaxZ = 30f;
        private const float VrReentryCooldown = 0.35f;

        private static readonly Color OnlineColor = new Color(0.25f, 0.86f, 0.56f, 1f);
        private static readonly Color WarningColor = new Color(1f, 0.74f, 0.28f, 1f);

        public static readonly string[] SwatchNames =
        {
            "RED", "ORANGE", "YELLOW", "LIME", "GREEN", "CYAN",
            "BLUE", "PURPLE", "PINK", "WHITE", "GRAY", "BLACK"
        };

        public static readonly Color[] SwatchColors =
        {
            new Color(0.93f, 0.15f, 0.15f),
            new Color(1.00f, 0.50f, 0.10f),
            new Color(1.00f, 0.84f, 0.12f),
            new Color(0.60f, 0.88f, 0.14f),
            new Color(0.15f, 0.72f, 0.25f),
            new Color(0.10f, 0.80f, 0.86f),
            new Color(0.16f, 0.40f, 0.94f),
            new Color(0.55f, 0.26f, 0.92f),
            new Color(1.00f, 0.42f, 0.74f),
            new Color(0.96f, 0.96f, 0.96f),
            new Color(0.52f, 0.54f, 0.58f),
            new Color(0.045f, 0.045f, 0.055f),
        };

        public static readonly string[] BaseQueues = { "DEFAULT", "MINIGAMES" };
        public const string CompetitiveQueue = "COMPETITIVE";

        private enum Field { None, Name, Room }

        public enum Tone { Neutral, Success, Warning, Error }

        private enum PanelAction
        {
            None, Color, NameField, NameApply, RoomField, RoomJoin, RoomLeave,
            ModePrev, ModeNext, ModeValue, QueuePrev, QueueNext, QueueValue
        }

        private struct Hotzone
        {
            public PanelAction action;
            public float x, y, w, h; 
            public int arg;
        }

        private static QuickMonitorUI instance;

        public static QuickMonitorUI Instance
        {
            get { return instance; }
        }

        

        private GameObject canvasObject;
        private Transform anchor;
        private int builtThemeIndex = -1;
        private MenuTheme theme;
        private ThemeSprites sprites;

        private Image[] swatchRings = new Image[0];
        private Image nameFieldBg, roomFieldBg, joinBg;
        private TextMeshProUGUI nameText, roomText, joinText, gamemodeText, queueText;
        private TextMeshProUGUI onlineText, liveText, feedbackText, hintText;
        private Image onlineDot;

        private readonly List<Hotzone> hotzones = new List<Hotzone>();

        

        private int shownSwatchIndex = -2;
        private int lastOnline = -1;

        

        private Field focusedField = Field.None;
        private string nameDraft = "";
        private string roomDraft = "";
        private readonly StringBuilder typedBuffer = new StringBuilder();
        private Keyboard subscribedKeyboard;

        private bool vrLeftWasInside, vrRightWasInside;
        private float vrLeftReentryTime, vrRightReentryTime;

        

        private string pendingName;
        private float pendingNameUntil;
        private string pendingRoom;
        private float pendingRoomUntil;
        private string pendingMode;
        private float pendingModeUntil;

        

        private string feedbackMessage = "";
        private Tone feedbackTone = Tone.Neutral;
        private float feedbackUntil;

        

        public static void EnsureStarted()
        {
            if (instance != null)
                return;
            try
            {
                GameObject host = new GameObject("SolarEclipseQuickMonitor");
                DontDestroyOnLoad(host);
                host.AddComponent<QuickMonitorUI>();
            }
            catch (Exception exception)
            {
                Debug.LogError("[Solar Eclipse] Quick monitor UI failed to start: " + exception);
            }
        }

        private void Awake()
        {
            instance = this;
        }

        private void OnDisable()
        {
            UnsubscribeTyping();
            typedBuffer.Length = 0;
        }

        private void OnDestroy()
        {
            UnsubscribeTyping();
            if (canvasObject != null)
            {
                Destroy(canvasObject);
                canvasObject = null;
            }
            if (instance == this)
                instance = null;
        }

        

        private void Update()
        {
            float now = Time.unscaledTime;
            try
            {
                UpdatePending(now);

                if (anchor == null)
                    TryResolveAnchor();

                if (canvasObject == null || builtThemeIndex != Settings.currentThemeIndex)
                    RebuildPanel();

                bool panelVisible = anchor != null && canvasObject != null && anchor.gameObject.activeInHierarchy;
                if (panelVisible)
                    UpdateAnchorTransform();

                RefreshVisuals(now);

                if (panelVisible)
                    HandleInput(now);

                HandleTyping(now);
            }
            catch (Exception exception)
            {
                Debug.LogError("[Solar Eclipse] Quick monitor UI update error: " + exception);
            }
        }

        private void LateUpdate()
        {
            try
            {
                if (canvasObject == null)
                    return;
                if (anchor == null)
                    TryResolveAnchor();

                if (anchor == null || !anchor.gameObject.activeInHierarchy)
                {
                    if (canvasObject.activeSelf)
                        canvasObject.SetActive(false);
                    return;
                }

                UpdateAnchorTransform();
                if (!canvasObject.activeSelf)
                    canvasObject.SetActive(true);
            }
            catch (Exception exception)
            {
                Debug.LogError("[Solar Eclipse] Quick monitor UI layout error: " + exception);
            }
        }

        

        private bool TryResolveAnchor()
        {
            try
            {
                GorillaComputer comp = GorillaComputer.instance;
                if (comp == null)
                    return false;
                MeshRenderer screen = comp.computerScreenRenderer;
                if (screen == null)
                    return false;

                Transform screenTransform = screen.transform;
                Transform chosen = screenTransform.Find("Data");
                if (chosen == null && screenTransform.parent != null)
                    chosen = screenTransform.parent.Find("Data");
                if (chosen == null)
                    chosen = screenTransform.Find("FunctionSelect");
                if (chosen == null && screenTransform.parent != null)
                    chosen = screenTransform.parent.Find("FunctionSelect");
                if (chosen == null)
                    chosen = screenTransform;

                if (chosen != anchor)
                    anchor = chosen;
                return anchor != null;
            }
            catch (Exception exception)
            {
                Debug.LogWarning("[Solar Eclipse] Quick monitor UI could not find the computer screen: " + exception.Message);
                return false;
            }
        }

        private void UpdateAnchorTransform()
        {
            if (canvasObject == null || anchor == null)
                return;

            RectTransform anchorRect = anchor as RectTransform;
            Vector3 centerWorld = anchor.position;
            float fit = 1f;

            if (anchorRect != null)
            {
                Rect rect = anchorRect.rect;
                centerWorld = anchorRect.TransformPoint(rect.center);
                Vector3 lossy = anchorRect.lossyScale;
                float availableWidth = Mathf.Abs(rect.width * lossy.x);
                float availableHeight = Mathf.Abs(rect.height * lossy.y);
                if (availableWidth > 0.08f && availableHeight > 0.08f && availableWidth < 4f && availableHeight < 4f)
                    fit = Mathf.Min(availableWidth / (PanelWidth * ModernUI.UnitScale), availableHeight / (PanelHeight * ModernUI.UnitScale)) * FitFactor;
            }

            Transform canvasTransform = canvasObject.transform;
            canvasTransform.rotation = anchor.rotation;
            
            canvasTransform.position = centerWorld - anchor.forward * SurfaceOffset;
            canvasTransform.localScale = Vector3.one * (fit * ModernUI.UnitScale);
        }

        

        private void RebuildPanel()
        {
            if (canvasObject != null)
            {
                Destroy(canvasObject);
                canvasObject = null;
            }
            try
            {
                BuildPanel();
            }
            catch (Exception exception)
            {
                builtThemeIndex = Settings.currentThemeIndex;
                Debug.LogError("[Solar Eclipse] Quick monitor UI build error: " + exception);
            }
        }

        private void AddHotzone(PanelAction action, float centerX, float centerY, float width, float height, int arg = 0)
        {
            hotzones.Add(new Hotzone { action = action, arg = arg, x = centerX, y = centerY, w = width, h = height });
        }

        private int FindHotzone(float x, float y)
        {
            for (int i = 0; i < hotzones.Count; i++)
            {
                Hotzone zone = hotzones[i];
                if (x >= zone.x - zone.w * 0.5f && x <= zone.x + zone.w * 0.5f &&
                    y >= zone.y - zone.h * 0.5f && y <= zone.y + zone.h * 0.5f)
                    return i;
            }
            return -1;
        }

        private static string BuildPanelTitle(string accentHex)
        {
            string name = string.IsNullOrEmpty(PluginInfo.Name) ? "SOLAR ECLIPSE" : PluginInfo.Name.ToUpperInvariant();
            int space = name.IndexOf(' ');
            if (space > 0)
                return "<color=#" + accentHex + ">" + name.Substring(0, space) + "</color>" + name.Substring(space);
            return "<color=#" + accentHex + ">" + name + "</color>";
        }

        private void BuildPanel()
        {
            theme = Settings.CurrentTheme;
            sprites = ModernUI.GetSprites(theme);
            builtThemeIndex = Settings.currentThemeIndex;
            shownSwatchIndex = -2;
            lastOnline = -1;
            hotzones.Clear();
            swatchRings = new Image[SwatchColors.Length];

            Color accent = theme.Accent;
            string accentHex = ColorUtility.ToHtmlStringRGB(accent);
            Color panelSpot = Color.Lerp(theme.PanelTop, theme.PanelBottom, 0.16f);
            Color lineColor = ModernUI.Alpha(theme.TextPrimary, theme.Light ? 0.12f : 0.08f);
            Color swatchEdge = theme.Light ? new Color(0f, 0f, 0f, 0.20f) : new Color(1f, 1f, 1f, 0.22f);

            canvasObject = new GameObject("QuickPanelCanvas", typeof(RectTransform));
            canvasObject.transform.SetParent(transform, false);

            Canvas canvas = canvasObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;
            canvas.sortingOrder = 5;

            CanvasScaler scaler = canvasObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize;
            scaler.scaleFactor = 1f;
            scaler.dynamicPixelsPerUnit = 1f;
            scaler.referencePixelsPerUnit = 100f;

            RectTransform canvasRect = canvasObject.GetComponent<RectTransform>();
            canvasRect.anchorMin = canvasRect.anchorMax = new Vector2(0.5f, 0.5f);
            canvasRect.pivot = new Vector2(0.5f, 0.5f);
            canvasRect.anchoredPosition = Vector2.zero;
            canvasRect.sizeDelta = new Vector2(PanelWidth, PanelHeight);

            Transform root = canvasObject.transform;

            
            ModernUI.CreateImage(root, "DropShadow", ModernUI.ShadowSprite, theme.Shadow, 0f, -4f, PanelWidth + 24f, PanelHeight + 24f, true);
            ModernUI.CreateImage(root, "AmbientGlow", ModernUI.ShadowSprite, theme.Glow, 0f, 0f, PanelWidth + 14f, PanelHeight + 14f, true);
            ModernUI.CreateImage(root, "Panel", sprites.Panel, Color.white, 0f, 0f, PanelWidth, PanelHeight, true);

            
            ModernUI.CreateImage(root, "LogoGlow", ModernUI.CircleSprite, ModernUI.Alpha(accent, 0.18f), -200f, 142f, 26f, 26f, false);
            ModernUI.CreateImage(root, "LogoDisc", ModernUI.CircleSprite, accent, -200f, 142f, 16f, 16f, false);
            ModernUI.CreateImage(root, "LogoCut", ModernUI.CircleSprite, panelSpot, -198.3f, 143.6f, 13.5f, 13.5f, false);

            TextMeshProUGUI title = ModernUI.CreateText(root, "Title", BuildPanelTitle(accentHex),
                -102f, 142f, 164f, 22f, 15f, theme.TextPrimary, TextAlignmentOptions.Left, true);
            title.characterSpacing = 5f;
            title.enableAutoSizing = true;
            title.fontSizeMin = 9f;
            title.fontSizeMax = 15f;
            title.overflowMode = TextOverflowModes.Ellipsis;

            ModernUI.CreateImage(root, "OnlinePill", sprites.Pill, Color.white, 172f, 142f, 88f, 24f, true);
            onlineDot = ModernUI.CreateImage(root, "OnlineDot", ModernUI.CircleSprite, theme.TextMuted, 144f, 142f, 6f, 6f, false);
            onlineText = ModernUI.CreateText(root, "OnlineText", "ONLINE", 180f, 142f, 60f, 20f, 8.8f, theme.TextMuted, TextAlignmentOptions.Center, true);
            onlineText.characterSpacing = 4f;

            
            ModernUI.CreateImage(root, "DividerTop", null, lineColor, 0f, 122f, 436f, 1f, false);
            ModernUI.CreateImage(root, "DividerTopAccent", null, accent, -200f, 122f, 36f, 2f, false);

            
            CreateRowLabel(root, "COLOR", RowColorY);
            CreateRowLabel(root, "NAME", RowNameY);
            CreateRowLabel(root, "ROOM", RowRoomY);
            CreateRowLabel(root, "GAMEMODE", RowModeY);
            CreateRowLabel(root, "LOBBY", RowLobbyY);

            
            for (int i = 0; i < SwatchColors.Length; i++)
            {
                float x = SwatchStartX + i * SwatchStepX;
                Image ring = ModernUI.CreateImage(root, "SwatchRing_" + SwatchNames[i], ModernUI.CircleSprite, accent, x, RowColorY, SwatchRingSize, SwatchRingSize, false);
                ring.enabled = false;
                swatchRings[i] = ring;
                ModernUI.CreateImage(root, "SwatchEdge_" + SwatchNames[i], ModernUI.CircleSprite, swatchEdge, x, RowColorY, SwatchSize + 3f, SwatchSize + 3f, false);
                ModernUI.CreateImage(root, "Swatch_" + SwatchNames[i], ModernUI.CircleSprite, SwatchColors[i], x, RowColorY, SwatchSize, SwatchSize, false);
                AddHotzone(PanelAction.Color, x, RowColorY, 26f, 32f, i);
            }

            
            nameFieldBg = ModernUI.CreateImage(root, "NameFieldBg", sprites.Surface, Color.white, NameFieldX, RowNameY, NameFieldWidth, ControlHeight, true);
            nameText = ModernUI.CreateText(root, "NameText", "", NameFieldX, RowNameY, NameFieldWidth - 20f, 26f, 13f, theme.TextPrimary, TextAlignmentOptions.Left, true);
            nameText.characterSpacing = 1.5f;
            nameText.enableAutoSizing = true;
            nameText.fontSizeMin = 8.5f;
            nameText.fontSizeMax = 13f;
            nameText.overflowMode = TextOverflowModes.Ellipsis;

            ModernUI.CreateImage(root, "NameApplyBg", sprites.Active, Color.white, ApplyButtonX, RowNameY, ApplyButtonWidth, ControlHeight, true);
            TextMeshProUGUI applyText = ModernUI.CreateText(root, "NameApplyText", "APPLY", ApplyButtonX, RowNameY, ApplyButtonWidth, ControlHeight, 9.2f, theme.TextOnAccent, TextAlignmentOptions.Center, true);
            applyText.characterSpacing = 5f;

            AddHotzone(PanelAction.NameField, NameFieldX, RowNameY, NameFieldWidth, 32f);
            AddHotzone(PanelAction.NameApply, ApplyButtonX, RowNameY, ApplyButtonWidth, 32f);

            
            roomFieldBg = ModernUI.CreateImage(root, "RoomFieldBg", sprites.Surface, Color.white, RoomFieldX, RowRoomY, RoomFieldWidth, ControlHeight, true);
            roomText = ModernUI.CreateText(root, "RoomText", "", RoomFieldX, RowRoomY, RoomFieldWidth - 20f, 26f, 13f, theme.TextPrimary, TextAlignmentOptions.Left, true);
            roomText.characterSpacing = 1.5f;
            roomText.enableAutoSizing = true;
            roomText.fontSizeMin = 8.5f;
            roomText.fontSizeMax = 13f;
            roomText.overflowMode = TextOverflowModes.Ellipsis;

            joinBg = ModernUI.CreateImage(root, "RoomJoinBg", sprites.Active, Color.white, JoinButtonX, RowRoomY, JoinButtonWidth, ControlHeight, true);
            joinText = ModernUI.CreateText(root, "RoomJoinText", "JOIN", JoinButtonX, RowRoomY, JoinButtonWidth, ControlHeight, 9.2f, theme.TextOnAccent, TextAlignmentOptions.Center, true);
            joinText.characterSpacing = 4f;

            ModernUI.CreateImage(root, "RoomLeaveBg", sprites.Danger, Color.white, LeaveButtonX, RowRoomY, LeaveButtonWidth, ControlHeight, true);
            TextMeshProUGUI leaveText = ModernUI.CreateText(root, "RoomLeaveText", "LEAVE", LeaveButtonX, RowRoomY, LeaveButtonWidth, ControlHeight, 9.2f, theme.Danger, TextAlignmentOptions.Center, true);
            leaveText.characterSpacing = 4f;

            AddHotzone(PanelAction.RoomField, RoomFieldX, RowRoomY, RoomFieldWidth, 32f);
            AddHotzone(PanelAction.RoomJoin, JoinButtonX, RowRoomY, JoinButtonWidth, 32f);
            AddHotzone(PanelAction.RoomLeave, LeaveButtonX, RowRoomY, LeaveButtonWidth, 32f);

            
            gamemodeText = CreateStepper(root, "Mode", RowModeY, PanelAction.ModePrev, PanelAction.ModeValue, PanelAction.ModeNext);
            queueText = CreateStepper(root, "Queue", RowLobbyY, PanelAction.QueuePrev, PanelAction.QueueValue, PanelAction.QueueNext);

            
            ModernUI.CreateImage(root, "DividerBottom", null, lineColor, 0f, -86f, 436f, 1f, false);
            ModernUI.CreateImage(root, "DividerBottomAccent", null, accent, -200f, -86f, 36f, 2f, false);

            
            ModernUI.CreateImage(root, "StatusPill", sprites.SurfaceSmall, Color.white, 0f, -108f, 436f, 26f, true);
            liveText = ModernUI.CreateText(root, "LiveText", "", -64f, -108f, 280f, 20f, 8.8f, theme.TextMuted, TextAlignmentOptions.Left, true);
            liveText.characterSpacing = 4f;
            liveText.enableAutoSizing = true;
            liveText.fontSizeMin = 6.6f;
            liveText.fontSizeMax = 8.8f;
            liveText.overflowMode = TextOverflowModes.Ellipsis;

            feedbackText = ModernUI.CreateText(root, "FeedbackText", "", 142f, -108f, 132f, 20f, 9.2f, theme.TextMuted, TextAlignmentOptions.Right, true);
            feedbackText.characterSpacing = 3.5f;
            feedbackText.enableAutoSizing = true;
            feedbackText.fontSizeMin = 6.6f;
            feedbackText.fontSizeMax = 9.2f;
            feedbackText.overflowMode = TextOverflowModes.Ellipsis;

            
            hintText = ModernUI.CreateText(root, "HintText", "", 0f, -141f, 436f, 12f, 8.2f, theme.TextMuted, TextAlignmentOptions.Center, false);
            hintText.characterSpacing = 4.5f;
            hintText.enableAutoSizing = true;
            hintText.fontSizeMin = 6f;
            hintText.fontSizeMax = 8.2f;

            
            canvasObject.SetActive(false);
        }

        private void CreateRowLabel(Transform root, string text, float y)
        {
            TextMeshProUGUI label = ModernUI.CreateText(root, "Label_" + text, text, -166f, y, 100f, 24f, 10.2f, theme.TextMuted, TextAlignmentOptions.Left, true);
            label.characterSpacing = 7f;
            label.enableAutoSizing = true;
            label.fontSizeMin = 7f;
            label.fontSizeMax = 10.2f;
        }

        private TextMeshProUGUI CreateStepper(Transform root, string id, float y, PanelAction prevAction, PanelAction valueAction, PanelAction nextAction)
        {
            ModernUI.CreateImage(root, id + "_PrevBg", sprites.SurfaceSmall, Color.white, StepperLeftX, y, StepperButtonWidth, ControlHeight, true);
            ModernUI.CreateText(root, id + "_PrevGlyph", "‹", StepperLeftX, y + 0.5f, StepperButtonWidth, ControlHeight, 18f, theme.TextPrimary, TextAlignmentOptions.Center, true);

            ModernUI.CreateImage(root, id + "_ValueBg", sprites.Surface, Color.white, ValuePillX, y, ValuePillWidth, ControlHeight, true);
            TextMeshProUGUI value = ModernUI.CreateText(root, id + "_Value", "", ValuePillX, y, ValuePillWidth - 16f, 26f, 11.4f, theme.TextPrimary, TextAlignmentOptions.Center, true);
            value.characterSpacing = 3f;
            value.enableAutoSizing = true;
            value.fontSizeMin = 7.2f;
            value.fontSizeMax = 11.4f;
            value.overflowMode = TextOverflowModes.Ellipsis;

            ModernUI.CreateImage(root, id + "_NextBg", sprites.SurfaceSmall, Color.white, StepperRightX, y, StepperButtonWidth, ControlHeight, true);
            ModernUI.CreateText(root, id + "_NextGlyph", "›", StepperRightX, y + 0.5f, StepperButtonWidth, ControlHeight, 18f, theme.TextPrimary, TextAlignmentOptions.Center, true);

            AddHotzone(prevAction, StepperLeftX, y, StepperButtonWidth + 2f, 32f);
            AddHotzone(valueAction, ValuePillX, y, ValuePillWidth, 32f);
            AddHotzone(nextAction, StepperRightX, y, StepperButtonWidth + 2f, 32f);
            return value;
        }

        

        private static void SetText(TextMeshProUGUI label, string value, Color color)
        {
            if (label == null)
                return;
            if (label.text != value)
                label.text = value;
            if (label.color != color)
                label.color = color;
        }

        private Color FeedbackColor(Tone tone)
        {
            switch (tone)
            {
                case Tone.Success: return theme != null ? theme.Accent : Color.white;
                case Tone.Warning: return WarningColor;
                case Tone.Error: return theme != null ? theme.Danger : Color.red;
                default: return theme != null ? theme.TextPrimary : Color.white;
            }
        }

        public void ShowFeedback(string message, Tone tone)
        {
            feedbackMessage = message ?? "";
            feedbackTone = tone;
            feedbackUntil = Time.unscaledTime + FeedbackDuration;
        }

        private static int GetActiveSwatch(GorillaComputer comp)
        {
            if (comp == null)
                return -1;
            float r = comp.redValue, g = comp.greenValue, b = comp.blueValue;
            for (int i = 0; i < SwatchColors.Length; i++)
            {
                Color c = SwatchColors[i];
                if (Mathf.Abs(c.r - r) <= 0.075f && Mathf.Abs(c.g - g) <= 0.075f && Mathf.Abs(c.b - b) <= 0.075f)
                    return i;
            }
            return -1;
        }

        private string GetDisplayedGameMode(GorillaComputer comp)
        {
            if (pendingMode != null && Time.unscaledTime < pendingModeUntil)
                return pendingMode;
            string actual = "";
            if (comp != null && comp.currentGameMode != null)
                actual = comp.currentGameMode.Value ?? "";
            if (string.IsNullOrEmpty(actual))
                actual = PlayerPrefs.GetString("currentGameModePostSI", "");
            return actual;
        }

        private static string GetStoredGameMode(GorillaComputer comp)
        {
            string actual = "";
            if (comp != null && comp.currentGameMode != null)
                actual = comp.currentGameMode.Value ?? "";
            if (string.IsNullOrEmpty(actual))
                actual = PlayerPrefs.GetString("currentGameModePostSI", "");
            return actual;
        }

        private static string PrettifyQueue(string queue)
        {
            if (string.IsNullOrEmpty(queue))
                return "DEFAULT";
            return queue.ToUpperInvariant();
        }

        private static string PrettifyGameMode(string mode)
        {
            if (string.IsNullOrEmpty(mode))
                return "NONE";
            switch (mode)
            {
                case "SuperInfect": return "SUPER INFECTION";
                case "SuperCasual": return "SUPER CASUAL";
                case "InfectionCompetitive": return "COMPETITIVE";
                case "FreezeTag": return "FREEZE TAG";
                case "HuntDown": return "HUNT DOWN";
                case "PropHunt": return "PROP HUNT";
            }
            StringBuilder builder = new StringBuilder(mode.Length + 4);
            for (int i = 0; i < mode.Length; i++)
            {
                char c = mode[i];
                if (i > 0 && char.IsUpper(c) && !char.IsUpper(mode[i - 1]))
                    builder.Append(' ');
                builder.Append(char.ToUpperInvariant(c));
            }
            return builder.ToString();
        }

        private void RefreshVisuals(float now)
        {
            if (canvasObject == null || theme == null || sprites == null)
                return;

            GorillaComputer comp = GorillaComputer.instance;
            NetworkSystem net = NetworkSystem.Instance;

            
            int online = net != null && net.IsOnline ? 1 : 0;
            if (online != lastOnline)
            {
                lastOnline = online;
                if (onlineDot != null)
                    onlineDot.color = online == 1 ? OnlineColor : theme.Danger;
                SetText(onlineText, online == 1 ? "ONLINE" : "OFFLINE", online == 1 ? theme.TextPrimary : theme.TextMuted);
            }

            
            int activeSwatch = GetActiveSwatch(comp);
            if (activeSwatch != shownSwatchIndex)
            {
                shownSwatchIndex = activeSwatch;
                for (int i = 0; i < swatchRings.Length; i++)
                {
                    if (swatchRings[i] != null)
                        swatchRings[i].enabled = i == activeSwatch;
                }
            }

            
            string caret = (now % 1f) < 0.6f ? "|" : "";

            
            string liveName = "";
            if (comp != null)
            {
                if (!string.IsNullOrEmpty(comp.currentName))
                    liveName = comp.currentName;
                else if (!string.IsNullOrEmpty(comp.savedName))
                    liveName = comp.savedName;
            }
            if (liveName.Length == 0)
                liveName = PlayerPrefs.GetString("playerName", "");

            bool nameFocused = focusedField == Field.Name;
            Sprite nameSprite = nameFocused ? sprites.Active : sprites.Surface;
            if (nameFieldBg != null && nameFieldBg.sprite != nameSprite)
                nameFieldBg.sprite = nameSprite;

            string shownName;
            Color nameColor;
            if (nameFocused)
            {
                if (nameDraft.Length > 0)
                {
                    shownName = nameDraft + caret;
                    nameColor = theme.TextOnAccent;
                }
                else
                {
                    shownName = "ENTER NAME" + caret;
                    nameColor = ModernUI.Alpha(theme.TextOnAccent, 0.60f);
                }
            }
            else if (nameDraft.Length > 0)
            {
                shownName = nameDraft;
                nameColor = theme.TextPrimary;
            }
            else if (liveName.Length > 0)
            {
                shownName = liveName.ToUpperInvariant();
                nameColor = theme.TextPrimary;
            }
            else
            {
                shownName = "ENTER NAME";
                nameColor = theme.TextMuted;
            }
            SetText(nameText, shownName, nameColor);

            
            string liveRoom = net != null && net.InRoom ? (net.RoomName ?? "") : "";
            bool roomFocused = focusedField == Field.Room;
            Sprite roomSprite = roomFocused ? sprites.Active : sprites.Surface;
            if (roomFieldBg != null && roomFieldBg.sprite != roomSprite)
                roomFieldBg.sprite = roomSprite;

            string shownRoom;
            Color roomColor;
            if (roomFocused)
            {
                if (roomDraft.Length > 0)
                {
                    shownRoom = roomDraft + caret;
                    roomColor = theme.TextOnAccent;
                }
                else
                {
                    shownRoom = "ENTER CODE" + caret;
                    roomColor = ModernUI.Alpha(theme.TextOnAccent, 0.60f);
                }
            }
            else if (roomDraft.Length > 0)
            {
                shownRoom = roomDraft;
                roomColor = theme.TextPrimary;
            }
            else if (liveRoom.Length > 0)
            {
                shownRoom = liveRoom.ToUpperInvariant();
                roomColor = theme.TextPrimary;
            }
            else
            {
                shownRoom = "ENTER CODE";
                roomColor = theme.TextMuted;
            }
            SetText(roomText, shownRoom, roomColor);

            
            bool canJoin = roomDraft.Length > 0;
            if (joinBg != null)
            {
                Color target = canJoin ? Color.white : new Color(1f, 1f, 1f, 0.42f);
                if (joinBg.color != target)
                    joinBg.color = target;
            }
            if (joinText != null)
            {
                Color target = canJoin ? theme.TextOnAccent : ModernUI.Alpha(theme.TextOnAccent, 0.65f);
                if (joinText.color != target)
                    joinText.color = target;
            }

            
            string modeKey = GetDisplayedGameMode(comp);
            SetText(gamemodeText, string.IsNullOrEmpty(modeKey) ? "NONE" : PrettifyGameMode(modeKey), theme.TextPrimary);

            string queueName = comp != null && !string.IsNullOrEmpty(comp.currentQueue) ? comp.currentQueue : "DEFAULT";
            SetText(queueText, PrettifyQueue(queueName), theme.TextPrimary);

            
            string live;
            if (net == null)
                live = "CONNECTING ...";
            else if (net.InRoom)
                live = "IN ROOM  ·  " + (net.RoomName ?? "").ToUpperInvariant() + "  ·  " + net.RoomPlayerCount + " PLAYERS";
            else if (net.IsOnline)
                live = "ONLINE  ·  NOT IN A ROOM";
            else
                live = "OFFLINE  ·  NOT IN A ROOM";
            SetText(liveText, live, theme.TextMuted);

            
            if (now < feedbackUntil && !string.IsNullOrEmpty(feedbackMessage))
                SetText(feedbackText, feedbackMessage, FeedbackColor(feedbackTone));
            else
                SetText(feedbackText, theme.Name.ToUpperInvariant(), theme.TextMuted);

            
            bool editing = focusedField != Field.None;
            SetText(hintText,
                editing ? "ENTER = APPLY  ·  ESC = CANCEL  ·  A-Z 0-9 ONLY" : "CLICK OR TAP CONTROLS  ·  TYPE TO EDIT NAME / ROOM",
                editing ? theme.Accent : theme.TextMuted);
        }

        

        private void Trigger(Hotzone zone)
        {
            try
            {
                switch (zone.action)
                {
                    case PanelAction.Color: ApplyColor(zone.arg); break;
                    case PanelAction.NameField: FocusField(Field.Name); break;
                    case PanelAction.NameApply: HandleApplyButton(); break;
                    case PanelAction.RoomField: FocusField(Field.Room); break;
                    case PanelAction.RoomJoin: HandleJoinButton(); break;
                    case PanelAction.RoomLeave: LeaveRoom(); break;
                    case PanelAction.ModePrev: CycleGameMode(-1); break;
                    case PanelAction.ModeNext:
                    case PanelAction.ModeValue: CycleGameMode(1); break;
                    case PanelAction.QueuePrev: CycleQueue(-1); break;
                    case PanelAction.QueueNext:
                    case PanelAction.QueueValue: CycleQueue(1); break;
                }
            }
            catch (Exception exception)
            {
                Debug.LogError("[Solar Eclipse] Quick monitor action error: " + exception);
            }
        }

        public void ApplyColor(int index)
        {
            if (index < 0 || index >= SwatchColors.Length)
                return;
            GorillaComputer comp = GorillaComputer.instance;
            if (comp == null)
            {
                ShowFeedback("COMPUTER NOT READY", Tone.Error);
                return;
            }
            try
            {
                
                Color color = SwatchColors[index];
                comp.UpdateColor(color.r, color.g, color.b);
                PlayerPrefs.SetFloat("redValue", comp.redValue);
                PlayerPrefs.SetFloat("greenValue", comp.greenValue);
                PlayerPrefs.SetFloat("blueValue", comp.blueValue);
                if (GorillaTagger.Instance != null)
                    GorillaTagger.Instance.UpdateColor(comp.redValue, comp.greenValue, comp.blueValue);
                PlayerPrefs.Save();

                NetworkSystem net = NetworkSystem.Instance;
                if (net != null && net.InRoom && GorillaTagger.Instance != null && GorillaTagger.Instance.myVRRig != null)
                    GorillaTagger.Instance.myVRRig.SendRPC("RPC_InitializeNoobMaterial", RpcTarget.All, comp.redValue, comp.greenValue, comp.blueValue);

                ShowFeedback("COLOR  ·  " + SwatchNames[index], Tone.Success);
            }
            catch (Exception exception)
            {
                Debug.LogWarning("[Solar Eclipse] Quick color change failed: " + exception.Message);
                ShowFeedback("COLOR CHANGE FAILED", Tone.Error);
            }
        }

        public void HandleApplyButton()
        {
            string value = nameDraft;
            if (value.Length == 0)
            {
                FocusField(Field.Name);
                return;
            }
            if (focusedField == Field.Name)
                UnfocusField();
            BeginNameChange(value);
        }

        public void HandleJoinButton()
        {
            string value = roomDraft;
            if (value.Length == 0)
            {
                FocusField(Field.Room);
                return;
            }
            if (focusedField == Field.Room)
                UnfocusField();
            BeginRoomJoin(value);
        }

        public void BeginNameChange(string name)
        {
            GorillaComputer comp = GorillaComputer.instance;
            if (comp == null)
            {
                ShowFeedback("COMPUTER NOT READY", Tone.Error);
                return;
            }
            if (pendingName != null)
            {
                ShowFeedback("NAME CHECK IN PROGRESS", Tone.Warning);
                return;
            }
            if (name == comp.savedName && name == comp.currentName)
            {
                if (nameDraft == name)
                    nameDraft = "";
                ShowFeedback("NAME UNCHANGED", Tone.Neutral);
                return;
            }
            try
            {
                
                comp.currentName = name;
                comp.CheckAutoBanListForPlayerName(name);
                pendingName = name;
                pendingNameUntil = Time.unscaledTime + PendingTimeout;
                ShowFeedback("CHECKING NAME ...", Tone.Neutral);
            }
            catch (Exception exception)
            {
                Debug.LogWarning("[Solar Eclipse] Quick name check failed, applying locally: " + exception.Message);
                try
                {
                    if ((int)comp.currentState == LoadingState)
                        comp.PopState();
                }
                catch { }
                LocalApplyName(name);
                if (nameDraft == name)
                    nameDraft = "";
                ShowFeedback("NAME SET (LOCAL)", Tone.Warning);
            }
        }

        private static void LocalApplyName(string name)
        {
            GorillaComputer comp = GorillaComputer.instance;
            if (comp != null)
            {
                comp.currentName = name;
                comp.savedName = name;
                try { comp.SetLocalNameTagText(name); } catch { }
            }
            PlayerPrefs.SetString("playerName", name);
            try
            {
                if (NetworkSystem.Instance != null)
                    NetworkSystem.Instance.SetMyNickName(name);
            }
            catch { }
            try { CustomMapsTerminal.RequestDriverNickNameRefresh(); } catch { }
            try
            {
                if (comp != null && NetworkSystem.Instance != null && NetworkSystem.Instance.InRoom &&
                    GorillaTagger.Instance != null && GorillaTagger.Instance.myVRRig != null)
                    GorillaTagger.Instance.myVRRig.SendRPC("RPC_InitializeNoobMaterial", RpcTarget.All, comp.redValue, comp.greenValue, comp.blueValue);
            }
            catch { }
            PlayerPrefs.Save();
        }

        public void BeginRoomJoin(string code)
        {
            GorillaComputer comp = GorillaComputer.instance;
            if (comp == null)
            {
                ShowFeedback("COMPUTER NOT READY", Tone.Error);
                return;
            }
            if (pendingRoom != null)
            {
                ShowFeedback("JOIN IN PROGRESS", Tone.Warning);
                return;
            }
            NetworkSystem net = NetworkSystem.Instance;
            if (net != null && net.InRoom && string.Equals((net.RoomName ?? "").ToUpperInvariant(), code, StringComparison.OrdinalIgnoreCase))
            {
                if (roomDraft == code)
                    roomDraft = "";
                ShowFeedback("ALREADY IN ROOM", Tone.Neutral);
                return;
            }
            try
            {
                
                comp.roomToJoin = code;
                comp.CheckAutoBanListForRoomName(code);
                pendingRoom = code;
                pendingRoomUntil = Time.unscaledTime + PendingTimeout;
                ShowFeedback("CHECKING ROOM ...", Tone.Neutral);
            }
            catch (Exception exception)
            {
                Debug.LogWarning("[Solar Eclipse] Quick room check failed, joining directly: " + exception.Message);
                try
                {
                    if ((int)comp.currentState == LoadingState)
                        comp.PopState();
                }
                catch { }
                try
                {
                    JoinRoomDirect(comp, code);
                }
                catch (Exception joinException)
                {
                    Debug.LogWarning("[Solar Eclipse] Quick direct room join failed: " + joinException.Message);
                    ShowFeedback("JOIN FAILED", Tone.Error);
                    return;
                }
                if (roomDraft == code)
                    roomDraft = "";
                ShowFeedback("JOINING  ·  " + code, Tone.Success);
            }
        }

        private static void JoinRoomDirect(GorillaComputer comp, string code)
        {
            PhotonNetworkController controller = comp != null && comp.networkController != null ? comp.networkController : PhotonNetworkController.Instance;
            if (controller == null)
                throw new InvalidOperationException("PhotonNetworkController is not available");
            controller.AttemptToJoinSpecificRoom(code, JoinType.Solo);
        }

        public void LeaveRoom()
        {
            try
            {
                FriendshipGroupDetection party = FriendshipGroupDetection.Instance;
                bool inParty = party != null && party.IsInParty;
                NetworkSystem net = NetworkSystem.Instance;
                bool inRoom = net != null && net.InRoom;
                if (!inParty && !inRoom)
                {
                    ShowFeedback("NOT IN A ROOM", Tone.Neutral);
                    return;
                }
                if (inParty)
                    party.LeaveParty();
                if (inRoom)
                    net.ReturnToSinglePlayer();
                ShowFeedback(inRoom ? "LEAVING ROOM" : "LEAVING PARTY", Tone.Neutral);
            }
            catch (Exception exception)
            {
                Debug.LogWarning("[Solar Eclipse] Quick leave room failed: " + exception.Message);
                ShowFeedback("LEAVE FAILED", Tone.Error);
            }
        }

        public void CycleGameMode(int direction)
        {
            GorillaComputer comp = GorillaComputer.instance;
            if (comp == null)
            {
                ShowFeedback("COMPUTER NOT READY", Tone.Error);
                return;
            }
            List<string> modes = GorillaGameModes.GameMode.gameModeNames;
            if (modes == null || modes.Count == 0)
            {
                ShowFeedback("GAME MODES UNAVAILABLE", Tone.Error);
                return;
            }

            string current = GetStoredGameMode(comp);
            int index = modes.IndexOf(current);
            if (index < 0)
            {
                index = 0;
            }
            else
            {
                int count = modes.Count;
                index = ((index + direction) % count + count) % count;
            }

            string next = modes[index];
            if (string.IsNullOrEmpty(next))
                return;

            try
            {
                
                comp.OnModeSelectButtonPress(next, comp.leftHanded);
                try { GameModePages.SetSelectedGameModeShared(next); } catch { }
                pendingMode = next;
                pendingModeUntil = Time.unscaledTime + ModePendingTime;
                ShowFeedback("GAMEMODE  ·  " + PrettifyGameMode(next), Tone.Success);
            }
            catch (Exception exception)
            {
                Debug.LogWarning("[Solar Eclipse] Quick gamemode change failed: " + exception.Message);
                ShowFeedback("GAMEMODE FAILED", Tone.Error);
            }
        }

        public void CycleQueue(int direction)
        {
            GorillaComputer comp = GorillaComputer.instance;
            if (comp == null)
            {
                ShowFeedback("COMPUTER NOT READY", Tone.Error);
                return;
            }

            List<string> queues = new List<string>(BaseQueues.Length + 1);
            for (int i = 0; i < BaseQueues.Length; i++)
                queues.Add(BaseQueues[i]);
            if (comp.allowedInCompetitive)
                queues.Add(CompetitiveQueue);

            string current = string.IsNullOrEmpty(comp.currentQueue) ? "DEFAULT" : comp.currentQueue;
            int index = -1;
            for (int i = 0; i < queues.Count; i++)
            {
                if (string.Equals(queues[i], current, StringComparison.OrdinalIgnoreCase))
                {
                    index = i;
                    break;
                }
            }
            if (index < 0)
            {
                index = 0;
            }
            else
            {
                int count = queues.Count;
                index = ((index + direction) % count + count) % count;
            }

            string next = queues[index];
            try
            {
                
                comp.JoinQueue(next, false);
                ShowFeedback("LOBBY  ·  " + PrettifyQueue(next), Tone.Success);
            }
            catch (Exception exception)
            {
                Debug.LogWarning("[Solar Eclipse] Quick lobby change failed: " + exception.Message);
                ShowFeedback("LOBBY CHANGE FAILED", Tone.Error);
            }
        }

        

        private void UpdatePending(float now)
        {
            GorillaComputer comp = GorillaComputer.instance;

            if (pendingName != null)
            {
                string attempt = pendingName;
                if (comp == null)
                {
                    pendingName = null;
                }
                else
                {
                    bool loading = (int)comp.currentState == LoadingState;
                    if (comp.savedName == attempt && comp.currentName == attempt)
                    {
                        pendingName = null;
                        if (nameDraft == attempt)
                            nameDraft = "";
                        ShowFeedback("NAME SET  ·  " + attempt, Tone.Success);
                    }
                    else if (comp.currentName != attempt)
                    {
                        
                        pendingName = null;
                        ShowFeedback("NAME REJECTED", Tone.Error);
                    }
                    else if (!loading)
                    {
                        
                        pendingName = null;
                        LocalApplyName(attempt);
                        if (nameDraft == attempt)
                            nameDraft = "";
                        ShowFeedback("NAME SET (LOCAL)", Tone.Warning);
                    }
                    else if (now > pendingNameUntil)
                    {
                        pendingName = null;
                        try
                        {
                            if ((int)comp.currentState == LoadingState)
                                comp.PopState();
                        }
                        catch { }
                        LocalApplyName(attempt);
                        if (nameDraft == attempt)
                            nameDraft = "";
                        ShowFeedback("NAME SET (LOCAL)", Tone.Warning);
                    }
                }
            }

            if (pendingRoom != null)
            {
                string attempt = pendingRoom;
                if (comp == null)
                {
                    pendingRoom = null;
                }
                else
                {
                    bool loading = (int)comp.currentState == LoadingState;
                    if (comp.roomToJoin != attempt)
                    {
                        
                        pendingRoom = null;
                        ShowFeedback("ROOM REJECTED", Tone.Error);
                    }
                    else if (!loading)
                    {
                        
                        pendingRoom = null;
                        if (roomDraft == attempt)
                            roomDraft = "";
                        ShowFeedback("JOINING  ·  " + attempt, Tone.Success);
                    }
                    else if (now > pendingRoomUntil)
                    {
                        pendingRoom = null;
                        try
                        {
                            if ((int)comp.currentState == LoadingState)
                                comp.PopState();
                        }
                        catch { }
                        try
                        {
                            JoinRoomDirect(comp, attempt);
                            if (roomDraft == attempt)
                                roomDraft = "";
                            ShowFeedback("JOINING  ·  " + attempt, Tone.Success);
                        }
                        catch (Exception exception)
                        {
                            Debug.LogWarning("[Solar Eclipse] Quick room join fallback failed: " + exception.Message);
                            ShowFeedback("JOIN FAILED", Tone.Error);
                        }
                    }
                }
            }

            if (pendingMode != null)
            {
                string actual = GetStoredGameMode(comp);
                if (actual == pendingMode || now >= pendingModeUntil)
                    pendingMode = null;
            }
        }

        

        private void HandleInput(float now)
        {
            if (canvasObject == null || anchor == null)
                return;
            HandleDesktopInput();
            HandleVrInput(now);
        }

        private static Camera GetDesktopCamera()
        {
            Camera cam = Camera.main;
            if (cam != null && cam.isActiveAndEnabled)
                return cam;

            Camera[] cameras = Camera.allCameras;
            Camera best = null;
            for (int i = 0; i < cameras.Length; i++)
            {
                Camera candidate = cameras[i];
                if (candidate == null || !candidate.isActiveAndEnabled)
                    continue;
                if (best == null || candidate.depth > best.depth)
                    best = candidate;
            }
            return best;
        }

        private void HandleDesktopInput()
        {
            Mouse mouse = Mouse.current;
            if (mouse == null || !mouse.leftButton.wasPressedThisFrame)
                return;
            Camera cam = GetDesktopCamera();
            if (cam == null)
                return;

            Ray ray = cam.ScreenPointToRay(mouse.position.ReadValue());
            Transform canvasTransform = canvasObject.transform;
            Vector3 origin = canvasTransform.InverseTransformPoint(ray.origin);
            Vector3 direction = canvasTransform.InverseTransformDirection(ray.direction);

            int index = -1;
            
            if (origin.z < -1f && direction.z > 1e-5f)
            {
                float distance = -origin.z / direction.z;
                float localX = origin.x + direction.x * distance;
                float localY = origin.y + direction.y * distance;
                index = FindHotzone(localX, localY);
            }

            if (index >= 0)
                Trigger(hotzones[index]);
            else if (focusedField != Field.None)
                UnfocusField();
        }

        private void HandleVrInput(float now)
        {
            GorillaTagger tagger = GorillaTagger.Instance;
            if (tagger == null)
                return;
            HandleVrHand(tagger.leftHandTriggerCollider, tagger.leftHandTransform, ref vrLeftWasInside, ref vrLeftReentryTime, now);
            HandleVrHand(tagger.rightHandTriggerCollider, tagger.rightHandTransform, ref vrRightWasInside, ref vrRightReentryTime, now);
        }

        private void HandleVrHand(GameObject triggerCollider, Transform handTransform, ref bool wasInside, ref float reentryTime, float now)
        {
            if (triggerCollider == null || handTransform == null || canvasObject == null)
            {
                wasInside = false;
                return;
            }

            
            Vector3 probeWorld = triggerCollider.transform.position + handTransform.forward * VrProbeForward;
            Vector3 local = canvasObject.transform.InverseTransformPoint(probeWorld);

            int index = -1;
            if (local.z >= VrMinZ && local.z <= VrMaxZ)
                index = FindHotzone(local.x, local.y);

            bool inside = index >= 0;
            if (inside && !wasInside && now >= reentryTime)
            {
                Trigger(hotzones[index]);
                reentryTime = now + VrReentryCooldown;
            }
            wasInside = inside;
        }

        

        private void FocusField(Field field)
        {
            if (focusedField == field)
                return;
            if (focusedField != Field.None)
            {
                UnfocusField();
            }
            focusedField = field;
            typedBuffer.Length = 0;
            SubscribeTyping();
        }

        private void UnfocusField()
        {
            focusedField = Field.None;
            typedBuffer.Length = 0;
            UnsubscribeTyping();
        }

        private void SubscribeTyping()
        {
            Keyboard keyboard = Keyboard.current;
            if (subscribedKeyboard == keyboard)
                return;
            UnsubscribeTyping();
            if (keyboard != null)
            {
                subscribedKeyboard = keyboard;
                keyboard.onTextInput += OnTextInput;
            }
        }

        private void UnsubscribeTyping()
        {
            if (subscribedKeyboard != null)
            {
                try { subscribedKeyboard.onTextInput -= OnTextInput; } catch { }
                subscribedKeyboard = null;
            }
        }

        private void OnTextInput(char character)
        {
            if (focusedField == Field.None)
                return;
            typedBuffer.Append(character);
        }

        private void HandleTyping(float now)
        {
            if (focusedField == Field.None)
            {
                typedBuffer.Length = 0;
                return;
            }

            SubscribeTyping();
            Keyboard keyboard = Keyboard.current;
            if (keyboard == null)
            {
                typedBuffer.Length = 0;
                return;
            }

            if (typedBuffer.Length > 0)
            {
                for (int i = 0; i < typedBuffer.Length; i++)
                    AppendTypedChar(typedBuffer[i]);
                typedBuffer.Length = 0;
            }

            if (keyboard.backspaceKey.wasPressedThisFrame || keyboard.deleteKey.wasPressedThisFrame)
                BackspaceTyped();
            if (keyboard.escapeKey.wasPressedThisFrame)
            {
                CancelField();
                return;
            }
            if (keyboard.enterKey.wasPressedThisFrame || keyboard.numpadEnterKey.wasPressedThisFrame)
                SubmitField();
        }

        private void AppendTypedChar(char raw)
        {
            char c = char.ToUpperInvariant(raw);
            if ((c < 'A' || c > 'Z') && (c < '0' || c > '9'))
                return;

            if (focusedField == Field.Name)
            {
                if (nameDraft.Length < NameMaxLength)
                    nameDraft += c;
            }
            else if (focusedField == Field.Room)
            {
                if (roomDraft.Length < RoomMaxLength)
                    roomDraft += c;
            }
        }

        private void BackspaceTyped()
        {
            if (focusedField == Field.Name && nameDraft.Length > 0)
                nameDraft = nameDraft.Substring(0, nameDraft.Length - 1);
            else if (focusedField == Field.Room && roomDraft.Length > 0)
                roomDraft = roomDraft.Substring(0, roomDraft.Length - 1);
        }

        private void SubmitField()
        {
            if (focusedField == Field.Name)
            {
                if (nameDraft.Length == 0)
                {
                    ShowFeedback("ENTER A NAME FIRST", Tone.Error);
                    return;
                }
                string value = nameDraft;
                UnfocusField();
                BeginNameChange(value);
            }
            else if (focusedField == Field.Room)
            {
                if (roomDraft.Length == 0)
                {
                    ShowFeedback("ENTER A ROOM CODE FIRST", Tone.Error);
                    return;
                }
                string value = roomDraft;
                UnfocusField();
                BeginRoomJoin(value);
            }
        }

        private void CancelField()
        {
            if (focusedField == Field.Name)
                nameDraft = "";
            else if (focusedField == Field.Room)
                roomDraft = "";
            UnfocusField();
        }
    }
}

