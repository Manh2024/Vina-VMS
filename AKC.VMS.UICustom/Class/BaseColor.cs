using System;
using System.Drawing;

namespace AKC.VMS.UICustom
{
    public static class BaseColor
    {
        private static Color[] BackGroundMainColors;
        private static Color[] BackGroundButtonColors;
        private static Color[] BackGroundDropDownColors;
        private static Color[] BackGroundSelectedItemColors;
        private static Color[] BackColorListViews;

        private static Color[] TextColors;
        private static Color[] TextSelectedColors;

        private static Color[] BorderColors;

        private static Color[] ArrowColors;
        private static Color[] ArrowSelectedColors;

        private static Color[] IconColors;
        private static Color[] IconColorCheckeds;
        
        public static Color BackGroundMainColor(Theme theme)
        {
            int count = Enum.GetNames(typeof(Theme)).Length;
            if (BackGroundMainColors == null)
            {
                BackGroundMainColors = new Color[count];
                BackGroundMainColors[(int)Theme.Dark] = DarkMode.BackGroundHeaderColor;
                BackGroundMainColors[(int)Theme.Light] = LightMode.BackGroundMainColor;
            }
            return BackGroundMainColors[(int)theme];
        }
        public static Color BackGroundButtonColor(this Theme theme)
        {
            int count = Enum.GetNames(typeof(Theme)).Length;
            if (BackGroundButtonColors == null)
            {
                BackGroundButtonColors = new Color[count];
                BackGroundButtonColors[(int)Theme.Dark] = DarkMode.BackGroundButtonColor;
                BackGroundButtonColors[(int)Theme.Light] = LightMode.BackGroundButtonColor;
            }
            return BackGroundButtonColors[(int)theme];
        }
        public static Color BackGroundDropDownColor(Theme theme)
        {
            int count = Enum.GetNames(typeof(Theme)).Length;
            if (BackGroundDropDownColors == null)
            {
                BackGroundDropDownColors = new Color[count];
                BackGroundDropDownColors[(int)Theme.Dark] = DarkMode.BackGroundDropDownColor;
                BackGroundDropDownColors[(int)Theme.Light] = LightMode.BackGroundDropDownColor;
            }
            return BackGroundDropDownColors[(int)theme];
        }
        public static Color BackGroundSelectedItemColor(Theme theme)
        {
            int count = Enum.GetNames(typeof(Theme)).Length;
            if (BackGroundSelectedItemColors == null)
            {
                BackGroundSelectedItemColors = new Color[count];
                BackGroundSelectedItemColors[(int)Theme.Dark] = DarkMode.BackGroundSelectedItemColor;
                BackGroundSelectedItemColors[(int)Theme.Light] = LightMode.BackGroundSelectedItemColor;
            }
            return BackGroundSelectedItemColors[(int)theme];
        }
        public static Color BackColorListView(Theme theme)
        {
            int count = Enum.GetNames(typeof(Theme)).Length;
            if (BackColorListViews == null)
            {
                BackColorListViews = new Color[count];
                BackColorListViews[(int)Theme.Dark] = DarkMode.BackGroundMenu;
                BackColorListViews[(int)Theme.Light] = LightMode.BackColorListView;
            }
            return BackColorListViews[(int)theme];
        }
        public static Color TextColor(Theme theme)
        {
            int count = Enum.GetNames(typeof(Theme)).Length;
            if (TextColors == null)
            {
                TextColors = new Color[count];
                TextColors[(int)Theme.Dark] = DarkMode.TextColor;
                TextColors[(int)Theme.Light] = LightMode.TextColor;
            }
            return TextColors[(int)theme];
        }
        public static Color TextSelectedColor(Theme theme)
        {
            int count = Enum.GetNames(typeof(Theme)).Length;
            if (TextSelectedColors == null)
            {
                TextSelectedColors = new Color[count];
                TextSelectedColors[(int)Theme.Dark] = DarkMode.TextSelectedColor;
                TextSelectedColors[(int)Theme.Light] = LightMode.TextSelectedColor;
            }
            return TextSelectedColors[(int)theme];
        }
        public static Color BorderColor(Theme theme)
        {
            int count = Enum.GetNames(typeof(Theme)).Length;
            if (BorderColors == null)
            {
                BorderColors = new Color[count];
                BorderColors[(int)Theme.Dark] = DarkMode.BorderColor;
                BorderColors[(int)Theme.Light] = LightMode.BorderColor;
            }
            return BorderColors[(int)theme];
        }
        public static Color ArrowColor(Theme theme)
        {
            int count = Enum.GetNames(typeof(Theme)).Length;
            if (ArrowColors == null)
            {
                ArrowColors = new Color[count];
                ArrowColors[(int)Theme.Dark] = DarkMode.ArrowColor;
                ArrowColors[(int)Theme.Light] = LightMode.ArrowColor;
            }
            return ArrowColors[(int)theme];
        }
        public static Color ArrowSelectedColor(Theme theme)
        {
            int count = Enum.GetNames(typeof(Theme)).Length;
            if (ArrowSelectedColors == null)
            {
                ArrowSelectedColors = new Color[count];
                ArrowSelectedColors[(int)Theme.Dark] = DarkMode.ArrowSelectedColor;
                ArrowSelectedColors[(int)Theme.Light] = LightMode.ArrowSelectedColor;
            }
            return ArrowSelectedColors[(int)theme];
        }
        public static Color IconColor(Theme theme)
        {
            int count = Enum.GetNames(typeof(Theme)).Length;
            if (IconColors == null)
            {
                IconColors = new Color[count];
                IconColors[(int)Theme.Dark] = DarkMode.IconColor;
                IconColors[(int)Theme.Light] = LightMode.IconColor;
            }
            return IconColors[(int)theme];
        }
        public static Color IconColorChecked(Theme theme)
        {
            int count = Enum.GetNames(typeof(Theme)).Length;
            if (IconColorCheckeds == null)
            {
                IconColorCheckeds = new Color[count];
                IconColorCheckeds[(int)Theme.Dark] = DarkMode.IconColorChecked;
                IconColorCheckeds[(int)Theme.Light] = LightMode.IconColorChecked;
            }
            return IconColorCheckeds[(int)theme];
        }
    }
    public struct DarkMode
    {
        public static Color BackGroundHeaderColor => Color.FromArgb(23, 21, 32);
        public static Color BackGroundButtonColor => Color.FromArgb(41, 38, 58);
        public static Color BackGroundDropDownColor => Color.FromArgb(41, 38, 58);
        public static Color BackGroundSelectedItemColor => Color.FromArgb(63, 47, 97);
        public static Color BackGroundMenu => Color.FromArgb(32, 30, 45);
        public static Color BackGroundDesktop => Color.FromArgb(45, 40, 60);
        public static Color BackGroundTextbox => Color.FromArgb(50, 45, 70);

