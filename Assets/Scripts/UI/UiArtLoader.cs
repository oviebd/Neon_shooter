using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace NeonSurvivor
{
    public static class UiArtLoader
    {
        private const string RobotHoldPath =
            "Assets/Art/kenney_top-down-shooter/PNG/Robot 1/robot1_hold.png";
        private const string GlowLightPath =
            "Assets/Art/kenney_particle-pack/PNG (Transparent)/light_02.png";
        private const string MoteStarPath =
            "Assets/Art/kenney_particle-pack/PNG (Transparent)/star_04.png";
        private const string MoteSparkPath =
            "Assets/Art/kenney_particle-pack/PNG (Transparent)/spark_01.png";

        private static Sprite _robotHold;
        private static Sprite _glowLight;
        private static Sprite _moteStar;
        private static Sprite _moteSpark;
        private static Sprite _slicedPanel;
        private static Sprite _radialGlow;

        public static Sprite RobotHold => _robotHold ??= LoadSprite(RobotHoldPath, CreateRadialGlowSprite);
        public static Sprite GlowLight => _glowLight ??= LoadSprite(GlowLightPath, CreateRadialGlowSprite);
        public static Sprite MoteStar => _moteStar ??= LoadSprite(MoteStarPath, CreateSoftDotSprite);
        public static Sprite MoteSpark => _moteSpark ??= LoadSprite(MoteSparkPath, CreateSoftDotSprite);

        public static Sprite SlicedPanel => _slicedPanel ??= LoadSlicedPanelSprite();

        public static Sprite RadialGlow => _radialGlow ??= CreateRadialGlowSprite();

        private static Sprite LoadSlicedPanelSprite()
        {
#if UNITY_EDITOR
            Sprite builtin = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");
            if (builtin != null)
            {
                return builtin;
            }
#endif
            return CreateSlicedPanelSprite();
        }

        private static Sprite CreateSlicedPanelSprite()
        {
            const int size = 32;
            const float border = 8f;
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
            texture.filterMode = FilterMode.Bilinear;

            Color[] pixels = new Color[size * size];
            for (int i = 0; i < pixels.Length; i++)
            {
                pixels[i] = Color.white;
            }

            texture.SetPixels(pixels);
            texture.Apply();
            return Sprite.Create(
                texture,
                new Rect(0f, 0f, size, size),
                new Vector2(0.5f, 0.5f),
                100f,
                0,
                SpriteMeshType.FullRect,
                new Vector4(border, border, border, border));
        }

        private static Sprite LoadSprite(string assetPath, System.Func<Sprite> fallback)
        {
#if UNITY_EDITOR
            Object[] assets = AssetDatabase.LoadAllAssetsAtPath(assetPath);
            for (int i = 0; i < assets.Length; i++)
            {
                if (assets[i] is Sprite sprite)
                {
                    return sprite;
                }
            }
#endif
            return fallback();
        }

        private static Sprite CreateSoftDotSprite()
        {
            const int size = 32;
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
            texture.filterMode = FilterMode.Bilinear;
            Vector2 center = new Vector2(size * 0.5f, size * 0.5f);
            float radius = size * 0.45f;

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float distance = Vector2.Distance(new Vector2(x, y), center);
                    float alpha = Mathf.Clamp01(1f - distance / radius);
                    alpha *= alpha;
                    texture.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
                }
            }

            texture.Apply();
            return Sprite.Create(texture, new Rect(0f, 0f, size, size), new Vector2(0.5f, 0.5f), 100f);
        }

        public static Sprite CreateRadialGlowSprite()
        {
            const int size = 256;
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
            texture.filterMode = FilterMode.Bilinear;
            Vector2 center = new Vector2(size * 0.5f, size * 0.5f);
            float radius = size * 0.5f;

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float distance = Vector2.Distance(new Vector2(x, y), center);
                    float t = Mathf.Clamp01(distance / radius);
                    float alpha = Mathf.Pow(1f - t, 2.2f) * 0.55f;
                    texture.SetPixel(x, y, new Color(0.4f, 0.95f, 1f, alpha));
                }
            }

            texture.Apply();
            return Sprite.Create(texture, new Rect(0f, 0f, size, size), new Vector2(0.5f, 0.5f), 100f);
        }
    }
}
