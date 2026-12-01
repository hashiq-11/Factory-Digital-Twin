using System.Collections.Generic;
using FactoryDigitalTwin.Data;
using UnityEngine;
using UnityEngine.UIElements;

namespace FactoryDigitalTwin.UI
{
    /// <summary>
    /// Presents factory-wide KPIs, progress, machine status, zone output, indoor sensors, and live weather.
    /// </summary>
    internal sealed class OverviewPanelPresenter
    {
        private readonly VisualElement _panel;

        // KPIs & Progress
        private readonly Label _productionVal;
        private readonly Label _efficiencyVal;
        private readonly Label _powerVal;
        private readonly Label _alertsVal;
        private readonly Label _progressSubtitle;
        private readonly VisualElement _progressFill;

        // Machine Status Donut
        private readonly DonutChartElement _donutChart;
        private readonly Label _totalMachinesVal;
        private readonly Label _runningVal;
        private readonly Label _idleVal;
        private readonly Label _faultVal;
        private readonly Label _offlineVal;

        // Zone Output & Environment
        private readonly BarChartElement _barChart;
        private readonly Label _footfallVal;
        private readonly Label _occupancyVal;
        private readonly Label _envStats;
        private readonly Label _weatherIcon;
        private readonly Label _weatherTemp;
        private readonly Label _weatherDetails;

        public OverviewPanelPresenter(VisualElement root)
        {
            _panel = root.Q<VisualElement>("overview-panel");
            var closeBtn = root.Q<Button>("btn-close-overview");
            if (closeBtn != null && _panel != null)
                closeBtn.clicked += () => _panel.style.display = DisplayStyle.None;

            // KPIs & Progress
            _productionVal = root.Q<Label>("ov-production-val");
            _efficiencyVal = root.Q<Label>("ov-efficiency-val");
            _powerVal = root.Q<Label>("ov-power-val");
            _alertsVal = root.Q<Label>("ov-alerts-val");
            _progressSubtitle = root.Q<Label>("ov-progress-subtitle");
            _progressFill = root.Q<VisualElement>("ov-progress-fill");

            // Machine Status
            _donutChart = root.Q<DonutChartElement>("ov-donut-chart");
            _totalMachinesVal = root.Q<Label>("ov-total-machines-val");
            _runningVal = root.Q<Label>("ov-running-val");
            _idleVal = root.Q<Label>("ov-idle-val");
            _faultVal = root.Q<Label>("ov-fault-val");
            _offlineVal = root.Q<Label>("ov-offline-val");

            // Zone Output & Environment
            _barChart = root.Q<BarChartElement>("ov-bar-chart");
            _footfallVal = root.Q<Label>("ov-footfall-val");
            _occupancyVal = root.Q<Label>("ov-occupancy-val");
            _envStats = root.Q<Label>("ov-env-stats");
            _weatherIcon = root.Q<Label>("ov-weather-icon");
            _weatherTemp = root.Q<Label>("ov-weather-temp");
            _weatherDetails = root.Q<Label>("ov-weather-details");
        }

        public void SetVisible(bool visible)
        {
            if (_panel != null)
                _panel.style.display = visible ? DisplayStyle.Flex : DisplayStyle.None;
        }

        public void Bind(FactoryOverviewData data, IReadOnlyList<ZoneDefinitionSO> zones)
        {
            BindKpisAndProgress(data);
            BindMachineStatus(data);
            BindZoneOutputChart(zones);
            BindEnvironment(data);
        }

        public void BindWeather(WeatherData weather)
        {
            if (!weather.isValid) return;
            TwinUiHelpers.SetText(_weatherIcon, weather.iconSymbol);
            TwinUiHelpers.SetText(_weatherTemp, $"{weather.temperatureC:0.0} \u00B0C");
            TwinUiHelpers.SetText(_weatherDetails, $"{weather.conditionLabel}  \u2022  {weather.humidityPercent}% RH");
        }

        public void ShowWeatherError() => TwinUiHelpers.SetText(_weatherDetails, "Weather offline");

        private void BindKpisAndProgress(FactoryOverviewData data)
        {
            TwinUiHelpers.SetText(_productionVal, $"{data.totalProductionPcs:N0} pcs");
            TwinUiHelpers.SetText(_efficiencyVal, $"{data.efficiencyPercent}%");
            TwinUiHelpers.SetText(_powerVal, $"{data.powerKw:0} kW");
            TwinUiHelpers.SetText(_alertsVal, data.activeAlerts.ToString());

            int pct = 0;
            if (data.targetProductionPcs > 0)
            {
                float ratio = data.totalProductionPcs / (float)data.targetProductionPcs;
                pct = Mathf.Clamp(Mathf.RoundToInt(ratio * 100f), 0, 100);
            }

            TwinUiHelpers.SetText(_progressSubtitle, $"Today: {data.totalProductionPcs:N0} / {data.targetProductionPcs:N0} pcs ({pct}%)");
            if (_progressFill != null)
                _progressFill.style.width = Length.Percent(pct);
        }

        private void BindMachineStatus(FactoryOverviewData data)
        {
            _donutChart?.SetData(data.runningMachines, data.idleMachines, data.faultMachines, data.offlineMachines);
            TwinUiHelpers.SetText(_totalMachinesVal, data.totalMachines.ToString());
            TwinUiHelpers.SetText(_runningVal, data.runningMachines.ToString());
            TwinUiHelpers.SetText(_idleVal, data.idleMachines.ToString());
            TwinUiHelpers.SetText(_faultVal, data.faultMachines.ToString());
            TwinUiHelpers.SetText(_offlineVal, data.offlineMachines.ToString());
        }

        private void BindZoneOutputChart(IReadOnlyList<ZoneDefinitionSO> zones)
        {
            if (zones == null || zones.Count == 0) return;

            var rates = new float[zones.Count];
            float maxRate = 1000f;
            for (int i = 0; i < zones.Count; i++)
            {
                rates[i] = zones[i] != null ? zones[i].productionRatePcsHr : 0f;
                if (rates[i] > maxRate)
                    maxRate = Mathf.Ceil(rates[i] / 250f) * 250f;
            }
            _barChart?.SetValues(rates, maxRate);
        }

        private void BindEnvironment(FactoryOverviewData data)
        {
            TwinUiHelpers.SetText(_footfallVal, $"{data.totalFootfall} staff");
            TwinUiHelpers.SetText(_occupancyVal, $"{data.occupancyPercent}% occupied");
            TwinUiHelpers.SetText(_envStats, $"Indoor: {data.indoorTempC:0.0} \u00B0C  \u2022  {data.indoorHumidityPercent}% RH  \u2022  {data.airQualityPpm} ppm CO\u2082");
        }
    }
}
