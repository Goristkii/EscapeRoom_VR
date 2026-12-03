using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

namespace EscapeRoom
{
    /// <summary>
    /// Opens the chest once when the held required key enters the lock trigger.
    /// </summary>
    public class ChestLockOpener : MonoBehaviour
    {
        [SerializeField] XRGrabInteractable m_RequiredKey;
        [SerializeField] Animator m_ChestAnimator;
        [SerializeField] string m_OpenTriggerName = "Open";

        public bool IsOpened { get; private set; }

        void OnTriggerEnter(Collider other)
        {
            TryUnlock(other);
        }

        void OnTriggerStay(Collider other)
        {
            TryUnlock(other);
        }

        void TryUnlock(Collider other)
        {
            if (IsOpened || m_RequiredKey == null || m_ChestAnimator == null || other == null)
                return;

            var grab = other.GetComponentInParent<XRGrabInteractable>();
            if (grab != m_RequiredKey || !grab.isSelected)
                return;

            IsOpened = true;
            m_ChestAnimator.SetTrigger(m_OpenTriggerName);
        }
    }
}
