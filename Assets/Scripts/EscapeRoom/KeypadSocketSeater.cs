using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

namespace EscapeRoom
{
    /// <summary>
    /// Seats the keypad firmly into the socket pose on placement and ends further grab/socket interaction.
    /// </summary>
    public class KeypadSocketSeater : MonoBehaviour
    {
        [SerializeField] XRSocketInteractor m_Socket;
        [SerializeField] XRGrabInteractable m_ExpectedKeypad;
        [SerializeField] Transform m_AttachPose;
        [SerializeField] Transform m_SeatedParent;
        [SerializeField] Renderer m_SocketPreviewRenderer;
        [SerializeField] UnityEvent m_OnSeated;

        public event Action Seated;
        public bool IsSeated { get; private set; }

        bool m_LockAfterSocketExit;

        void OnEnable()
        {
            if (m_Socket != null)
                m_Socket.selectEntered.AddListener(OnSelectEntered);
        }

        void OnDisable()
        {
            if (m_Socket != null)
                m_Socket.selectEntered.RemoveListener(OnSelectEntered);
        }

        void LateUpdate()
        {
            if (!m_LockAfterSocketExit)
                return;

            m_LockAfterSocketExit = false;
            ApplySeatedPose();
            if (m_ExpectedKeypad != null)
            {
                Transform targetParent = m_SeatedParent != null ? m_SeatedParent : transform.parent;
                if (targetParent != null && m_ExpectedKeypad.transform.parent != targetParent)
                    m_ExpectedKeypad.transform.SetParent(targetParent, true);
                ApplySeatedPose();
            }
        }

        void OnSelectEntered(SelectEnterEventArgs args)
        {
            if (IsSeated || m_ExpectedKeypad == null || !ReferenceEquals(args.interactableObject, m_ExpectedKeypad))
                return;

            IsSeated = true;

            if (m_SocketPreviewRenderer != null)
                m_SocketPreviewRenderer.enabled = false;

            if (m_Socket != null)
            {
                m_Socket.socketActive = false;
                foreach (var col in m_Socket.GetComponents<Collider>())
                    col.enabled = false;
            }

            m_ExpectedKeypad.retainTransformParent = false;
            m_ExpectedKeypad.enabled = false;
            ApplySeatedPose();

            // Re-apply once in LateUpdate after XRI finishes OnSelectExited cleanup.
            m_LockAfterSocketExit = true;

            m_OnSeated?.Invoke();
            Seated?.Invoke();
        }

        void ApplySeatedPose()
        {
            if (m_ExpectedKeypad == null)
                return;

            var rb = m_ExpectedKeypad.GetComponent<Rigidbody>();
            if (rb != null)
            {
                if (!rb.isKinematic)
                {
                    rb.linearVelocity = Vector3.zero;
                    rb.angularVelocity = Vector3.zero;
                }
                rb.useGravity = false;
                rb.isKinematic = true;
            }

            if (m_AttachPose != null)
                m_ExpectedKeypad.transform.SetPositionAndRotation(m_AttachPose.position, m_AttachPose.rotation);
        }
    }
}
