using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

namespace EscapeRoom
{
    /// <summary>
    /// Swaps the held Dropped Flag for the hidden mounted FlagPole flag visual once when placed on the mount.
    /// </summary>
    public class FlagMountReceiver : MonoBehaviour
    {
        [SerializeField] XRGrabInteractable m_RequiredFlag;
        [SerializeField] GameObject m_MountedFlagVisual;

        public bool IsMounted { get; private set; }

        readonly List<IXRSelectInteractor> m_InteractorsScratch = new List<IXRSelectInteractor>();

        void Awake()
        {
            if (m_MountedFlagVisual != null && !IsMounted)
                m_MountedFlagVisual.SetActive(false);
        }

        void OnTriggerEnter(Collider other)
        {
            TryMount(other);
        }

        void OnTriggerStay(Collider other)
        {
            TryMount(other);
        }

        void TryMount(Collider other)
        {
            if (IsMounted || m_RequiredFlag == null || other == null)
                return;

            var grab = other.GetComponentInParent<XRGrabInteractable>();
            if (grab != m_RequiredFlag || !grab.isSelected)
                return;

            IsMounted = true;

            if (m_RequiredFlag.interactionManager != null && m_RequiredFlag.interactorsSelecting.Count > 0)
            {
                m_InteractorsScratch.Clear();
                m_InteractorsScratch.AddRange(m_RequiredFlag.interactorsSelecting);
                for (int i = 0; i < m_InteractorsScratch.Count; i++)
                {
                    if (m_InteractorsScratch[i] != null)
                        m_RequiredFlag.interactionManager.SelectExit(m_InteractorsScratch[i], m_RequiredFlag);
                }
                m_InteractorsScratch.Clear();
            }

            m_RequiredFlag.gameObject.SetActive(false);

            if (m_MountedFlagVisual != null)
                m_MountedFlagVisual.SetActive(true);
        }
    }
}
