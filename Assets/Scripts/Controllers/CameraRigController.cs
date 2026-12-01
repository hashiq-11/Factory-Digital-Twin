using FactoryDigitalTwin.Data;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

namespace FactoryDigitalTwin.Controllers
{
    /// <summary>
    /// Smoothly transitions the main camera between Overview, Interior, Zone, and CCTV viewpoints,
    /// and supports orbit/zoom/pan via Unity's New Input System.
    /// </summary>
    public sealed class CameraRigController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Camera targetCamera;
        [SerializeField] private UIDocument uiDocument;

        [Header("Default Overview Pose")]
        [SerializeField] private Vector3 overviewTarget = Vector3.zero;
        [SerializeField] private float overviewDistance = 68f;
        [SerializeField] private ZoneCameraAngle overviewAngle = new ZoneCameraAngle { pitch = 36f, yaw = -35f };

        [Header("Interior Pose")]
        [SerializeField] private Vector3 interiorTarget = new Vector3(0f, 1f, 0f);
        [SerializeField] private float interiorDistance = 46f;
        [SerializeField] private ZoneCameraAngle interiorAngle = new ZoneCameraAngle { pitch = 52f, yaw = 0f };

        [Header("Motion & Input")]
        [SerializeField] private float transitionSpeed = 6f;
        [SerializeField] private float orbitSensitivity = 0.25f;
        [SerializeField] private float zoomSensitivity = 0.04f;
        [SerializeField] private float minDistance = 8f;
        [SerializeField] private float maxDistance = 95f;
        [SerializeField] private float minPitch = 12f;
        [SerializeField] private float maxPitch = 82f;

        [Header("Input System (InputActionReference)")]
        [SerializeField] private InputActionReference orbitToggleAction;
        [SerializeField] private InputActionReference lookDeltaAction;
        [SerializeField] private InputActionReference zoomAction;

        private Vector3 _targetPivot;
        private float _targetDistance;
        private float _targetPitch;
        private float _targetYaw;

        private bool _isCctvLocked;
        private Vector3 _cctvPosition;
        private Quaternion _cctvRotation;

        private void Awake()
        {
            if (targetCamera == null) targetCamera = Camera.main;
            SetOverviewPose(instant: true);
        }

        private void OnEnable()
        {
            orbitToggleAction?.action.Enable();
            lookDeltaAction?.action.Enable();
            zoomAction?.action.Enable();
        }

        private void OnDisable()
        {
            orbitToggleAction?.action.Disable();
            lookDeltaAction?.action.Disable();
            zoomAction?.action.Disable();
        }

        private void Update()
        {
            if (targetCamera == null) return;

            HandleManualInput();

            Vector3 desiredPos;
            Quaternion desiredRot;

            if (_isCctvLocked)
            {
                desiredPos = _cctvPosition;
                desiredRot = _cctvRotation;
            }
            else
            {
                desiredRot = Quaternion.Euler(_targetPitch, _targetYaw, 0f);
                desiredPos = _targetPivot - (desiredRot * Vector3.forward * _targetDistance);
            }

            float t = 1f - Mathf.Exp(-transitionSpeed * Time.deltaTime);
            targetCamera.transform.SetPositionAndRotation(
                Vector3.Lerp(targetCamera.transform.position, desiredPos, t),
                Quaternion.Slerp(targetCamera.transform.rotation, desiredRot, t));
        }

        public void SetOverviewPose(bool instant = false)
        {
            _isCctvLocked = false;
            _targetPivot = overviewTarget;
            _targetDistance = overviewDistance;
            _targetPitch = overviewAngle.pitch;
            _targetYaw = overviewAngle.yaw;
            if (instant) SnapToOrbitTarget();
        }

        public void SetInteriorPose()
        {
            _isCctvLocked = false;
            _targetPivot = interiorTarget;
            _targetDistance = interiorDistance;
            _targetPitch = interiorAngle.pitch;
            _targetYaw = interiorAngle.yaw;
        }

        public void FocusZone(ZoneDefinitionSO zone)
        {
            if (zone == null) return;
            _isCctvLocked = false;
            _targetPivot = zone.worldFocusPoint;
            _targetDistance = zone.focusDistance;
            _targetPitch = zone.defaultAngle.pitch;
            _targetYaw = zone.defaultAngle.yaw;
        }

        public void FocusCctv(CctvCameraAnchor anchor)
        {
            if (anchor == null) return;
            _isCctvLocked = true;
            _cctvPosition = anchor.WorldPosition;
            _cctvRotation = Quaternion.Euler(anchor.CameraAngle.pitch, anchor.CameraAngle.yaw, 0f);
        }

        private void HandleManualInput()
        {
            if (_isCctvLocked) return;

            bool orbitPressed = orbitToggleAction != null && orbitToggleAction.action.IsPressed();
            float scroll = zoomAction != null ? zoomAction.action.ReadValue<float>() : 0f;
            bool hasZoom = Mathf.Abs(scroll) > 0.01f;

            if ((!orbitPressed && !hasZoom) || IsPointerOverUi()) return;

            if (orbitPressed && lookDeltaAction != null)
            {
                Vector2 delta = lookDeltaAction.action.ReadValue<Vector2>();
                _targetYaw += delta.x * orbitSensitivity;
                _targetPitch = Mathf.Clamp(_targetPitch - delta.y * orbitSensitivity, minPitch, maxPitch);
            }

            if (hasZoom)
            {
                _targetDistance = Mathf.Clamp(_targetDistance - scroll * zoomSensitivity, minDistance, maxDistance);
            }
        }

        private bool IsPointerOverUi()
        {
            if (uiDocument == null || uiDocument.rootVisualElement == null || Mouse.current == null)
                return false;

            var panel = uiDocument.rootVisualElement.panel;
            if (panel == null) return false;

            Vector2 screenPos = Mouse.current.position.ReadValue();
            Vector2 panelPos = RuntimePanelUtils.ScreenToPanel(panel, new Vector2(screenPos.x, Screen.height - screenPos.y));
            VisualElement picked = panel.Pick(panelPos);
            return picked != null && picked.pickingMode == PickingMode.Position && !picked.ClassListContains("hud-passthrough");
        }

        private void SnapToOrbitTarget()
        {
            if (targetCamera == null) return;
            Quaternion rot = Quaternion.Euler(_targetPitch, _targetYaw, 0f);
            Vector3 pos = _targetPivot - (rot * Vector3.forward * _targetDistance);
            targetCamera.transform.SetPositionAndRotation(pos, rot);
        }
    }
}
