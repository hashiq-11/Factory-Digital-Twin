using System;
using UnityEngine;
#if UNITY_WEBGL && !UNITY_EDITOR
using System.Runtime.InteropServices;
#endif

namespace FactoryDigitalTwin.Services
{
    /// <summary>
    /// Dispatches ON_CameraFeed_CLICK events to listeners and WebGL host interfaces.
    /// </summary>
    public static class CctvEventBus
    {
        public static event Action<string> ON_CameraFeed_CLICK;

#if UNITY_WEBGL && !UNITY_EDITOR
        [DllImport("__Internal")]
        private static extern void OnCameraFeedClick(string cameraId);
#endif

        public static void RaiseCameraFeedClick(string cameraId)
        {
            Debug.Log($"[ON_CameraFeed_CLICK] Camera Feed Requested: {cameraId}");
            ON_CameraFeed_CLICK?.Invoke(cameraId);

#if UNITY_WEBGL && !UNITY_EDITOR
            OnCameraFeedClick(cameraId);
#endif
        }
    }
}
