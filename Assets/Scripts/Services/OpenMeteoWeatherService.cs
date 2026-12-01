using System;
using System.Collections;
using System.Globalization;
using FactoryDigitalTwin.Data;
using UnityEngine;
using UnityEngine.Networking;

namespace FactoryDigitalTwin.Services
{
    /// <summary>
    /// Fetches real-time weather from Open-Meteo (free, no API key required) via UnityWebRequest.
    /// </summary>
    public sealed class OpenMeteoWeatherService : MonoBehaviour, IWeatherService
    {
        [Header("Location (Default: Bengaluru, IN)")]
        [SerializeField] private float latitude = 12.9716f;
        [SerializeField] private float longitude = 77.5946f;
        [SerializeField] private float refreshIntervalSeconds = 300f;

        public event Action<WeatherData> OnWeatherUpdated;
        public event Action<string> OnWeatherError;

        public WeatherData CurrentWeather { get; private set; }

        private Coroutine _activeRequest;

        [Serializable]
        private struct OpenMeteoResponse
        {
            [UnityEngine.Scripting.Preserve] public CurrentBlock current;
        }

        [Serializable]
        private struct CurrentBlock
        {
            [UnityEngine.Scripting.Preserve] public float temperature_2m;
            [UnityEngine.Scripting.Preserve] public int relative_humidity_2m;
            [UnityEngine.Scripting.Preserve] public int weather_code;
        }

        private void Start()
        {
            FetchWeather();
            if (refreshIntervalSeconds > 0f)
            {
                InvokeRepeating(nameof(FetchWeather), refreshIntervalSeconds, refreshIntervalSeconds);
            }
        }

        public void FetchWeather()
        {
            if (_activeRequest != null)
            {
                StopCoroutine(_activeRequest);
            }
            _activeRequest = StartCoroutine(FetchRoutine());
        }

        private IEnumerator FetchRoutine()
        {
            string lat = latitude.ToString(CultureInfo.InvariantCulture);
            string lon = longitude.ToString(CultureInfo.InvariantCulture);
            string url = $"https://api.open-meteo.com/v1/forecast?latitude={lat}&longitude={lon}&current=temperature_2m,relative_humidity_2m,weather_code";

            using var request = UnityWebRequest.Get(url);
            request.timeout = 10;
            yield return request.SendWebRequest();

            _activeRequest = null;

            if (request.result != UnityWebRequest.Result.Success)
            {
                OnWeatherError?.Invoke(request.error);
                yield break;
            }

            try
            {
                var parsed = JsonUtility.FromJson<OpenMeteoResponse>(request.downloadHandler.text);
                var (label, symbol) = MapWmoCode(parsed.current.weather_code);
                CurrentWeather = new WeatherData
                {
                    temperatureC = parsed.current.temperature_2m,
                    humidityPercent = parsed.current.relative_humidity_2m,
                    weatherCode = parsed.current.weather_code,
                    conditionLabel = label,
                    iconSymbol = symbol,
                    isValid = true
                };
                OnWeatherUpdated?.Invoke(CurrentWeather);
            }
            catch (Exception ex)
            {
                OnWeatherError?.Invoke(ex.Message);
            }
        }

        private static (string label, string symbol) MapWmoCode(int code)
        {
            if (code == 0) return ("Clear Sky", "SUN");
            if (code == 1 || code == 2) return ("Partly Cloudy", "CLD");
            if (code == 3) return ("Overcast", "OVC");
            if (code == 45 || code == 48) return ("Foggy", "FOG");
            if (code >= 51 && code <= 67) return ("Rain", "RAIN");
            if (code >= 71 && code <= 77) return ("Snow", "SNOW");
            if (code >= 80 && code <= 82) return ("Showers", "SHWR");
            if (code >= 95) return ("Thunderstorm", "STRM");
            return ("Clear", "SUN");
        }
    }
}
