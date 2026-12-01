using System;
using System.Collections.Generic;
using FactoryDigitalTwin.Data;
using FactoryDigitalTwin.Services;
using UnityEngine;

namespace FactoryDigitalTwin.Controllers
{
    /// <summary>
    /// Coordinates view modes (Overview, Interior/Roof-Lift, Zone Focus, CCTV) and facility state.
    /// </summary>
    public sealed class DigitalTwinController : MonoBehaviour
    {
        [Header("Controllers & Services")]
        [SerializeField] private CameraRigController cameraRig;
        [SerializeField] private RoofTimelineController roofTimeline;
        [SerializeField] private OpenMeteoWeatherService weatherService;

        [Header("Configured Data")]
        [SerializeField] private List<ZoneDefinitionSO> zones = new List<ZoneDefinitionSO>();
        [SerializeField] private List<CctvCameraAnchor> cctvAnchors = new List<CctvCameraAnchor>();
        [SerializeField] private FactoryOverviewData overviewData = new FactoryOverviewData
        {
            totalProductionPcs = 12450,
            targetProductionPcs = 13000,
            efficiencyPercent = 92,
            powerKw = 320f,
            activeAlerts = 2,
            totalMachines = 22,
            runningMachines = 16,
            idleMachines = 2,
            faultMachines = 2,
            offlineMachines = 2,
            totalFootfall = 148,
            occupancyPercent = 76,
            indoorTempC = 23.5f,
            indoorHumidityPercent = 48,
            airQualityPpm = 410
        };

        public event Action<TwinViewMode> OnViewModeChanged;
        public event Action<ZoneDefinitionSO> OnZoneSelected;
        public event Action<CctvCameraAnchor> OnCctvSelected;

        public TwinViewMode CurrentMode { get; private set; } = TwinViewMode.Overview;
        public ZoneDefinitionSO ActiveZone { get; private set; }
        public CctvCameraAnchor ActiveCctv { get; private set; }
        public IReadOnlyList<ZoneDefinitionSO> Zones => zones;
        public IReadOnlyList<CctvCameraAnchor> CctvAnchors => cctvAnchors;
        public FactoryOverviewData OverviewData => overviewData;
        public IWeatherService WeatherService => weatherService;
        public RoofTimelineController RoofController => roofTimeline;

        private void Start()
        {
            GoHome();
        }

        public void GoHome()
        {
            CurrentMode = TwinViewMode.Overview;
            ActiveZone = null;
            ActiveCctv = null;
            roofTimeline?.SetForceLights(false);
            roofTimeline?.SetRoofLifted(false);
            cameraRig?.SetOverviewPose();
            OnViewModeChanged?.Invoke(CurrentMode);
        }

        public void EnterInteriorView()
        {
            CurrentMode = TwinViewMode.Interior;
            ActiveZone = null;
            ActiveCctv = null;
            roofTimeline?.SetForceLights(false);
            roofTimeline?.SetRoofLifted(true);
            cameraRig?.SetInteriorPose();
            OnViewModeChanged?.Invoke(CurrentMode);
        }

        public void ToggleInteriorView()
        {
            if (roofTimeline != null && roofTimeline.IsRoofLifted)
                GoHome();
            else
                EnterInteriorView();
        }

        public void SelectZone(ZoneDefinitionSO zone)
        {
            if (zone == null) return;
            CurrentMode = TwinViewMode.Zone;
            ActiveZone = zone;
            ActiveCctv = null;
            roofTimeline?.SetForceLights(false);
            roofTimeline?.SetRoofLifted(true);
            cameraRig?.FocusZone(zone);
            OnZoneSelected?.Invoke(zone);
            OnViewModeChanged?.Invoke(CurrentMode);
        }

        public void SelectCctv(CctvCameraAnchor anchor)
        {
            if (anchor == null) return;
            CurrentMode = TwinViewMode.Cctv;
            ActiveCctv = anchor;
            roofTimeline?.SetForceLights(true);
            cameraRig?.FocusCctv(anchor);
            CctvEventBus.RaiseCameraFeedClick(anchor.CameraId);
            OnCctvSelected?.Invoke(anchor);
            OnViewModeChanged?.Invoke(CurrentMode);
        }
    }
}
