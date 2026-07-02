using UnityEngine;
using UnityEngine.EventSystems;

namespace Argo
{
    /// <summary>Bouton maintenu du D-pad : expose son etat presse en continu.</summary>
    public class HoldButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
    {
        public bool IsHeld { get; private set; }
        public void OnPointerDown(PointerEventData eventData) => IsHeld = true;
        public void OnPointerUp(PointerEventData eventData) => IsHeld = false;
        public void OnPointerExit(PointerEventData eventData) => IsHeld = false;
        private void OnDisable() => IsHeld = false;
    }
}
