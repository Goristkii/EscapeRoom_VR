using Unity.XR.CoreUtils;
using UnityEngine;

namespace EscapeRoom
{
    /// <summary>
    /// Moves the XR Origin to the assigned SpawnPoint transform when Play Mode starts.
    /// </summary>
    public class PlayerSpawnInitializer : MonoBehaviour
    {
        [SerializeField] Transform m_SpawnPoint;
        [SerializeField] XROrigin m_XROrigin;

        void Start()
        {
            if (m_SpawnPoint == null)
                return;

            if (m_XROrigin == null)
                m_XROrigin = GetComponent<XROrigin>();

            if (m_XROrigin == null)
                return;

            var cc = m_XROrigin.GetComponent<CharacterController>();
            bool wasEnabled = cc != null && cc.enabled;
            if (cc != null)
                cc.enabled = false;

            if (m_XROrigin.Camera != null)
            {
                Vector3 forwardXZ = Vector3.ProjectOnPlane(m_SpawnPoint.forward, Vector3.up);
                if (forwardXZ.sqrMagnitude > 0.0001f)
                    m_XROrigin.MatchOriginUpCameraForward(Vector3.up, forwardXZ.normalized);
                else
                    m_XROrigin.transform.rotation = m_SpawnPoint.rotation;

                Vector3 camOffset = m_XROrigin.Camera.transform.position - m_XROrigin.transform.position;
                m_XROrigin.transform.position = new Vector3(
                    m_SpawnPoint.position.x - camOffset.x,
                    m_SpawnPoint.position.y,
                    m_SpawnPoint.position.z - camOffset.z);
            }
            else
            {
                m_XROrigin.transform.SetPositionAndRotation(m_SpawnPoint.position, m_SpawnPoint.rotation);
            }

            Physics.SyncTransforms();

            if (cc != null)
                cc.enabled = wasEnabled;
        }
    }
}
