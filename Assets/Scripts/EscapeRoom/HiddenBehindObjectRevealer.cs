using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

namespace EscapeRoom
{
    /// <summary>
    /// Keeps an interactable hidden behind a covering object unselectable until the cover moves away.
    /// </summary>
    public class HiddenBehindObjectRevealer : MonoBehaviour
    {
        [SerializeField] Transform m_CoveringObject;
        [SerializeField] XRGrabInteractable m_HiddenGrab;
        [SerializeField] Collider m_HiddenCollider;
        [SerializeField] float m_RevealDistance = 0.18f;

        public bool IsRevealed { get; private set; }

        Vector3 m_CoverStartPosition;

        void Awake()
        {
            if (m_HiddenGrab == null)
                m_HiddenGrab = GetComponent<XRGrabInteractable>();

            if (m_HiddenCollider == null)
                m_HiddenCollider = GetComponent<Collider>();

            if (m_CoveringObject != null)
                m_CoverStartPosition = m_CoveringObject.position;

            SetHiddenInteractable(false);
        }

        void Update()
        {
            if (IsRevealed || m_CoveringObject == null)
                return;

            if (Vector3.Distance(m_CoveringObject.position, m_CoverStartPosition) >= m_RevealDistance)
            {
                IsRevealed = true;
                SetHiddenInteractable(true);
            }
        }

        void SetHiddenInteractable(bool active)
        {
            if (m_HiddenCollider != null)
                m_HiddenCollider.enabled = active;

            if (m_HiddenGrab != null)
                m_HiddenGrab.enabled = active;
        }
    }
}
