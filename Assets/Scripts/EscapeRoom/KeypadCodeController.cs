using System.Collections;
using TMPro;
using UnityEngine;

namespace EscapeRoom
{
    /// <summary>
    /// Activates keypad buttons once seated in KeypadSocketSeater, validates the 4-digit code,
    /// renders brief panel feedback, and unlocks ExitDoorController once upon success.
    /// </summary>
    public class KeypadCodeController : MonoBehaviour
    {
        static readonly int s_BaseColorId = Shader.PropertyToID("_BaseColor");
        static readonly int s_EmissionColorId = Shader.PropertyToID("_EmissionColor");

        static readonly Color s_DisplayReadyColor = new Color(0.88f, 0.94f, 0.98f, 1f);
        static readonly Color s_DisplayErrorColor = new Color(1.0f, 0.25f, 0.25f, 1f);
        static readonly Color s_DisplayAcceptedColor = new Color(0.25f, 1.0f, 0.42f, 1f);

        static readonly Color s_GreenDimColor = new Color(0.06f, 0.20f, 0.09f, 1f);
        static readonly Color s_GreenBrightColor = new Color(0.15f, 1.0f, 0.30f, 1f);
        static readonly Color s_RedDimColor = new Color(0.20f, 0.06f, 0.06f, 1f);
        static readonly Color s_RedBrightColor = new Color(1.0f, 0.18f, 0.18f, 1f);

        [SerializeField] string m_ExpectedCode = "4826";
        [SerializeField] KeypadSocketSeater m_SocketSeater;
        [SerializeField] ExitDoorController m_ExitDoorController;
        [SerializeField] Collider m_BodyCollider;
        [SerializeField] KeypadButton[] m_Buttons;
        [SerializeField] TMP_Text m_StatusText;
        [SerializeField] Renderer m_GreenLedRenderer;
        [SerializeField] Renderer m_RedLedRenderer;
        [SerializeField] float m_FeedbackDuration = 1.25f;

        public string CurrentEntry { get; private set; } = string.Empty;
        public string ExpectedCode => m_ExpectedCode;
        public bool IsPanelActive { get; private set; }
        public bool IsAccepted { get; private set; }
        public string LastFeedbackState { get; private set; } = "Idle";

        MaterialPropertyBlock m_GreenMpb;
        MaterialPropertyBlock m_RedMpb;
        Coroutine m_FeedbackCoroutine;

        void Awake()
        {
            m_GreenMpb = new MaterialPropertyBlock();
            m_RedMpb = new MaterialPropertyBlock();

            SetButtonsInteractable(false);

            if (m_BodyCollider != null)
                m_BodyCollider.enabled = true;

            LastFeedbackState = "Idle";
            SetDisplayText(string.Empty, s_DisplayReadyColor);
            SetLed(m_GreenLedRenderer, m_GreenMpb, s_GreenDimColor, Color.black);
            SetLed(m_RedLedRenderer, m_RedMpb, s_RedDimColor, Color.black);
        }

        void OnEnable()
        {
            if (m_SocketSeater != null)
            {
                m_SocketSeater.Seated += OnPanelSeated;
                if (m_SocketSeater.IsSeated && !IsPanelActive)
                    OnPanelSeated();
            }
        }

        void OnDisable()
        {
            if (m_SocketSeater != null)
                m_SocketSeater.Seated -= OnPanelSeated;
        }

        void OnPanelSeated()
        {
            if (IsPanelActive)
                return;

            IsPanelActive = true;
            CurrentEntry = string.Empty;

            if (m_BodyCollider != null)
                m_BodyCollider.enabled = false;

            SetButtonsInteractable(true);
            LastFeedbackState = "Ready";
            ShowEntryPrompt();
        }

