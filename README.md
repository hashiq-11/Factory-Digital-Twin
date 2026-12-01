# Factory Digital Twin (Unity 6 URP)

Interactive 3D Factory Digital Twin built in **Unity 6 (`6000.5.8f1`)** with **Universal Render Pipeline (URP)**, **UI Toolkit**, **Unity Timeline**, and the **New Input System**.

## Implemented Features

1. **Home / Overview View (Default)**
   - Exterior view of the factory with roof intact, main facility tooltip, footfall & occupancy status, indoor environmental stats, and KPI dashboard (`Production`, `Efficiency`, `Power`, `Active Alerts`, `Machine Status` donut, and data-driven `Zone Output` bar chart).
2. **Interior / Roof-Lift View**
   - Smoothly lifts, tapers, and disables the roof via **Unity Timeline** (`RoofLiftTimeline.playable` + `RoofLift.anim` + `ActivationTrack` on `Roof_Pivot`).
   - Automatically enables interior lighting (`lightSwitch`) and reverses smoothly back to exterior Overview on **Home** / **Close Roof**.
3. **Zone / Station Inspection Views**
   - Smooth camera focus on **Assembly**, **Packaging**, **Inspection**, and **Storage** zones via `ZoneDefinitionSO` (`ScriptableObject`) assets and clickable 3D-projected pins.
   - Displays `ZoneUI` with machine status counts, production rate + sparkline, temperature/vibration/power sensors, interactive **Zone Occupancy** slider, peak hours, and **Output Trend** chart.
4. **Camera / CCTV Viewpoints & WebGL Event**
   - Positions the virtual camera to `CCTV_01`–`CCTV_04` using custom `ZoneCameraAngle` (`pitch`/`yaw`), automatically turning on `lightSwitch` when entering CCTV with a closed roof.
   - Fires `ON_CameraFeed_CLICK` via `CctvEventBus` and [DigitalTwinBridge.jslib](Assets/Plugins/WebGL/DigitalTwinBridge.jslib):
     ```js
     window.addEventListener("ON_CameraFeed_CLICK", (e) => {
       console.log("Stream requested for:", e.detail.cameraId);
     });
     ```
5. **Real-Time Weather Integration**
   - Fetches live temperature, humidity, and weather condition from **Open-Meteo** via `UnityWebRequest` (`OpenMeteoWeatherService`).

## Controls
- **Right Mouse Button + Drag**: Orbit camera (Overview / Interior / Zone)
- **Mouse Scroll**: Zoom in / out
- **HUD / 3D Pins**: `Home`, `Lift Roof` / `Close Roof`, Zone chips, and CCTV camera buttons

## Architecture (`Assets/Scripts/`)
- `Data/` — `DigitalTwinModels.cs`, `ZoneDefinitionSO.cs` (`ScriptableObject`)
- `Services/` — `IWeatherService.cs`, `OpenMeteoWeatherService.cs`, `CctvEventBus.cs`
- `Controllers/` — `DigitalTwinController.cs`, `CameraRigController.cs`, `RoofTimelineController.cs`, `CctvCameraAnchor.cs`
- `UI/` — `DigitalTwinUIController.cs`, `OverviewPanelPresenter.cs`, `ZonePanelPresenter.cs`, `DonutChartElement.cs`, `BarChartElement.cs`, `LineChartElement.cs`, `TwinUiHelpers.cs`
