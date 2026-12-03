using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

namespace EscapeRoom
{
    /// <summary>
    /// Unlocks a locked PhysicsHingeDoor once when the held required key enters its lock trigger.
    /// </summary>
    public class KeyDoorLock : MonoBehaviour
    {
        [SerializeField] XRGrabInteractable m_RequiredKey;
        [SerializeField] PhysicsHingeDoor m_TargetDoor;

        public bool IsUnlocked { get; private set; }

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
            if (IsUnlocked || m_RequiredKey == null || m_TargetDoor == null || other == null)
                return;

            var grab = other.GetComponentInParent<XRGrabInteractable>();
            if (grab != m_RequiredKey || !grab.isSelected)
                return;

            IsUnlocked = true;
            m_TargetDoor.Unlock();
        }
    }
}