        /// <summary>
        /// Processes a pressed keypad symbol ('0'-'9', '*', or '#').
        /// </summary>
        public void HandleKeyPress(string key)
        {
            if (!IsPanelActive || IsAccepted || string.IsNullOrEmpty(key))
                return;

            if (m_FeedbackCoroutine != null)
            {
                StopCoroutine(m_FeedbackCoroutine);
                m_FeedbackCoroutine = null;
                SetLed(m_RedLedRenderer, m_RedMpb, s_RedDimColor, Color.black);
            }

            if (key == "*")
            {
                CurrentEntry = string.Empty;
                LastFeedbackState = "Ready";
                ShowEntryPrompt();
                return;
            }

            if (key == "#")
            {
                int expectedLen = Mathf.Max(4, string.IsNullOrEmpty(m_ExpectedCode) ? 4 : m_ExpectedCode.Length);
                if (!string.IsNullOrEmpty(m_ExpectedCode) && CurrentEntry.Length == expectedLen && CurrentEntry == m_ExpectedCode)
                {
                    IsAccepted = true;
                    LastFeedbackState = "Accepted";
                    SetDisplayText("OPEN", s_DisplayAcceptedColor);
                    SetLed(m_GreenLedRenderer, m_GreenMpb, s_GreenBrightColor, s_GreenBrightColor * 1.6f);
                    SetLed(m_RedLedRenderer, m_RedMpb, s_RedDimColor, Color.black);
                    SetButtonsInteractable(false);

                    if (m_ExitDoorController != null)
                        m_ExitDoorController.OnCodeValidated();
                }
                else
                {
                    CurrentEntry = string.Empty;
                    LastFeedbackState = "Error";
                    SetDisplayText("ERR", s_DisplayErrorColor);
                    SetLed(m_GreenLedRenderer, m_GreenMpb, s_GreenDimColor, Color.black);
                    SetLed(m_RedLedRenderer, m_RedMpb, s_RedBrightColor, s_RedBrightColor * 1.6f);
                    m_FeedbackCoroutine = StartCoroutine(ResetErrorFeedbackAfterDelay());
                }
                return;
            }

            int maxLen = Mathf.Max(4, string.IsNullOrEmpty(m_ExpectedCode) ? 4 : m_ExpectedCode.Length);
            if (CurrentEntry.Length < maxLen)
            {
                CurrentEntry += key;
                LastFeedbackState = "Ready";
                ShowEntryPrompt();
            }
        }

        IEnumerator ResetErrorFeedbackAfterDelay()
        {
            yield return new WaitForSeconds(Mathf.Max(0.2f, m_FeedbackDuration));
            m_FeedbackCoroutine = null;

            if (!IsAccepted)
            {
                LastFeedbackState = "Ready";
                SetLed(m_RedLedRenderer, m_RedMpb, s_RedDimColor, Color.black);
                ShowEntryPrompt();
            }
        }

        void ShowEntryPrompt()
        {
            int targetLen = Mathf.Max(4, string.IsNullOrEmpty(m_ExpectedCode) ? 4 : m_ExpectedCode.Length);
            string padded = CurrentEntry.PadRight(targetLen, '-');
            SetDisplayText(padded, s_DisplayReadyColor);
        }

        void SetButtonsInteractable(bool active)
        {
            if (m_Buttons == null)
                return;

            for (int i = 0; i < m_Buttons.Length; i++)
            {
                if (m_Buttons[i] != null)
                    m_Buttons[i].SetInteractable(active);
            }
        }

        void SetDisplayText(string text, Color color)
        {
            if (m_StatusText == null)
                return;

            m_StatusText.text = text;
            m_StatusText.color = color;
        }

        static void SetLed(Renderer targetRenderer, MaterialPropertyBlock mpb, Color baseColor, Color emissionColor)
        {
            if (targetRenderer == null || mpb == null)
                return;

            targetRenderer.GetPropertyBlock(mpb);
            mpb.SetColor(s_BaseColorId, baseColor);
            mpb.SetColor(s_EmissionColorId, emissionColor);
            targetRenderer.SetPropertyBlock(mpb);
        }
    }
}
