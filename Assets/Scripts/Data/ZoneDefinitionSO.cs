using UnityEngine;

namespace FactoryDigitalTwin.Data
{
    [CreateAssetMenu(fileName = "ZoneDefinition", menuName = "Factory Digital Twin/Zone Definition")]
    public sealed class ZoneDefinitionSO : ScriptableObject
    {
        [Header("Identity")]
        public string zoneId = "assembly";
        public string displayName = "Assembly Zone";

        [Header("Camera Focus")]
        public Vector3 worldFocusPoint;
        public float focusDistance = 16f;
        public ZoneCameraAngle defaultAngle = new ZoneCameraAngle { pitch = 38f, yaw = 35f };

        [Header("Machine & Production Metrics")]
        public int totalMachines = 16;
        public int runningMachines = 14;
        public int idleMachines = 2;
        public int faultMachines = 0;
        public int productionRatePcsHr = 1150;
        public float productionDeltaPercent = 3.8f;

        [Header("Sensors & Occupancy")]
        public float temperatureC = 28.4f;
        public float vibrationMmS = 0.12f;
        public float powerKw = 6.8f;
        [Range(0, 100)] public int occupancyPercent = 78;
        public string peakHours = "10:00 - 14:00";

        [Header("Output Trend (7 points)")]
        public float[] outputTrend = { 620f, 760f, 830f, 910f, 970f, 1060f, 1150f };
        public string[] trendLabels = { "11:00", "11:10", "11:20", "11:30", "11:40", "11:50", "12:00" };

        [Header("Occupancy / Footfall Trend (7 points, 0-100%)")]
        public float[] occupancyTrend = { 48f, 56f, 68f, 78f, 74f, 65f, 58f };
    }
}
