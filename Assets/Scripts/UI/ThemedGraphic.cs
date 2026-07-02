using UnityEngine;
using UnityEngine.UI;

namespace Argo
{
    public enum ThemeRole { Panel, TextPrimary, TextSecondary, Accent, Kpi, ButtonFill, ButtonText }

    /// <summary>Applique la couleur du theme actif au Graphic porte (Image ou texte).</summary>
    [RequireComponent(typeof(Graphic))]
    public class ThemedGraphic : MonoBehaviour
    {
        public ThemeRole role;

        public void Apply(UITheme theme)
        {
            var graphic = GetComponent<Graphic>();
            switch (role)
            {
                case ThemeRole.Panel: graphic.color = theme.panel; break;
                case ThemeRole.TextPrimary: graphic.color = theme.textPrimary; break;
                case ThemeRole.TextSecondary: graphic.color = theme.textSecondary; break;
                case ThemeRole.Accent: graphic.color = theme.accent; break;
                case ThemeRole.Kpi: graphic.color = theme.kpi; break;
                case ThemeRole.ButtonFill: graphic.color = theme.buttonFill; break;
                case ThemeRole.ButtonText: graphic.color = theme.buttonText; break;
            }
        }
    }
}
