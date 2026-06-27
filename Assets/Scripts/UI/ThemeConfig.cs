using UnityEngine;
using UnityEngine.UI;

namespace NeonSurvivor
{
    [CreateAssetMenu(fileName = "ThemeConfig", menuName = "Neon Survivor/Theme Config")]
    public class ThemeConfig : ScriptableObject
    {
        [Header("Backgrounds")]
        [SerializeField] private Color bgDeepNavy = new Color(0.04f, 0.06f, 0.12f, 1f);
        [SerializeField] private Color bgOverlayDark = new Color(0.03f, 0.05f, 0.10f, 0.92f);
        [SerializeField] private Color bgOverlayLevelup = new Color(0.04f, 0.06f, 0.12f, 0.88f);
        [SerializeField] private Color hudPanel = new Color(0.05f, 0.08f, 0.14f, 0.78f);
        [SerializeField] private Color barTrack = new Color(0.08f, 0.10f, 0.16f, 0.92f);

        [Header("Accents")]
        [SerializeField] private Color neonCyan = new Color(0.40f, 0.95f, 1.00f, 1f);
        [SerializeField] private Color neonCyanBright = new Color(0.20f, 1.00f, 1.00f, 1f);
        [SerializeField] private Color xpGreen = new Color(0.20f, 0.95f, 0.65f, 1f);
        [SerializeField] private Color hpRed = new Color(0.95f, 0.28f, 0.35f, 1f);
        [SerializeField] private Color weaponOrange = new Color(1.00f, 0.55f, 0.15f, 1f);
        [SerializeField] private Color bladePurple = new Color(0.75f, 0.35f, 1.00f, 1f);
        [SerializeField] private Color lightningBlue = new Color(0.55f, 0.85f, 1.00f, 1f);

        [Header("Buttons")]
        [SerializeField] private Color buttonNormal = new Color(0.12f, 0.18f, 0.32f, 0.98f);
        [SerializeField] private Color buttonHighlight = new Color(0.20f, 0.28f, 0.45f, 1f);
        [SerializeField] private Color buttonPressed = new Color(0.28f, 0.38f, 0.58f, 1f);

        [Header("Text")]
        [SerializeField] private Color textPrimary = Color.white;
        [SerializeField] private Color textSecondary = new Color(0.75f, 0.90f, 1.00f, 1f);
        [SerializeField] private Color textMuted = new Color(0.65f, 0.75f, 0.90f, 1f);
        [SerializeField] private Color newBestGold = new Color(1.00f, 0.85f, 0.25f, 1f);
        [SerializeField] private Color toggleOn = new Color(0.40f, 0.95f, 0.75f, 1f);

        [Header("Typography")]
        [SerializeField] private Font headerFont;
        [SerializeField] private Font bodyFont;

        public Color BgDeepNavy => bgDeepNavy;
        public Color BgOverlayDark => bgOverlayDark;
        public Color BgOverlayLevelup => bgOverlayLevelup;
        public Color HudPanel => hudPanel;
        public Color BarTrack => barTrack;
        public Color NeonCyan => neonCyan;
        public Color NeonCyanBright => neonCyanBright;
        public Color XpGreen => xpGreen;
        public Color HpRed => hpRed;
        public Color WeaponOrange => weaponOrange;
        public Color BladePurple => bladePurple;
        public Color LightningBlue => lightningBlue;
        public Color ButtonNormal => buttonNormal;
        public Color ButtonHighlight => buttonHighlight;
        public Color ButtonPressed => buttonPressed;
        public Color TextPrimary => textPrimary;
        public Color TextSecondary => textSecondary;
        public Color TextMuted => textMuted;
        public Color NewBestGold => newBestGold;
        public Color ToggleOn => toggleOn;

        public Font HeaderFont => headerFont != null
            ? headerFont
            : Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        public Font BodyFont => bodyFont != null
            ? bodyFont
            : HeaderFont;

        private static ThemeConfig _instance;

        public static ThemeConfig Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = Resources.Load<ThemeConfig>("Theme/ThemeConfig");
                }

                return _instance;
            }
        }

        private void OnEnable()
        {
            if (_instance == null)
            {
                _instance = this;
            }
        }

        public ColorBlock CreateButtonColors()
        {
            return new ColorBlock
            {
                normalColor = buttonNormal,
                highlightedColor = buttonHighlight,
                pressedColor = buttonPressed,
                selectedColor = buttonHighlight,
                disabledColor = new Color(buttonNormal.r, buttonNormal.g, buttonNormal.b, buttonNormal.a * 0.5f),
                colorMultiplier = 1f,
                fadeDuration = 0.1f
            };
        }

        public Color GetWeaponLoadoutColor(Weapon weapon)
        {
            if (weapon == null)
            {
                return neonCyanBright;
            }

            return weapon switch
            {
                Shotgun => weaponOrange,
                HomingMissile => weaponOrange,
                OrbitBlades => bladePurple,
                ChainLightning => lightningBlue,
                PulseGun => neonCyanBright,
                _ => neonCyanBright
            };
        }
    }
}
