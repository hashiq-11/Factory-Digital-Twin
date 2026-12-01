using System;
using System.Collections.Generic;
using FactoryDigitalTwin.Controllers;
using FactoryDigitalTwin.Data;
using FactoryDigitalTwin.Services;
using UnityEngine;
using UnityEngine.UIElements;

namespace FactoryDigitalTwin.UI
{
    /// <summary>
    /// Coordinates the HUD bar, 3D-projected world pins, and panel presenters.
    /// </summary>
    public sealed class DigitalTwinUIController : MonoBehaviour
    {
        [SerializeField] private UIDocument uiDocument;
        [SerializeField] private DigitalTwinController twinController;

        private Button _homeButton;
        private Button _roofToggleButton;
        private Label _viewModeBadge;
        private Label _cctvToastLabel;
        private VisualElement _mainTooltip;
        private VisualElement _zoneNavContainer;
        private VisualElement _cctvNavContainer;
        private VisualElement _worldPinsLayer;

        private OverviewPanelPresenter _overviewPresenter;
        private ZonePanelPresenter _zonePresenter;

        private readonly List<(VisualElement element, Vector3 worldPos)> _worldPins = new();
        private Camera _mainCamera;
        private Vector3 _lastCamPos;
        private Quaternion _lastCamRot;
        private bool _pinsDirty = true;

        private void OnEnable()
        {
            if (uiDocument == null || uiDocument.rootVisualElement == null) return;

            var root = uiDocument.rootVisualElement;
            CacheHudElements(root);
            _overviewPresenter = new OverviewPanelPresenter(root);
            _zonePresenter = new ZonePanelPresenter(root, () => twinController?.EnterInteriorView());

            BindHudButtons();
            BuildNavigationChips();
            BuildWorldPins();
            SubscribeEvents();

            if (twinController != null)
            {
                _overviewPresenter.Bind(twinController.OverviewData, twinController.Zones);
                HandleViewModeChanged(twinController.CurrentMode);
                if (twinController.RoofController != null)
                    HandleRoofStateChanged(twinController.RoofController.IsRoofLifted);
            }
        }

        private void OnDisable() => UnsubscribeEvents();

        private void LateUpdate()
        {
            if (_worldPinsLayer == null || _worldPinsLayer.style.display == DisplayStyle.None) return;

            if (_mainCamera == null) _mainCamera = Camera.main;
            var panel = uiDocument?.rootVisualElement?.panel;
            if (_mainCamera == null || panel == null) return;

            Vector3 camPos = _mainCamera.transform.position;
            Quaternion camRot = _mainCamera.transform.rotation;
            if (!_pinsDirty && (camPos - _lastCamPos).sqrMagnitude < 0.00001f && Quaternion.Angle(camRot, _lastCamRot) < 0.01f)
                return;

            _lastCamPos = camPos;
            _lastCamRot = camRot;
            _pinsDirty = false;

            for (int i = 0; i < _worldPins.Count; i++)
            {
                var (element, worldPos) = _worldPins[i];
                Vector3 screenPos = _mainCamera.WorldToScreenPoint(worldPos);
                if (screenPos.z <= 0f)
                {
                    element.style.display = DisplayStyle.None;
                    continue;
                }

                element.style.display = DisplayStyle.Flex;
                Vector2 panelPos = RuntimePanelUtils.ScreenToPanel(panel, new Vector2(screenPos.x, Screen.height - screenPos.y));
                element.style.left = panelPos.x - 45f;
                element.style.top = panelPos.y - 14f;
            }
        }

        private void CacheHudElements(VisualElement root)
        {
            _homeButton = root.Q<Button>("btn-home");
            _roofToggleButton = root.Q<Button>("btn-roof");
            _viewModeBadge = root.Q<Label>("lbl-view-mode");
            _cctvToastLabel = root.Q<Label>("lbl-cctv-toast");
            _mainTooltip = root.Q<VisualElement>("main-tooltip");
            _zoneNavContainer = root.Q<VisualElement>("zone-nav-list");
            _cctvNavContainer = root.Q<VisualElement>("cctv-nav-list");
            _worldPinsLayer = root.Q<VisualElement>("world-pins-layer");
        }

        private void BindHudButtons()
        {
            if (_homeButton != null)
                _homeButton.clicked += () => twinController?.GoHome();

            if (_roofToggleButton != null)
                _roofToggleButton.clicked += () => twinController?.ToggleInteriorView();
        }

        private void BuildNavigationChips()
        {
            if (twinController == null) return;

            if (_zoneNavContainer != null)
            {
                _zoneNavContainer.Clear();
                foreach (var zone in twinController.Zones)
                {
                    if (zone == null) continue;
                    var captured = zone;
                    var btn = new Button(() => twinController.SelectZone(captured))
                    {
                        text = zone.displayName.Replace(" Zone", "")
                    };
                    btn.AddToClassList("hud-chip-btn");
                    _zoneNavContainer.Add(btn);
                }
            }

            if (_cctvNavContainer != null)
            {
                _cctvNavContainer.Clear();
                foreach (var cam in twinController.CctvAnchors)
                {
                    if (cam == null) continue;
                    var captured = cam;
                    _cctvNavContainer.Add(CreateCameraChip(cam.CameraId, "hud-chip-btn", "hud-cctv-btn", () => twinController.SelectCctv(captured)));
                }
            }
        }

