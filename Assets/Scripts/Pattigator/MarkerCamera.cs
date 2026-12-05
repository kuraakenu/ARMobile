using System;
using System.Collections.Generic;
using UnityEngine;
using Vuforia;
#if UNITY_ANDROID && !UNITY_EDITOR
using UnityEngine.Android;
#endif

namespace Pattigator
{
    [RequireComponent(typeof(Camera))]
    public sealed class MarkerCamera : MonoBehaviour
    {
        public event Action<string, Transform> Found;
        public event Action<string> Lost;
        public event Action<string> Problem;
        public event Action Ready;
        MapData data;
        readonly List<ImageTargetBehaviour> targets = new List<ImageTargetBehaviour>();
        bool requested;
        bool registered;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterAssembliesLoaded)]
        static void ConfigureStartup()
        {
            VuforiaConfiguration.Instance.Vuforia.DelayedInitialization = true;
        }

        public void StartScanning(MapData map)
        {
            if (requested) return;
            data = map;
#if UNITY_EDITOR
            // The Android build stores Vuforia's processed key. OnInitialized reports licensing errors there.
            if (string.IsNullOrWhiteSpace(VuforiaConfiguration.Instance.Vuforia.LicenseKey))
            {
                Problem?.Invoke("Kunci lisensi Vuforia belum diisi. Isi App License Key di Unity lalu jalankan kembali.");
                return;
            }
#endif
            requested = true;
#if UNITY_ANDROID && !UNITY_EDITOR
            RequestCamera();
#else
            StartEngine();
#endif
        }

#if UNITY_ANDROID && !UNITY_EDITOR
        void RequestCamera()
        {
            if (Permission.HasUserAuthorizedPermission(Permission.Camera)) { RequestLocation(); return; }
            var callbacks = new PermissionCallbacks();
            callbacks.PermissionGranted += _ => RequestLocation();
            callbacks.PermissionDenied += _ => CameraDenied();
            Permission.RequestUserPermission(Permission.Camera, callbacks);
        }

        void CameraDenied()
        {
            requested = false;
            Problem?.Invoke("Izinkan kamera agar poster dapat dipindai. Jika dialog izin tidak muncul, buka pengaturan aplikasi.");
        }

        void RequestLocation()
        {
            if (Permission.HasUserAuthorizedPermission(Permission.CoarseLocation)) { StartEngine(); return; }
            var callbacks = new PermissionCallbacks();
            callbacks.PermissionGranted += _ => StartEngine();
            callbacks.PermissionDenied += _ => StartEngine(); // Indoor positioning uses the poster.
            Permission.RequestUserPermission(Permission.CoarseLocation, callbacks);
        }
#endif

        public static void OpenSettings()
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            using (var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
            using (var activity = player.GetStatic<AndroidJavaObject>("currentActivity"))
            using (var uri = new AndroidJavaClass("android.net.Uri"))
            using (var package = uri.CallStatic<AndroidJavaObject>("parse", "package:" + Application.identifier))
            using (var intent = new AndroidJavaObject("android.content.Intent", "android.settings.APPLICATION_DETAILS_SETTINGS", package))
                activity.Call("startActivity", intent);
#endif
        }

        void StartEngine()
        {
            var app = VuforiaApplication.Instance;
            if (!registered)
            {
                app.OnVuforiaInitialized += OnInitialized;
                app.OnVuforiaStarted += CreateTargets;
                app.OnVuforiaStopped += HideTargets;
                registered = true;
            }
            GetComponent<VuforiaBehaviour>().enabled = true;
            if (!app.IsInitialized) app.Initialize();
            else if (app.IsRunning) CreateTargets();
        }

        void OnInitialized(VuforiaInitError error)
        {
            if (error == VuforiaInitError.NONE) return;
            requested = false;
            Problem?.Invoke("Vuforia gagal dimulai (" + error + "). Periksa lisensi, kamera, dan izin aplikasi.");
        }

        void CreateTargets()
        {
            if (targets.Count > 0) { Ready?.Invoke(); return; }
            try
            {
                foreach (var place in data.nodes)
                {
                    if (string.IsNullOrEmpty(place.target)) continue;
                    var texture = Resources.Load<Texture2D>("Pattigator/Markers/" + place.target);
                    if (texture == null) throw new InvalidOperationException("Gambar " + place.target + " tidak ditemukan.");
                    var observer = VuforiaBehaviour.Instance.ObserverFactory.CreateImageTarget(texture, place.width, place.target);
                    if (observer == null) throw new InvalidOperationException("Gambar " + place.target + " gagal didaftarkan.");
                    targets.Add(observer);
                    observer.OnTargetStatusChanged += OnStatus;
                    OnStatus(observer, observer.TargetStatus);
                }
                Ready?.Invoke();
            }
            catch (Exception error)
            {
                ClearTargets();
                requested = false;
                Problem?.Invoke(error.Message);
            }
        }

        void OnStatus(ObserverBehaviour observer, TargetStatus status)
        {
            if (status.Status == Status.TRACKED) Found?.Invoke(observer.TargetName, observer.transform);
            else Lost?.Invoke(observer.TargetName);
        }

        void HideTargets()
        {
            foreach (var target in targets)
                if (target != null) Lost?.Invoke(target.TargetName);
        }

        void ClearTargets()
        {
            foreach (var target in targets)
            {
                if (target == null) continue;
                target.OnTargetStatusChanged -= OnStatus;
                Destroy(target.gameObject);
            }
            targets.Clear();
        }

        void OnDestroy()
        {
            if (!registered) return;
            var app = VuforiaApplication.Instance;
            app.OnVuforiaInitialized -= OnInitialized;
            app.OnVuforiaStarted -= CreateTargets;
            app.OnVuforiaStopped -= HideTargets;
            ClearTargets();
        }
    }
}
