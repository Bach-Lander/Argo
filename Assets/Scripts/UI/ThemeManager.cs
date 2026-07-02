using UnityEngine;

namespace Argo
{
    /// <summary>Bascule clair/sombre : applique le theme a tous les ThemedGraphic de la scene.</summary>
    public class ThemeManager : MonoBehaviour
    {
        [SerializeField] private UITheme darkTheme;
        [SerializeField] private UITheme lightTheme;
        [SerializeField] private bool startDark = true;

        public bool IsDark { get; private set; }

        private void Start() => SetTheme(startDark);

        public void Toggle() => SetTheme(!IsDark);

        public void SetTheme(bool dark)
        {
            IsDark = dark;
            var theme = dark ? darkTheme : lightTheme;
            if (theme == null) return;
            foreach (var themed in FindObjectsByType<ThemedGraphic>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                themed.Apply(theme);
        }
    }
}