        private void BuildWorldPins()
        {
            _worldPins.Clear();
            if (_worldPinsLayer == null || twinController == null) return;
            _worldPinsLayer.Clear();

            foreach (var zone in twinController.Zones)
            {
                if (zone == null) continue;
                var captured = zone;
                var pin = new Button(() => twinController.SelectZone(captured))
                {
                    text = zone.displayName.Replace(" Zone", "")
                };
                pin.AddToClassList("world-pin-btn");
                _worldPinsLayer.Add(pin);
                _worldPins.Add((pin, zone.worldFocusPoint + Vector3.up * 2.5f));
            }

            foreach (var cam in twinController.CctvAnchors)
            {
                if (cam == null) continue;
                var captured = cam;
                var pin = CreateCameraChip(cam.CameraId, "world-pin-btn", "world-pin-cctv", () => twinController.SelectCctv(captured));
                _worldPinsLayer.Add(pin);
                _worldPins.Add((pin, cam.WorldPosition));
            }
        }

        private static Button CreateCameraChip(string labelText, string baseClass, string extraClass, Action onClick)
        {
            var btn = new Button(onClick) { text = string.Empty };
            btn.AddToClassList(baseClass);
            if (!string.IsNullOrEmpty(extraClass)) btn.AddToClassList(extraClass);

            var icon = new VisualElement();
            icon.AddToClassList("icon-sm");
            icon.AddToClassList("icon-camera");
            icon.AddToClassList("chip-icon");

            var label = new Label(labelText);
            label.AddToClassList("chip-label");

            btn.Add(icon);
            btn.Add(label);
            return btn;
        }

        private void SubscribeEvents()
        {
            if (twinController != null)
            {
                twinController.OnViewModeChanged += HandleViewModeChanged;
                twinController.OnZoneSelected += HandleZoneSelected;
                if (twinController.RoofController != null)
                    twinController.RoofController.OnRoofStateChanged += HandleRoofStateChanged;
                if (twinController.WeatherService != null)
                {
                    twinController.WeatherService.OnWeatherUpdated += HandleWeatherUpdated;
                    twinController.WeatherService.OnWeatherError += HandleWeatherError;
                    if (twinController.WeatherService.CurrentWeather.isValid)
                        _overviewPresenter.BindWeather(twinController.WeatherService.CurrentWeather);
                }
            }
            CctvEventBus.ON_CameraFeed_CLICK += HandleCctvToast;
        }

        private void UnsubscribeEvents()
        {
            if (twinController != null)
            {
                twinController.OnViewModeChanged -= HandleViewModeChanged;
                twinController.OnZoneSelected -= HandleZoneSelected;
                if (twinController.RoofController != null)
                    twinController.RoofController.OnRoofStateChanged -= HandleRoofStateChanged;
                if (twinController.WeatherService != null)
                {
                    twinController.WeatherService.OnWeatherUpdated -= HandleWeatherUpdated;
                    twinController.WeatherService.OnWeatherError -= HandleWeatherError;
                }
            }
            CctvEventBus.ON_CameraFeed_CLICK -= HandleCctvToast;
        }

        private void HandleZoneSelected(ZoneDefinitionSO zone) => _zonePresenter?.Bind(zone);
        private void HandleWeatherUpdated(WeatherData weather) => _overviewPresenter?.BindWeather(weather);
        private void HandleWeatherError(string _) => _overviewPresenter?.ShowWeatherError();

        private void HandleRoofStateChanged(bool isLifted)
        {
            if (_roofToggleButton != null)
                _roofToggleButton.text = isLifted ? "Close Roof" : "Lift Roof";
        }

        private void HandleViewModeChanged(TwinViewMode mode)
        {
            TwinUiHelpers.SetText(_viewModeBadge, GetModeBadgeText(mode));

            _overviewPresenter?.SetVisible(mode == TwinViewMode.Overview || mode == TwinViewMode.Interior);
            _zonePresenter?.SetVisible(mode == TwinViewMode.Zone);

            if (_mainTooltip != null)
                _mainTooltip.style.display = mode == TwinViewMode.Overview ? DisplayStyle.Flex : DisplayStyle.None;

            if (_worldPinsLayer != null)
            {
                bool showPins = mode != TwinViewMode.Overview;
                _worldPinsLayer.style.display = showPins ? DisplayStyle.Flex : DisplayStyle.None;
                if (showPins) _pinsDirty = true;
            }

            if (_cctvToastLabel != null && mode != TwinViewMode.Cctv)
                _cctvToastLabel.style.display = DisplayStyle.None;
        }

        private string GetModeBadgeText(TwinViewMode mode)
        {
            if (mode == TwinViewMode.Overview) return "OVERVIEW (EXTERIOR)";
            if (mode == TwinViewMode.Interior) return "INTERIOR (ROOF LIFTED)";

            if (mode == TwinViewMode.Zone)
            {
                if (twinController != null && twinController.ActiveZone != null)
                    return $"ZONE: {twinController.ActiveZone.displayName.ToUpperInvariant()}";
                return "ZONE VIEW";
            }

            if (mode == TwinViewMode.Cctv)
            {
                if (twinController != null && twinController.ActiveCctv != null)
                    return $"CCTV: {twinController.ActiveCctv.DisplayName.ToUpperInvariant()}";
                return "CCTV FEED";
            }

            return "OVERVIEW";
        }

        private void HandleCctvToast(string cameraId)
        {
            if (_cctvToastLabel == null) return;
            _cctvToastLabel.text = $"ON_CameraFeed_CLICK \u2192 Streaming {cameraId}";
            _cctvToastLabel.style.display = DisplayStyle.Flex;
        }
    }
}
