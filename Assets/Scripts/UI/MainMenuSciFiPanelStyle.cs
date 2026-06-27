using UnityEngine;
using UnityEngine.UI;

namespace NeonSurvivor
{
    public static class MainMenuSciFiPanelStyle
    {
        private static readonly Color ButtonNormal = new Color(0.12f, 0.18f, 0.32f, 0.98f);
        private static readonly Color ButtonHighlight = new Color(0.2f, 0.28f, 0.45f, 1f);
        private static readonly Color ButtonPressed = new Color(0.28f, 0.38f, 0.58f, 1f);
        private static readonly Color BorderCyan = new Color(0.4f, 0.95f, 1f, 0.72f);
        private static readonly Color InnerGlow = new Color(0.2f, 0.75f, 1f, 0.14f);

        public static void ApplyButton(Button button, Image background)
        {
            if (button == null || background == null)
            {
                return;
            }

            ApplyPanelBackground(background);
            button.targetGraphic = background;

            ColorBlock colors = button.colors;
            colors.normalColor = ButtonNormal;
            colors.highlightedColor = ButtonHighlight;
            colors.pressedColor = ButtonPressed;
            colors.selectedColor = ButtonHighlight;
            button.colors = colors;

            EnsureBorder(background.transform);
            EnsureInnerGlow(background.transform);

            Transform label = background.transform.Find("Label");
            if (label != null)
            {
                label.SetAsLastSibling();
            }
        }

        public static void ApplyPanelBackground(Image background)
        {
            if (background == null)
            {
                return;
            }

            Sprite sliced = UiArtLoader.SlicedPanel;
            if (sliced != null)
            {
                background.sprite = sliced;
                background.type = Image.Type.Sliced;
                background.pixelsPerUnitMultiplier = 1f;
            }

            background.color = Color.white;
        }

        private static void EnsureBorder(Transform parent)
        {
            if (parent.Find("SciFiBorder") != null)
            {
                return;
            }

            var borderObject = new GameObject("SciFiBorder");
            borderObject.transform.SetParent(parent, false);
            RectTransform borderRect = borderObject.AddComponent<RectTransform>();
            borderRect.anchorMin = Vector2.zero;
            borderRect.anchorMax = Vector2.one;
            borderRect.offsetMin = new Vector2(-2f, -2f);
            borderRect.offsetMax = new Vector2(2f, 2f);

            Image borderImage = borderObject.AddComponent<Image>();
            Sprite sliced = UiArtLoader.SlicedPanel;
            if (sliced != null)
            {
                borderImage.sprite = sliced;
                borderImage.type = Image.Type.Sliced;
            }

            borderImage.color = BorderCyan;
            borderImage.raycastTarget = false;
            borderObject.transform.SetAsFirstSibling();
        }

        private static void EnsureInnerGlow(Transform parent)
        {
            if (parent.Find("SciFiInnerGlow") != null)
            {
                return;
            }

            var glowObject = new GameObject("SciFiInnerGlow");
            glowObject.transform.SetParent(parent, false);
            RectTransform glowRect = glowObject.AddComponent<RectTransform>();
            glowRect.anchorMin = Vector2.zero;
            glowRect.anchorMax = Vector2.one;
            glowRect.offsetMin = new Vector2(6f, 6f);
            glowRect.offsetMax = new Vector2(-6f, -6f);

            Image glowImage = glowObject.AddComponent<Image>();
            Sprite sliced = UiArtLoader.SlicedPanel;
            if (sliced != null)
            {
                glowImage.sprite = sliced;
                glowImage.type = Image.Type.Sliced;
            }

            glowImage.color = InnerGlow;
            glowImage.raycastTarget = false;
            glowObject.transform.SetSiblingIndex(1);
        }
    }
}
