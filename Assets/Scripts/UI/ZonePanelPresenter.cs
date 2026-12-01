using System;
using FactoryDigitalTwin.Data;
using UnityEngine;
using UnityEngine.UIElements;

namespace FactoryDigitalTwin.UI
{
    /// <summary>
    /// Presents focused zone telemetry: machine counts, production rate, sensors, occupancy slider, and trend.
    /// </summary>
    internal sealed class ZonePanelPresenter
    {
        private readonly VisualElement _panel;
        private readonly Label _title;

        // Machine Counts
        private readonly Label _machinesVal;
        private readonly Label _runningVal;
        private readonly Label _idleVal;
        private readonly Label _faultVal;

        // Production Rate & Sparkline
        private readonly Label _rateVal;
        private readonly Label _deltaVal;
        private readonly LineChartElement _sparkline;

        // Sensors & Occupancy
        private readonly Label _tempVal;
        private readonly Label _vibrationVal;
        private readonly Label _powerVal;
        private readonly Label _occupancyVal;
        private readonly Slider _occupancySlider;
        private readonly Label _peakHoursVal;
        private readonly Label _trendTitle;
        private readonly Button _trendModeBtn;
        private readonly LineChartElement _trendChart;

        private ZoneDefinitionSO _activeZone;
        private bool _showOccupancyTrend;

        public ZonePanelPresenter(VisualElement root, Action onCloseRequested)
        {
            _panel = root.Q<VisualElement>("zone-panel");
            _title = root.Q<Label>("zone-title");

            var closeBtn = root.Q<Button>("btn-close-zone");
            if (closeBtn != null && onCloseRequested != null)
                closeBtn.clicked += onCloseRequested;

            // Machine Counts
            _machinesVal = root.Q<Label>("zn-machines-val");
            _runningVal = root.Q<Label>("zn-running-val");
            _idleVal = root.Q<Label>("zn-idle-val");
            _faultVal = root.Q<Label>("zn-fault-val");

            // Production Rate
            _rateVal = root.Q<Label>("zn-rate-val");
            _deltaVal = root.Q<Label>("zn-delta-val");
            _sparkline = root.Q<LineChartElement>("zn-sparkline");

            // Sensors & Occupancy
            _tempVal = root.Q<Label>("zn-temp-val");
            _vibrationVal = root.Q<Label>("zn-vibration-val");
            _powerVal = root.Q<Label>("zn-power-val");
            _occupancyVal = root.Q<Label>("zn-occupancy-val");
            _occupancySlider = root.Q<Slider>("zn-occupancy-slider");
            _peakHoursVal = root.Q<Label>("zn-peak-hours-val");
            _trendTitle = root.Q<Label>("zn-trend-title");
            _trendModeBtn = root.Q<Button>("btn-zn-trend-mode");
            _trendChart = root.Q<LineChartElement>("zn-trend-chart");

            if (_trendModeBtn != null)
            {
                _trendModeBtn.clicked += () =>
                {
                    _showOccupancyTrend = !_showOccupancyTrend;
                    RefreshTrendChart();
                };
            }

            if (_occupancySlider != null)
            {
                _occupancySlider.RegisterValueChangedCallback(evt =>
                {
                    int pct = Mathf.RoundToInt(evt.newValue);
                    TwinUiHelpers.SetText(_occupancyVal, $"{pct}%");
                    if (_activeZone != null)
                        _activeZone.occupancyPercent = pct;
                });
            }
        }

        public void SetVisible(bool visible)
        {
            if (_panel == null) return;
            _panel.EnableInClassList("zone-panel-hidden", !visible);
            _panel.style.display = visible ? DisplayStyle.Flex : DisplayStyle.None;
        }

        public void Bind(ZoneDefinitionSO zone)
        {
            if (zone == null) return;
            _activeZone = zone;

            TwinUiHelpers.SetText(_title, zone.displayName);
            BindMachineCounts(zone);
            BindProductionAndSensors(zone);
            BindOccupancyAndTrend(zone);
        }

        private void BindMachineCounts(ZoneDefinitionSO zone)
        {
            TwinUiHelpers.SetText(_machinesVal, zone.totalMachines.ToString());
            TwinUiHelpers.SetText(_runningVal, zone.runningMachines.ToString());
            TwinUiHelpers.SetText(_idleVal, zone.idleMachines.ToString());
            TwinUiHelpers.SetText(_faultVal, zone.faultMachines.ToString());
        }

        private void BindProductionAndSensors(ZoneDefinitionSO zone)
        {
            TwinUiHelpers.SetText(_rateVal, $"{zone.productionRatePcsHr:N0} pcs/hr");
            TwinUiHelpers.SetText(_deltaVal, $"+{zone.productionDeltaPercent:0.0}%");
            _sparkline?.SetData(zone.outputTrend, 1250f, showNodes: false);

            TwinUiHelpers.SetText(_tempVal, $"{zone.temperatureC:0.0} \u00B0C");
            TwinUiHelpers.SetText(_vibrationVal, $"{zone.vibrationMmS:0.00} mm/s");
            TwinUiHelpers.SetText(_powerVal, $"{zone.powerKw:0.0} kW");
        }

        private void BindOccupancyAndTrend(ZoneDefinitionSO zone)
        {
            TwinUiHelpers.SetText(_occupancyVal, $"{zone.occupancyPercent}%");
            _occupancySlider?.SetValueWithoutNotify(zone.occupancyPercent);
            TwinUiHelpers.SetText(_peakHoursVal, $"Peak: {zone.peakHours}");
            RefreshTrendChart();
        }

        private void RefreshTrendChart()
        {
            if (_activeZone == null) return;

            if (_showOccupancyTrend)
            {
                TwinUiHelpers.SetText(_trendTitle, "Occupancy Trend (%)");
                if (_trendModeBtn != null) _trendModeBtn.text = "Output";
                _trendChart?.SetData(_activeZone.occupancyTrend, 100f, showNodes: true);
            }
            else
            {
                TwinUiHelpers.SetText(_trendTitle, "Output Trend");
                if (_trendModeBtn != null) _trendModeBtn.text = "Occupancy";
                _trendChart?.SetData(_activeZone.outputTrend, 1250f, showNodes: true);
            }
        }
    }
}