        public static Color TextColor => Color.Gainsboro;
        public static Color TextSelectedColor => Color.Turquoise;

        public static Color BorderColor => Color.FromArgb(83, 61, 158);

        public static Color ArrowColor => Color.Turquoise;
        public static Color ArrowSelectedColor => Color.FromArgb(133, 73, 167);

        public static Color IconColor => Color.Turquoise;
        public static Color IconColorChecked => Color.FromArgb(118, 176, 231);
    }
    struct LightMode
    {
        public static Color BackGroundMainColor => SystemColors.Control;
        public static Color BackGroundButtonColor => SystemColors.ControlLightLight;
        public static Color BackGroundDropDownColor => SystemColors.ControlLight;
        public static Color BackGroundSelectedItemColor => SystemColors.ButtonHighlight;
        public static Color BackColorListView => SystemColors.ControlLight;
        public static Color TextColor => SystemColors.ControlText;
        public static Color TextSelectedColor => Color.Black;

        public static Color BorderColor => Color.FromArgb(83, 61, 158);

        public static Color ArrowColor => Color.FromArgb(73, 154, 67);
        public static Color ArrowSelectedColor => Color.FromArgb(133, 73, 167);

        public static Color IconColor => Color.Blue;
        public static Color IconColorChecked => Color.FromArgb(118, 176, 231);
    }
}
