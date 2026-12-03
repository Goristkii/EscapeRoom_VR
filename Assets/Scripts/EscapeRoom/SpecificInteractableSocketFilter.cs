using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Filtering;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

namespace EscapeRoom
{
    /// <summary>
    /// Restricts an XR Socket Interactor to hover and select only one specific interactable instance.
    /// </summary>
    public class SpecificInteractableSocketFilter : MonoBehaviour, IXRHoverFilter, IXRSelectFilter
    {
        [SerializeField] XRBaseInteractable m_AllowedInteractable;

        public bool canProcess => isActiveAndEnabled;

        public bool Process(IXRHoverInteractor interactor, IXRHoverInteractable interactable)
        {
            return m_AllowedInteractable != null && ReferenceEquals(interactable, m_AllowedInteractable);
        }

        public bool Process(IXRSelectInteractor interactor, IXRSelectInteractable interactable)
        {
            return m_AllowedInteractable != null && ReferenceEquals(interactable, m_AllowedInteractable);
        }
    }
}
