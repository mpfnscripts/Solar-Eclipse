using SolarEclipse.Classes;
using UnityEngine;

namespace SolarEclipse
{
    public class Settings
    {


        

        public static int currentThemeIndex = 0;

        public static MenuTheme CurrentTheme
        {
            get
            {
                int count = ModernUI.Themes.Length;
                return ModernUI.Themes[Mathf.Clamp(currentThemeIndex, 0, count - 1)];
            }
        }

        public static void SetTheme(int index)
        {
            int count = ModernUI.Themes.Length;
            currentThemeIndex = ((index % count) + count) % count;
            SyncLegacyColors(CurrentTheme);
        }

        public static void NextTheme()
        {
            SetTheme(currentThemeIndex + 1);
        }

        private static void ApplyGradient(ExtGradient gradient, GradientColorKey[] colors)
        {
            gradient.rainbow = false;
            gradient.pastelRainbow = false;
            gradient.epileptic = false;
            gradient.copyRigColor = false;
            gradient.transparent = false;
            gradient.customColor = null;
            gradient.colors = colors;
        }

        private static void SyncLegacyColors(MenuTheme theme)
        {
            
            if (backgroundColor == null)
                backgroundColor = new ExtGradient();
            ApplyGradient(backgroundColor, ExtGradient.GetSimpleGradient(theme.PanelTop, theme.AccentBottom));

            if (buttonColors == null || buttonColors.Length < 2)
                buttonColors = new ExtGradient[] { new ExtGradient(), new ExtGradient() };
            ApplyGradient(buttonColors[0], ExtGradient.GetSolidGradient(theme.SurfaceBottom)); 
            ApplyGradient(buttonColors[1], ExtGradient.GetSimpleGradient(theme.AccentTop, theme.AccentBottom)); 

            if (textColors == null || textColors.Length < 2)
                textColors = new Color[2];
            textColors[0] = theme.TextPrimary; 
            textColors[1] = theme.TextOnAccent; 
        }

        

        public static ExtGradient backgroundColor;
        public static ExtGradient[] buttonColors;
        public static Color[] textColors;

        static Settings()
        {
            SyncLegacyColors(CurrentTheme);
        }

        

        
        public static Font currentFont = CreateLegacyFont();

        private static Font CreateLegacyFont()
        {
            try
            {
                Font font = Font.CreateDynamicFontFromOSFont("Segoe UI", 16);
                if (font != null)
                    return font;
            }
            catch
            {
            }
            return Resources.GetBuiltinResource(typeof(Font), "Arial.ttf") as Font;
        }

        public static bool fpsCounter = true;
        public static bool disconnectButton = true;
        public static bool rightHanded;
        public static bool disableNotifications;

        public static KeyCode keyboardButton = KeyCode.Q;

        public static Vector3 menuSize = new Vector3(0.1f, 1f, 1f); 
        public static int buttonsPerPage = 8;

        public static float gradientSpeed = 0.4f; 
    }
}

