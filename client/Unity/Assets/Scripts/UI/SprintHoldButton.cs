using UnityEngine;
using UnityEngine.EventSystems;

namespace KuertovRoleplay
{
    // Add this component to the UI sprint button.
    public sealed class SprintHoldButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
    {
        [SerializeField] private ThirdPersonController player;

        public void OnPointerDown(PointerEventData eventData)
        {
            if (player != null)
                player.SetSprinting(true);
        }

        public void OnPointerUp(PointerEventData eventData) => StopSprint();
        public void OnPointerExit(PointerEventData eventData) => StopSprint();

        private void OnDisable() => StopSprint();

        private void StopSprint()
        {
            if (player != null)
                player.SetSprinting(false);
        }
    }
}