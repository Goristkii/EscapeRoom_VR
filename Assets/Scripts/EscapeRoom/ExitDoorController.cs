using System.Collections;
using UnityEngine;
using UnityEngine.Events;

namespace EscapeRoom
{
    /// <summary>
    /// Controls the keypad-locked exit door so it starts closed, opens once on code validation,
    /// and unblocks the doorway after the opening clip finishes.
    /// </summary>
    public class ExitDoorController : MonoBehaviour
    {
        [SerializeField] Animator m_Animator;
        [SerializeField] Collider m_DoorwayBlockerCollider;
        [SerializeField] string m_OpenTriggerName = "Open";
        [SerializeField] string m_OpenStateName = "DoorFloor1Open";
        [SerializeField] float m_OpenClipDuration = 1.0f;
        [SerializeField] UnityEvent m_OnDoorOpened;

        public bool IsUnlocked { get; private set; }
        public bool IsOpening { get; private set; }
        public bool IsOpen { get; private set; }

        void Awake()
        {
            if (m_Animator == null)
                m_Animator = GetComponent<Animator>();

            if (m_DoorwayBlockerCollider != null && !IsOpen)
                m_DoorwayBlockerCollider.enabled = true;
        }

        /// <summary>
        /// Called by the future keypad code validator when a valid exit code is entered.
        /// </summary>
        public void OnCodeValidated()
        {
            if (IsUnlocked || IsOpen)
                return;

            IsUnlocked = true;
            IsOpening = true;

            if (m_Animator != null)
                m_Animator.SetTrigger(m_OpenTriggerName);

            StartCoroutine(WaitForOpenAnimationAndUnblock());
        }

        IEnumerator WaitForOpenAnimationAndUnblock()
        {
            float elapsed = 0f;
            float fallbackDuration = Mathf.Max(0.1f, m_OpenClipDuration) + 0.15f;

            while (elapsed < fallbackDuration)
            {
                if (m_Animator != null)
                {
                    var stateInfo = m_Animator.GetCurrentAnimatorStateInfo(0);
                    if (stateInfo.IsName(m_OpenStateName) && stateInfo.normalizedTime >= 1.0f)
                        break;
                }

                yield return null;
                elapsed += Time.deltaTime;
            }

            IsOpening = false;
            IsOpen = true;

            if (m_DoorwayBlockerCollider != null)
                m_DoorwayBlockerCollider.enabled = false;

            m_OnDoorOpened?.Invoke();
        }
    }
}
