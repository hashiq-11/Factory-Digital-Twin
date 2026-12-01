mergeInto(LibraryManager.library, {
  OnCameraFeedClick: function (cameraIdPtr) {
    var cameraId = UTF8ToString(cameraIdPtr);
    if (typeof window !== "undefined" && typeof window.dispatchEvent === "function") {
      window.dispatchEvent(new CustomEvent("ON_CameraFeed_CLICK", {
        detail: { cameraId: cameraId }
      }));
    }
  }
});
