using FactoryDigitalTwin.Data;
using UnityEngine;

namespace FactoryDigitalTwin.Controllers
{
    public sealed class CctvCameraAnchor : MonoBehaviour
    {
        [SerializeField] private string cameraId = "CCTV_01";
        [SerializeField] private string displayName = "Assembly Cam 01";
        [SerializeField] private ZoneCameraAngle cameraAngle = new ZoneCameraAngle { pitch = 25f, yaw = 45f };

        public string CameraId => cameraId;
        public string DisplayName => displayName;
        public ZoneCameraAngle CameraAngle => cameraAngle;
        public Vector3 WorldPosition => transform.position;

        public void Configure(string id, string label, float pitch, float yaw)
        {
            cameraId = id;
            displayName = label;
            cameraAngle = new ZoneCameraAngle { pitch = pitch, yaw = yaw };
        }
    }
}
