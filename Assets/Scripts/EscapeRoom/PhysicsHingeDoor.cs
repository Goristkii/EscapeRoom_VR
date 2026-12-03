using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

namespace EscapeRoom
{
    /// <summary>
    /// Drives a hinged door leaf with limited HingeJoint motor force while its handle is held,
    /// and keeps the door immovable when locked.
    /// </summary>
    public class PhysicsHingeDoor : MonoBehaviour
    {
        [SerializeField] Rigidbody m_DoorRigidbody;
        [SerializeField] HingeJoint m_HingeJoint;
        [SerializeField] XRSimpleInteractable m_HandleInteractable;
        [SerializeField] Transform m_HandlePoint;
        [SerializeField] bool m_StartLocked;
        [SerializeField] float m_MinAngle = -115f;
        [SerializeField] float m_MaxAngle = 115f;
        [SerializeField] float m_MotorGain = 8.0f;
        [SerializeField] float m_MaxAngularSpeed = 140f;
        [SerializeField] float m_MaxMotorForce = 45f;
        [SerializeField] float m_MaxGrabBreakDistance = 2.6f;

        public bool IsLocked { get; private set; }
        public bool IsGrabbed => m_ActiveInteractor != null;
        public float CurrentAngle
        {
            get
            {
                if (m_HingeJoint == null)
                    return 0f;

                Vector3 localAxis = m_HingeJoint.axis.sqrMagnitude > 0.0001f ? m_HingeJoint.axis.normalized : Vector3.up;
                Vector3 refDir = Mathf.Abs(localAxis.z) < 0.9f ? Vector3.forward : Vector3.right;
                refDir = Vector3.ProjectOnPlane(refDir, localAxis).normalized;
                Vector3 initialDir = m_InitialLocalRotation * refDir;
                Vector3 currentDir = transform.localRotation * refDir;
                Vector3 parentAxis = m_InitialLocalRotation * localAxis;
                float angle = Vector3.SignedAngle(initialDir, currentDir, parentAxis);
                return float.IsNaN(angle) ? 0f : angle;
            }
        }

        Quaternion m_InitialLocalRotation;
        IXRSelectInteractor m_ActiveInteractor;
        Transform m_ActiveInteractorTransform;
        float m_GrabRayDistance;

        void Awake()
        {
            m_InitialLocalRotation = transform.localRotation;

            if (m_DoorRigidbody == null)
                m_DoorRigidbody = GetComponent<Rigidbody>();

            if (m_HingeJoint == null)
                m_HingeJoint = GetComponent<HingeJoint>();

            if (m_HandlePoint == null && m_HandleInteractable != null)
                m_HandlePoint = m_HandleInteractable.transform;

            if (m_HingeJoint != null)
            {
                var limits = m_HingeJoint.limits;
                limits.min = m_MinAngle;
                limits.max = m_MaxAngle;
                limits.bounciness = 0f;
                limits.bounceMinVelocity = 0.2f;
                m_HingeJoint.limits = limits;
                m_HingeJoint.useLimits = true;
                m_HingeJoint.useMotor = false;
                m_HingeJoint.useSpring = false;
            }

            SetLocked(m_StartLocked);
        }

        void OnEnable()
        {
            if (m_HandleInteractable != null)
            {
                m_HandleInteractable.selectEntered.AddListener(OnHandleSelectEntered);
                m_HandleInteractable.selectExited.AddListener(OnHandleSelectExited);
            }
        }

        void OnDisable()
        {
            if (m_HandleInteractable != null)
            {
                m_HandleInteractable.selectEntered.RemoveListener(OnHandleSelectEntered);
                m_HandleInteractable.selectExited.RemoveListener(OnHandleSelectExited);
            }

            StopDriving();
        }

        /// <summary>
        /// Unlocks a locked hinge door so its handle can be grabbed and moved.
        /// </summary>
        public void Unlock()
        {
            if (IsLocked)
                SetLocked(false);
        }

