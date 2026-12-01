using System;

namespace FactoryDigitalTwin.Data
{
    public enum TwinViewMode
    {
        Overview,
        Interior,
        Zone,
        Cctv
    }

    [Serializable]
    public struct ZoneCameraAngle
    {
        public float pitch;
        public float yaw;
    }

    [Serializable]
    public struct WeatherData
    {
        public float temperatureC;
        public int humidityPercent;
        public int weatherCode;
        public string conditionLabel;
        public string iconSymbol;
        public bool isValid;
    }

    [Serializable]
    public struct FactoryOverviewData
    {
        public int totalProductionPcs;
        public int targetProductionPcs;
        public int efficiencyPercent;
        public float powerKw;
        public int activeAlerts;
        public int totalMachines;
        public int runningMachines;
        public int idleMachines;
        public int faultMachines;
        public int offlineMachines;
        public int totalFootfall;
        public int occupancyPercent;
        public float indoorTempC;
        public int indoorHumidityPercent;
        public int airQualityPpm;
    }
}
