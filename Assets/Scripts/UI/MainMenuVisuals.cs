using UnityEngine;
using UnityEngine.UI;

namespace NeonSurvivor
{
    public static class MainMenuVisuals
    {
        private static readonly Color NeonCyan = new Color(0.4f, 0.95f, 1f, 1f);

        public static void EnsureAmbientParticles(Transform panel)
        {
            if (panel == null || panel.Find("AmbientParticles") != null)
            {
                return;
            }

            var ambientObject = new GameObject("AmbientParticles");
            ambientObject.transform.SetParent(panel, false);
            ambientObject.transform.SetAsFirstSibling();

            RectTransform ambientRect = ambientObject.AddComponent<RectTransform>();
            ambientRect.anchorMin = Vector2.zero;
            ambientRect.anchorMax = Vector2.one;
            ambientRect.offsetMin = Vector2.zero;
            ambientRect.offsetMax = Vector2.zero;

            Image blocker = ambientObject.AddComponent<Image>();
            blocker.color = new Color(0f, 0f, 0f, 0f);
            blocker.raycastTarget = false;

            var motes = ambientObject.AddComponent<MainMenuAmbientMotes>();
            motes.Configure(ambientRect, UiArtLoader.MoteStar, UiArtLoader.MoteSpark);
        }

        public static void EnsureRobotShowcase(Transform panel)
        {
            if (panel == null || panel.Find("RobotShowcase") != null)
            {
                return;
            }

            var showcaseObject = new GameObject("RobotShowcase");
            showcaseObject.transform.SetParent(panel, false);
            showcaseObject.transform.SetSiblingIndex(1);

            RectTransform showcaseRect = showcaseObject.AddComponent<RectTransform>();
            showcaseRect.anchorMin = new Vector2(0.5f, 0.5f);
            showcaseRect.anchorMax = new Vector2(0.5f, 0.5f);
            showcaseRect.pivot = new Vector2(0.5f, 0.5f);
            showcaseRect.anchoredPosition = new Vector2(0f, 310f);
            showcaseRect.sizeDelta = new Vector2(520f, 520f);

            var glowObject = new GameObject("Glow");
            glowObject.transform.SetParent(showcaseObject.transform, false);
            RectTransform glowRect = glowObject.AddComponent<RectTransform>();
            glowRect.anchorMin = new Vector2(0.5f, 0.5f);
            glowRect.anchorMax = new Vector2(0.5f, 0.5f);
            glowRect.pivot = new Vector2(0.5f, 0.5f);
            glowRect.sizeDelta = new Vector2(520f, 520f);
            Image glowImage = glowObject.AddComponent<Image>();
            glowImage.sprite = UiArtLoader.GlowLight != null ? UiArtLoader.GlowLight : UiArtLoader.RadialGlow;
            glowImage.color = new Color(NeonCyan.r, NeonCyan.g, NeonCyan.b, 0.32f);
            glowImage.raycastTarget = false;

            var robotObject = new GameObject("Robot");
            robotObject.transform.SetParent(showcaseObject.transform, false);
            RectTransform robotRect = robotObject.AddComponent<RectTransform>();
            robotRect.anchorMin = new Vector2(0.5f, 0.5f);
            robotRect.anchorMax = new Vector2(0.5f, 0.5f);
            robotRect.pivot = new Vector2(0.5f, 0.5f);
            robotRect.sizeDelta = new Vector2(460f, 460f);
            Image robotImage = robotObject.AddComponent<Image>();
            robotImage.sprite = UiArtLoader.RobotHold;
            robotImage.preserveAspect = true;
            robotImage.raycastTarget = false;

            var animator = showcaseObject.AddComponent<MainMenuShowcaseAnimator>();
            animator.Configure(showcaseRect, robotRect);
        }

        public static void EnsureSciFiButtonStyle(Transform buttonTransform)
        {
            if (buttonTransform == null)
            {
                return;
            }

            Image background = buttonTransform.GetComponent<Image>();
            Button button = buttonTransform.GetComponent<Button>();
            if (background == null || button == null)
            {
                return;
            }

            MainMenuSciFiPanelStyle.ApplyButton(button, background);
        }

    }
}
