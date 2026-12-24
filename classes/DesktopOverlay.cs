using System;
using System.Text;
using GorillaNetworking;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace SolarEclipse.Classes
{
    
    public class DesktopOverlay : MonoBehaviour
    {
        public static DesktopOverlay Instance { get; private set; }

        
        public static bool IsTyping =>
            Instance != null &&
            ((Instance.nameInput != null && Instance.nameInput.isFocused) ||
             (Instance.roomInput != null && Instance.roomInput.isFocused));

        
        private const float Width = 500f;
        private const float Height = 324f;
        private const float Pad = 16f;
        private const float HeaderHeight = 28f;
        private const float RowHeight = 44f;
        private const float ControlHeight = 32f;
        private const float Gap = 8f;
        private const float ContentX = 106f;      
        private const float ContentWidth = 378f;  
        private const float FirstRowY = Pad + HeaderHeight + Gap;
        private const float FeedbackDuration = 4.5f;
        private const int NameMaxLength = 12;
        private const int RoomMaxLength = 10;

        private GameObject canvasObject;
        private TMP_InputField nameInput, roomInput;
        private TextMeshProUGUI gamemodeText, queueText, liveText, feedbackText;
        private Image[] swatchRings;
        private Sprite roundedSprite, circleSprite;
        private TMP_FontAsset font;

        private bool nameDirty, roomDirty;  
        private int builtThemeIndex = -1;
        private float nextRefresh, feedbackUntil;

        private Color panelColor, surfaceColor, accentColor, textColor, mutedColor, onAccentColor, dangerColor;

        public static void EnsureStarted()
        {
            if (Instance != null) return;
            GameObject host = new GameObject("SolarEclipse_DesktopOverlay");
            DontDestroyOnLoad(host);
            Instance = host.AddComponent<DesktopOverlay>();
        }

        public void ShowFeedback(string message, QuickMonitorUI.Tone tone)
        {
            if (feedbackText == null) return;
            feedbackText.text = message ?? "";
            feedbackText.color =
                tone == QuickMonitorUI.Tone.Success ? new Color(0.35f, 0.90f, 0.50f) :
                tone == QuickMonitorUI.Tone.Warning ? new Color(1.00f, 0.78f, 0.30f) :
                tone == QuickMonitorUI.Tone.Error ? dangerColor : textColor;
            feedbackUntil = Time.unscaledTime + FeedbackDuration;
        }

        private void Update()
        {
            
            if (canvasObject == null || builtThemeIndex != Settings.currentThemeIndex)
            {
                if (font == null) font = FindFont();
                if (font == null) return;
                Build();
            }

            EnsureEventSystem();

            if (Time.unscaledTime < nextRefresh) return;
            nextRefresh = Time.unscaledTime + 0.1f;
            Refresh();
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        private static TMP_FontAsset FindFont()
        {
            try
            {
                if (TMP_Settings.defaultFontAsset != null) return TMP_Settings.defaultFontAsset;
            }
            catch (NullReferenceException) {  }

            TMP_FontAsset[] fonts = Resources.FindObjectsOfTypeAll<TMP_FontAsset>();
            return fonts.Length > 0 ? fonts[0] : null;
        }

        

        private static bool LegacyInputAvailable()
        {
            try
            {
                Vector3 unused = Input.mousePosition;
                return true;
            }
            catch (InvalidOperationException)
            {
                
                return false;
            }
        }

        private static void EnsureEventSystem()
        {
            EventSystem system = EventSystem.current;
            if (system == null)
            {
                GameObject go = new GameObject("SolarEclipse_EventSystem");
                DontDestroyOnLoad(go);
                system = go.AddComponent<EventSystem>();
            }

            
            BaseInputModule[] modules = system.GetComponents<BaseInputModule>();
            for (int i = 0; i < modules.Length; i++)
                if (modules[i].enabled) return;

            if (LegacyInputAvailable())
                system.gameObject.AddComponent<StandaloneInputModule>();
            else
                system.gameObject.AddComponent<InputSystemUIInputModule>().AssignDefaultActions();
        }

        

        private void Build()
        {
            if (canvasObject != null) Destroy(canvasObject);
            builtThemeIndex = Settings.currentThemeIndex;

            var theme = Settings.CurrentTheme;
            panelColor = Color.Lerp(theme.PanelTop, theme.PanelBottom, 0.5f);
            panelColor.a = 0.97f;
            accentColor = theme.Accent;
            textColor = theme.TextPrimary;
            mutedColor = theme.TextMuted;
            onAccentColor = theme.TextOnAccent;
            dangerColor = theme.Danger;
            surfaceColor = Color.Lerp(panelColor, textColor, 0.12f);
            surfaceColor.a = 1f;

            if (roundedSprite == null) roundedSprite = MakeSprite(8f, true);
            if (circleSprite == null) circleSprite = MakeSprite(16f, false);

            canvasObject = new GameObject("DesktopOverlayCanvas", typeof(RectTransform));
            canvasObject.transform.SetParent(transform, false);
            Canvas canvas = canvasObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 30000;
            CanvasScaler scaler = canvasObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;  
            canvasObject.AddComponent<GraphicRaycaster>();                 

            Image panel = NewImage(canvasObject.transform, "Panel", panelColor, roundedSprite);
            panel.raycastTarget = true;  
            RectTransform root = panel.rectTransform;
            root.anchorMin = root.anchorMax = root.pivot = new Vector2(1f, 1f);
            root.anchoredPosition = new Vector2(-16f, -16f);
            root.sizeDelta = new Vector2(Width, Height);

            NewText(root, "Title", "SOLAR ECLIPSE", Pad, Pad, Width - Pad * 2f, HeaderHeight,
                16f, accentColor, TextAlignmentOptions.Left);

            string[] labels = { "COLOR", "NAME", "ROOM", "GAMEMODE", "LOBBY" };
            for (int i = 0; i < labels.Length; i++)
                NewText(root, "Label_" + labels[i], labels[i], Pad, ControlY(i), ContentX - Pad - Gap,
                    ControlHeight, 13f, mutedColor, TextAlignmentOptions.Left);

            BuildSwatches(root, ControlY(0));
            BuildNameRow(root, ControlY(1));
            BuildRoomRow(root, ControlY(2));
            gamemodeText = BuildStepper(root, ControlY(3), d => Send(m => m.CycleGameMode(d)));
            queueText = BuildStepper(root, ControlY(4), d => Send(m => m.CycleQueue(d)));
            BuildStatus(root, FirstRowY + RowHeight * 5f + Gap);

            nameDirty = roomDirty = false;
            nextRefresh = 0f;
            feedbackUntil = 0f;
        }

        private static float ControlY(int row) => FirstRowY + row * RowHeight + (RowHeight - ControlHeight) * 0.5f;

        private void BuildSwatches(RectTransform root, float y)
        {
            const float size = 26f;
            float step = (ContentWidth - size) / Mathf.Max(1, QuickMonitorUI.SwatchColors.Length - 1);
            swatchRings = new Image[QuickMonitorUI.SwatchColors.Length];

            for (int i = 0; i < swatchRings.Length; i++)
            {
                int index = i;  
                float x = ContentX + i * step;

                Image ring = NewImage(root, "Ring_" + i, accentColor, circleSprite);
                Place(ring.rectTransform, x - 3f, y, size + 6f, size + 6f);
                ring.enabled = false;
                swatchRings[i] = ring;

                UnityEngine.UI.Button swatch = NewButton(root, "Swatch_" + i, QuickMonitorUI.SwatchColors[i], circleSprite,
                    () => Send(m => m.ApplyColor(index)));
                Place((RectTransform)swatch.transform, x, y + 3f, size, size);
            }
        }

        private void BuildNameRow(RectTransform root, float y)
        {
            const float applyWidth = 80f;
            nameInput = NewInput(root, "NameInput", "ENTER NAME", ContentX, y,
                ContentWidth - applyWidth - Gap, NameMaxLength);
            nameInput.onValueChanged.AddListener(_ => nameDirty = true);
            nameInput.onEndEdit.AddListener(_ => { if (nameInput.wasCanceled) nameDirty = false; });
            nameInput.onSubmit.AddListener(_ => ApplyName());

            LabeledButton(root, "APPLY", ContentX + ContentWidth - applyWidth, y, applyWidth,
                accentColor, onAccentColor, ApplyName);
        }

        private void BuildRoomRow(RectTransform root, float y)
        {
            const float buttonWidth = 80f;
            float fieldWidth = ContentWidth - (buttonWidth + Gap) * 2f;
            roomInput = NewInput(root, "RoomInput", "ENTER CODE", ContentX, y, fieldWidth, RoomMaxLength);
            roomInput.onValueChanged.AddListener(_ => roomDirty = true);
            roomInput.onEndEdit.AddListener(_ => { if (roomInput.wasCanceled) roomDirty = false; });
            roomInput.onSubmit.AddListener(_ => JoinRoom());

            LabeledButton(root, "JOIN", ContentX + fieldWidth + Gap, y, buttonWidth,
                accentColor, onAccentColor, JoinRoom);
            LabeledButton(root, "LEAVE", ContentX + ContentWidth - buttonWidth, y, buttonWidth,
                surfaceColor, dangerColor, () =>
                {
                    roomDirty = false;
                    Send(m => m.LeaveRoom());
                });
        }

        private TextMeshProUGUI BuildStepper(RectTransform root, float y, Action<int> cycle)
        {
            const float arrow = 44f;
            float valueWidth = ContentWidth - (arrow + Gap) * 2f;

            LabeledButton(root, "<", ContentX, y, arrow, surfaceColor, textColor, () => cycle(-1));

            UnityEngine.UI.Button value = NewButton(root, "Value", surfaceColor, roundedSprite, () => cycle(1));
            Place((RectTransform)value.transform, ContentX + arrow + Gap, y, valueWidth, ControlHeight);
            TextMeshProUGUI text = NewText((RectTransform)value.transform, "Text", "", 8f, 0f,
                valueWidth - 16f, ControlHeight, 13f, textColor, TextAlignmentOptions.Center);

            LabeledButton(root, ">", ContentX + ContentWidth - arrow, y, arrow, surfaceColor, textColor, () => cycle(1));
            return text;
        }

        private void BuildStatus(RectTransform root, float y)
        {
            float width = Width - Pad * 2f;
            Image pill = NewImage(root, "StatusPill", surfaceColor, roundedSprite);
            Place(pill.rectTransform, Pad, y, width, 28f);
            liveText = NewText(pill.rectTransform, "Live", "", 10f, 0f, 270f, 28f,
                11f, mutedColor, TextAlignmentOptions.Left);
            feedbackText = NewText(pill.rectTransform, "Feedback", "", 288f, 0f, width - 298f, 28f,
                11f, mutedColor, TextAlignmentOptions.Right);
        }

        

        private void Send(Action<QuickMonitorUI> action)
        {
            QuickMonitorUI monitor = QuickMonitorUI.Instance;
            if (monitor == null)
            {
                ShowFeedback("MONITOR NOT READY", QuickMonitorUI.Tone.Warning);
                return;
            }

            try { action(monitor); }
            catch (Exception exception)
            {
                Debug.LogError("[Solar Eclipse] Desktop overlay action error: " + exception);
                ShowFeedback("ACTION FAILED", QuickMonitorUI.Tone.Error);
            }
            nextRefresh = 0f;
        }

        
        
        private void ApplyName()
        {
            string value = nameInput.text.Trim();
            if (value.Length == 0)
            {
                ShowFeedback("ENTER A NAME", QuickMonitorUI.Tone.Warning);
                return;
            }
            nameDirty = false;
            Send(m => m.BeginNameChange(value));
        }

        private void JoinRoom()
        {
            string value = roomInput.text.Trim();
            if (value.Length == 0)
            {
                ShowFeedback("ENTER A CODE", QuickMonitorUI.Tone.Warning);
                return;
            }
            roomDirty = false;
            Send(m => m.BeginRoomJoin(value));
        }

        

        private void Refresh()
        {
            GorillaComputer computer = GorillaComputer.instance;
            NetworkSystem network = NetworkSystem.Instance;
            bool inRoom = network != null && network.InRoom;

            
            if (!nameInput.isFocused && !nameDirty)
            {
                string live = computer != null ? computer.currentName : null;
                if (string.IsNullOrEmpty(live)) live = PlayerPrefs.GetString("playerName", "");
                nameInput.SetTextWithoutNotify(live.ToUpperInvariant());
            }
            if (!roomInput.isFocused && !roomDirty)
                roomInput.SetTextWithoutNotify(inRoom ? (network.RoomName ?? "").ToUpperInvariant() : "");

            gamemodeText.text = Pretty(PlayerPrefs.GetString("currentGameMode", "INFECTION"));
            queueText.text = Pretty(computer != null ? computer.currentQueue : null);

            float r = PlayerPrefs.GetFloat("redValue", -1f);
            float g = PlayerPrefs.GetFloat("greenValue", -1f);
            float b = PlayerPrefs.GetFloat("blueValue", -1f);
            for (int i = 0; i < swatchRings.Length; i++)
            {
                Color c = QuickMonitorUI.SwatchColors[i];
                swatchRings[i].enabled =
                    Mathf.Abs(c.r - r) < 0.06f && Mathf.Abs(c.g - g) < 0.06f && Mathf.Abs(c.b - b) < 0.06f;
            }

            if (network == null) liveText.text = "CONNECTING...";
            else if (inRoom) liveText.text = "ONLINE  |  " + (network.RoomName ?? "").ToUpperInvariant() + "  |  " + network.RoomPlayerCount + " PLAYERS";
            else liveText.text = (network.IsOnline ? "ONLINE" : "OFFLINE") + "  |  NOT IN A ROOM";

            if (Time.unscaledTime >= feedbackUntil) feedbackText.text = "";
        }

        private static string Pretty(string value) =>
            string.IsNullOrEmpty(value) ? "DEFAULT" : value.Replace('_', ' ').ToUpperInvariant();

        

        
        private static void Place(RectTransform rect, float x, float y, float width, float height)
        {
            rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0f, 1f);
            rect.anchoredPosition = new Vector2(x, -y);
            rect.sizeDelta = new Vector2(width, height);
        }

        private static Image NewImage(Transform parent, string name, Color color, Sprite sprite)
        {
            GameObject go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            Image image = go.AddComponent<Image>();
            image.sprite = sprite;
            image.type = sprite.border == Vector4.zero ? Image.Type.Simple : Image.Type.Sliced;
            image.color = color;
            image.raycastTarget = false;  
            return image;
        }

        private TextMeshProUGUI NewText(RectTransform parent, string name, string value, float x, float y,
            float width, float height, float size, Color color, TextAlignmentOptions alignment)
        {
            GameObject go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            TextMeshProUGUI text = go.AddComponent<TextMeshProUGUI>();
            text.font = font;
            text.text = value;
            text.fontSize = size;
            text.enableAutoSizing = true;  
            text.fontSizeMin = 8f;
            text.fontSizeMax = size;
            text.enableWordWrapping = false;
            text.overflowMode = TextOverflowModes.Ellipsis;
            text.color = color;
            text.alignment = alignment;
            text.raycastTarget = false;
            Place(text.rectTransform, x, y, width, height);
            return text;
        }

        private static UnityEngine.UI.Button NewButton(Transform parent, string name, Color color, Sprite sprite, Action onClick)
        {
            Image image = NewImage(parent, name, color, sprite);
            image.raycastTarget = true;
            UnityEngine.UI.Button button = image.gameObject.AddComponent<UnityEngine.UI.Button>();
            button.targetGraphic = image;

            
            ColorBlock colors = button.colors;
            colors.normalColor = new Color(0.86f, 0.86f, 0.86f, 1f);
            colors.highlightedColor = Color.white;
            colors.selectedColor = colors.normalColor;
            colors.pressedColor = new Color(0.62f, 0.62f, 0.62f, 1f);
            colors.fadeDuration = 0.08f;
            button.colors = colors;

            Navigation navigation = button.navigation;
            navigation.mode = Navigation.Mode.None;
            button.navigation = navigation;

            button.onClick.AddListener(() =>
            {
                onClick();
                
                if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(null);
            });
            return button;
        }

        private void LabeledButton(RectTransform parent, string label, float x, float y, float width,
            Color background, Color foreground, Action onClick)
        {
            UnityEngine.UI.Button button = NewButton(parent, "Button_" + label, background, roundedSprite, onClick);
            RectTransform rect = (RectTransform)button.transform;
            Place(rect, x, y, width, ControlHeight);
            TextMeshProUGUI text = NewText(rect, "Text", label, 4f, 0f, width - 8f, ControlHeight,
                13f, foreground, TextAlignmentOptions.Center);
            text.richText = false;  
        }

        private TMP_InputField NewInput(RectTransform parent, string name, string placeholder,
            float x, float y, float width, int limit)
        {
            Image background = NewImage(parent, name, surfaceColor, roundedSprite);
            background.raycastTarget = true;
            Place(background.rectTransform, x, y, width, ControlHeight);

            
            background.gameObject.SetActive(false);

            GameObject viewportObject = new GameObject("Viewport", typeof(RectTransform));
            viewportObject.transform.SetParent(background.transform, false);
            viewportObject.AddComponent<RectMask2D>();
            RectTransform viewport = (RectTransform)viewportObject.transform;
            Place(viewport, 10f, 4f, width - 20f, ControlHeight - 8f);

            TextMeshProUGUI text = NewText(viewport, "Text", "", 0f, 0f, width - 20f, ControlHeight - 8f,
                14f, textColor, TextAlignmentOptions.Left);
            TextMeshProUGUI hint = NewText(viewport, "Placeholder", placeholder, 0f, 0f, width - 20f,
                ControlHeight - 8f, 14f, mutedColor, TextAlignmentOptions.Left);
            
            text.enableAutoSizing = false;
            text.overflowMode = TextOverflowModes.Overflow;
            text.richText = false;

            TMP_InputField input = background.gameObject.AddComponent<TMP_InputField>();
            input.targetGraphic = background;
            input.textViewport = viewport;
            input.textComponent = text;
            input.placeholder = hint;
            input.fontAsset = font;
            input.pointSize = 14f;
            input.characterLimit = limit;
            input.lineType = TMP_InputField.LineType.SingleLine;
            input.richText = false;
            input.customCaretColor = true;
            input.caretColor = accentColor;
            input.caretWidth = 2;
            input.selectionColor = new Color(accentColor.r, accentColor.g, accentColor.b, 0.35f);
            
            input.onValidateInput = (current, index, added) =>
            {
                char c = char.ToUpperInvariant(added);
                return (c >= 'A' && c <= 'Z') || (c >= '0' && c <= '9') ? c : '\0';
            };

            background.gameObject.SetActive(true);
            return input;
        }

        
        private static Sprite MakeSprite(float radius, bool sliced)
        {
            const int size = 32;
            Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
            texture.wrapMode = TextureWrapMode.Clamp;
            for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                {
                    float px = x + 0.5f, py = y + 0.5f;
                    float dx = px - Mathf.Clamp(px, radius, size - radius);
                    float dy = py - Mathf.Clamp(py, radius, size - radius);
                    float alpha = Mathf.Clamp01(radius - Mathf.Sqrt(dx * dx + dy * dy) + 0.5f);
                    texture.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
                }
            texture.Apply();

            Vector4 border = sliced ? new Vector4(radius, radius, radius, radius) : Vector4.zero;
            return Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f),
                100f, 0, SpriteMeshType.FullRect, border);
        }
    }
}

