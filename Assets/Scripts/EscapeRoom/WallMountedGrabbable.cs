using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

namespace EscapeRoom
{
    /// <summary>
    /// Keeps an XRGrabInteractable fixed on a wall at startup, then permanently converts it
    /// to a dynamic Rigidbody with gravity once grabbed and released.
    /// </summary>
    public class WallMountedGrabbable : MonoBehaviour
    {
        [SerializeField] XRGrabInteractable m_GrabInteractable;
        [SerializeField] Rigidbody m_Rigidbody;

        public bool HasBeenDetached { get; private set; }

        bool m_EnforceDynamicNextLateUpdate;

        void Awake()
        {
            if (m_GrabInteractable == null)
                m_GrabInteractable = GetComponent<XRGrabInteractable>();

            if (m_Rigidbody == null)
                m_Rigidbody = GetComponent<Rigidbody>();

            if (m_Rigidbody != null)
            {
                m_Rigidbody.isKinematic = true;
                m_Rigidbody.useGravity = false;
            }
        }

        void OnEnable()
        {
            if (m_GrabInteractable != null)
            {
                m_GrabInteractable.selectEntered.AddListener(OnSelectEntered);
                m_GrabInteractable.selectExited.AddListener(OnSelectExited);
            }
        }

        void OnDisable()
        {
            if (m_GrabInteractable != null)
            {
                m_GrabInteractable.selectEntered.RemoveListener(OnSelectEntered);
                m_GrabInteractable.selectExited.RemoveListener(OnSelectExited);
            }
        }

        void LateUpdate()
        {
            if (!m_EnforceDynamicNextLateUpdate)
                return;

            m_EnforceDynamicNextLateUpdate = false;
            MakeDynamic();
        }

        void OnSelectEntered(SelectEnterEventArgs args)
        {
            HasBeenDetached = true;
        }

        void OnSelectExited(SelectExitEventArgs args)
        {
            if (m_GrabInteractable != null && m_GrabInteractable.isSelected)
                return;

            HasBeenDetached = true;
            MakeDynamic();
            m_EnforceDynamicNextLateUpdate = true;
        }

        void MakeDynamic()
        {
            if (m_Rigidbody == null)
                return;

            m_Rigidbody.isKinematic = false;
            m_Rigidbody.useGravity = true;
        }
    }
}