        void SetLocked(bool locked)
        {
            IsLocked = locked;

            if (locked)
                StopDriving();

            if (m_DoorRigidbody != null)
            {
                m_DoorRigidbody.useGravity = false;
                m_DoorRigidbody.isKinematic = locked;
                if (!locked)
                {
                    m_DoorRigidbody.linearVelocity = Vector3.zero;
                    m_DoorRigidbody.angularVelocity = Vector3.zero;
                }
            }

            if (m_HandleInteractable != null)
                m_HandleInteractable.enabled = !locked;
        }

        void OnHandleSelectEntered(SelectEnterEventArgs args)
        {
            if (IsLocked || m_HandleInteractable == null)
                return;

            m_ActiveInteractor = args.interactorObject;
            m_ActiveInteractorTransform = m_ActiveInteractor != null
                ? m_ActiveInteractor.GetAttachTransform(m_HandleInteractable)
                : null;

            if (m_ActiveInteractorTransform != null && m_HandlePoint != null)
            {
                m_GrabRayDistance = Mathf.Clamp(
                    Vector3.Distance(m_ActiveInteractorTransform.position, m_HandlePoint.position),
                    0f,
                    3.0f);
            }
            else
            {
                m_GrabRayDistance = 0f;
            }
        }

        void OnHandleSelectExited(SelectExitEventArgs args)
        {
            if (args.interactorObject == m_ActiveInteractor)
                StopDriving();
        }

        void StopDriving()
        {
            m_ActiveInteractor = null;
            m_ActiveInteractorTransform = null;

            if (m_HingeJoint != null)
            {
                var motor = m_HingeJoint.motor;
                motor.targetVelocity = 0f;
                motor.force = 0f;
                m_HingeJoint.motor = motor;
                m_HingeJoint.useMotor = false;
            }
        }

        void FixedUpdate()
        {
            if (IsLocked || m_HingeJoint == null || m_HandlePoint == null || m_ActiveInteractor == null || m_ActiveInteractorTransform == null)
            {
                if (m_HingeJoint != null && m_HingeJoint.useMotor)
                    m_HingeJoint.useMotor = false;
                return;
            }

            Vector3 targetPoint = m_ActiveInteractorTransform.position + m_ActiveInteractorTransform.forward * m_GrabRayDistance;
            if (Vector3.Distance(targetPoint, m_HandlePoint.position) > m_MaxGrabBreakDistance)
            {
                if (m_HandleInteractable != null && m_HandleInteractable.interactionManager != null)
                    m_HandleInteractable.interactionManager.SelectExit(m_ActiveInteractor, m_HandleInteractable);
                StopDriving();
                return;
            }

            Vector3 localAxis = m_HingeJoint.axis.sqrMagnitude > 0.0001f ? m_HingeJoint.axis : Vector3.up;
            Vector3 hingeAxis = transform.TransformDirection(localAxis).normalized;
            Vector3 hingeOrigin = transform.TransformPoint(m_HingeJoint.anchor);

            Vector3 curArm = Vector3.ProjectOnPlane(m_HandlePoint.position - hingeOrigin, hingeAxis);
            Vector3 desiredArm = Vector3.ProjectOnPlane(targetPoint - hingeOrigin, hingeAxis);
            if (curArm.sqrMagnitude < 0.001f || desiredArm.sqrMagnitude < 0.001f)
            {
                m_HingeJoint.useMotor = false;
                return;
            }

            float angleError = Vector3.SignedAngle(curArm, desiredArm, hingeAxis);
            var motor = m_HingeJoint.motor;
            motor.force = m_MaxMotorForce;
            motor.targetVelocity = Mathf.Clamp(angleError * m_MotorGain, -m_MaxAngularSpeed, m_MaxAngularSpeed);
            motor.freeSpin = false;
            m_HingeJoint.motor = motor;
            m_HingeJoint.useMotor = true;
        }
    }
}
