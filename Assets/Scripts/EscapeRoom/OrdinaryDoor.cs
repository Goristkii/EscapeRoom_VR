using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace EscapeRoom
{
    /// <summary>
    /// Toggles the nearest visible ordinary door within range when the left controller primary button (X) is pressed.
    /// </summary>
    public class OrdinaryDoor : MonoBehaviour
    {
        static readonly List<OrdinaryDoor> s_Doors = new List<OrdinaryDoor>();
        static InputAction s_ToggleAction;

        [SerializeField] Animator m_Animator;
        [SerializeField] Transform m_DoorPivot;
        [SerializeField] Collider m_DoorLeafCollider;
        [SerializeField] float m_MaxUseDistance = 1.6f;
        [SerializeField] float m_MinFacingDot = 0.45f;
        [SerializeField] float m_ClipDuration = 1.0f;
        [SerializeField] LayerMask m_OcclusionMask = ~0;

        public bool IsOpen { get; private set; }
        public bool IsAnimating => Time.time < m_AnimatingUntil;

        float m_AnimatingUntil = -1f;

        void OnEnable()
        {
            if (!s_Doors.Contains(this))
                s_Doors.Add(this);

            if (s_ToggleAction == null)
            {
                s_ToggleAction = new InputAction(
                    "ToggleOrdinaryDoor",
                    InputActionType.Button,
                    "<XRController>{LeftHand}/primaryButton");
                s_ToggleAction.performed += OnTogglePerformed;
                s_ToggleAction.Enable();
            }
        }

        void OnDisable()
        {
            s_Doors.Remove(this);

            if (s_Doors.Count == 0 && s_ToggleAction != null)
            {
                s_ToggleAction.performed -= OnTogglePerformed;
                s_ToggleAction.Disable();
                s_ToggleAction.Dispose();
                s_ToggleAction = null;
            }
        }

        static void OnTogglePerformed(InputAction.CallbackContext _)
        {
            TryToggleNearestVisibleDoor();
        }

        public static void TryToggleNearestVisibleDoor()
        {
            var cam = Camera.main;
            if (cam == null)
                return;

            Vector3 camPos = cam.transform.position;
            Vector3 camForwardXZ = new Vector3(cam.transform.forward.x, 0f, cam.transform.forward.z);
            if (camForwardXZ.sqrMagnitude < 0.0001f)
                return;
            camForwardXZ.Normalize();

            Transform playerRoot = cam.transform.root;
            OrdinaryDoor bestDoor = null;
            float bestDist = float.MaxValue;

            for (int i = 0; i < s_Doors.Count; i++)
            {
                var door = s_Doors[i];
                if (door == null || !door.isActiveAndEnabled)
                    continue;

                Vector3 targetPos = door.GetInteractionCenter();
                Vector2 camXZ = new Vector2(camPos.x, camPos.z);
                Vector2 targetXZ = new Vector2(targetPos.x, targetPos.z);
                float dist = Vector2.Distance(camXZ, targetXZ);
                if (dist > door.m_MaxUseDistance)
                    continue;

                Vector3 toDoorXZ = new Vector3(targetPos.x - camPos.x, 0f, targetPos.z - camPos.z);
                if (toDoorXZ.sqrMagnitude > 0.0001f)
                {
                    if (Vector3.Dot(camForwardXZ, toDoorXZ.normalized) < door.m_MinFacingDot)
                        continue;
                }

                if (Physics.Linecast(camPos, targetPos, out var hit, door.m_OcclusionMask, QueryTriggerInteraction.Ignore))
                {
                    if (!hit.collider.transform.IsChildOf(door.transform) && !hit.collider.transform.IsChildOf(playerRoot))
                        continue;
                }

                if (dist < bestDist)
                {
                    bestDist = dist;
                    bestDoor = door;
                }
            }

            if (bestDoor != null)
                bestDoor.TryToggle();
        }

        public bool TryToggle()
        {
            if (IsAnimating || m_Animator == null)
                return false;

            IsOpen = !IsOpen;
            m_AnimatingUntil = Time.time + m_ClipDuration;
            m_Animator.SetTrigger(IsOpen ? "Open" : "Close");
            return true;
        }

        Vector3 GetInteractionCenter()
        {
            if (m_DoorLeafCollider != null)
                return m_DoorLeafCollider.bounds.center;

            if (m_DoorPivot != null)
                return m_DoorPivot.position;

            return transform.position;
        }
    }
}
