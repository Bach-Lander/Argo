using UnityEngine;

namespace Argo
{
    /// <summary>Palette de couleurs d'un theme (clair ou sombre), data-driven.</summary>
    [CreateAssetMenu(menuName = "ARGO/UI Theme", fileName = "UITheme")]
    public class UITheme : ScriptableObject
    {
        public Color panel = new Color(0.039f, 0.055f, 0.067f, 0.85f);
        public Color textPrimary = new Color(0.91f, 0.93f, 0.94f, 1f);
        public Color textSecondary = new Color(0.62f, 0.70f, 0.75f, 1f);
        public Color accent = new Color(0.365f, 0.792f, 0.647f, 1f);
        public Color kpi = new Color(0.98f, 0.78f, 0.459f, 1f);
        public Color buttonFill = new Color(0.365f, 0.792f, 0.647f, 1f);
        public Color buttonText = new Color(0.016f, 0.204f, 0.173f, 1f);
    }
}
