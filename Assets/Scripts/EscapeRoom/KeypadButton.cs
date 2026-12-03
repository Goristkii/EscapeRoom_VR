using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

namespace EscapeRoom
{
    /// <summary>
    /// Represents a single XR-selectable keypad button that forwards debounced presses to KeypadCodeController.
    /// </summary>
    public class KeypadButton : MonoBehaviour
    {
        [SerializeField] string m_KeySymbol = "0";
        [SerializeField] KeypadCodeController m_Controller;
        [SerializeField] XRSimpleInteractable m_Interactable;
        [SerializeField] Collider m_ButtonCollider;
        [SerializeField] float m_DebounceSeconds = 0.12f;

        public string KeySymbol => m_KeySymbol;
        public int PressCount { get; private set; }
        public bool IsInteractable { get; private set; }

        float m_LastPressTime = -10f;

        void Awake()
        {
            if (m_Interactable == null)
                m_Interactable = GetComponent<XRSimpleInteractable>();

            if (m_ButtonCollider == null)
                m_ButtonCollider = GetComponent<Collider>();
        }

        void OnEnable()
        {
            if (m_Interactable != null)
                m_Interactable.selectEntered.AddListener(OnSelectEntered);
        }

        void OnDisable()
        {
            if (m_Interactable != null)
                m_Interactable.selectEntered.RemoveListener(OnSelectEntered);
        }

        /// <summary>
        /// Enables or disables this button's collider and XR interactable.
        /// </summary>
        public void SetInteractable(bool active)
        {
            IsInteractable = active;

            if (m_ButtonCollider != null)
                m_ButtonCollider.enabled = active;

            if (m_Interactable != null)
                m_Interactable.enabled = active;
        }

        void OnSelectEntered(SelectEnterEventArgs args)
        {
            if (!IsInteractable || m_Controller == null)
                return;

            float now = Time.unscaledTime;
            if (now - m_LastPressTime < m_DebounceSeconds)
                return;

            m_LastPressTime = now;
            PressCount++;
            m_Controller.HandleKeyPress(m_KeySymbol);
        }
    }
}
