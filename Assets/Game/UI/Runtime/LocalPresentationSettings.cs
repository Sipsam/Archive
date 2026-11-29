using UnityEngine;

namespace TwinEdge.Presentation
{
    internal static class LocalPresentationSettings
    {
        const string MouseKey = "TwinEdge.MouseSensitivityPercent";
        const string FirstMouseKey = "TwinEdge.FirstPersonMouseSensitivityPercent";
        const string ThirdMouseKey = "TwinEdge.ThirdPersonMouseSensitivityPercent";
        const string FirstFovKey = "TwinEdge.FirstPersonFov";
        const string ThirdFovKey = "TwinEdge.ThirdPersonFov";
        const string PerspectiveKey = "TwinEdge.FirstPersonView";
        const string ShakeKey = "TwinEdge.CameraShakeIntensityPercent";
        const string EffectKey = "TwinEdge.EffectIntensityPercent";
        const string DisplayKey = "TwinEdge.DisplayFullscreen";
        internal const int DefaultPercent = 100;
        internal const int MinMousePercent = 10;
        internal const int MaxMousePercent = 200;
        internal const int DefaultFirstFov = 65, DefaultThirdFov = 60;
        internal const int MinFirstFov = 50, MinThirdFov = 45, MaxFov = 90;
        internal const int DefaultShakePercent = 50;
        internal const bool DefaultFullscreen = false;
        static int firstMouse, thirdMouse, firstFov, thirdFov, shake, effectPercent;
        static bool prefersFirstPerson;
#if UNITY_EDITOR || DEVELOPMENT_BUILD
        static readonly bool localInputFixture = System.Array.Exists(System.Environment.GetCommandLineArgs(),
            argument => argument is "-v3CorridorMechanics" or "-v3DeveloperSmoke");
#endif
        internal static Vector2Int LastWindowSize { get; set; }

        internal static bool PrefersFirstPerson
        {
            get => prefersFirstPerson;
            set
            {
                prefersFirstPerson = value;
                Save(PerspectiveKey, value ? 1 : 0);
            }
        }

        internal static int FirstMousePercent
        {
            get => firstMouse;
            set => Set(ref firstMouse, FirstMouseKey, value, MinMousePercent, MaxMousePercent);
        }

        internal static int ThirdMousePercent
        {
            get => thirdMouse;
            set => Set(ref thirdMouse, ThirdMouseKey, value, MinMousePercent, MaxMousePercent);
        }

        internal static int FirstFov
        {
            get => firstFov;
            set => Set(ref firstFov, FirstFovKey, value, MinFirstFov, MaxFov);
        }

        internal static int ThirdFov
        {
            get => thirdFov;
            set => Set(ref thirdFov, ThirdFovKey, value, MinThirdFov, MaxFov);
        }

        internal static int ShakePercent
        {
            get => shake;
            set => Set(ref shake, ShakeKey, value, 0, 100);
        }

        internal static int EffectPercent
        {
            get => effectPercent;
            set => Set(ref effectPercent, EffectKey, value, 0, 100);
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void LoadProcessSettings()
        {
            LastWindowSize = default;
            int legacy = Mathf.Clamp(PlayerPrefs.GetInt(MouseKey, DefaultPercent), MinMousePercent, MaxMousePercent);
            firstMouse = Mathf.Clamp(PlayerPrefs.GetInt(FirstMouseKey, legacy), MinMousePercent, MaxMousePercent);
            thirdMouse = Mathf.Clamp(PlayerPrefs.GetInt(ThirdMouseKey, legacy), MinMousePercent, MaxMousePercent);
            if (PlayerPrefs.HasKey(MouseKey))
            {
                bool migrateFirst = !PlayerPrefs.HasKey(FirstMouseKey);
                bool migrateThird = !PlayerPrefs.HasKey(ThirdMouseKey);
                if (migrateFirst) PlayerPrefs.SetInt(FirstMouseKey, firstMouse);
                if (migrateThird) PlayerPrefs.SetInt(ThirdMouseKey, thirdMouse);
                if (migrateFirst || migrateThird) PlayerPrefs.Save();
            }
            firstFov = Mathf.Clamp(PlayerPrefs.GetInt(FirstFovKey, DefaultFirstFov), MinFirstFov, MaxFov);
            thirdFov = Mathf.Clamp(PlayerPrefs.GetInt(ThirdFovKey, DefaultThirdFov), MinThirdFov, MaxFov);
            shake = Mathf.Clamp(PlayerPrefs.GetInt(ShakeKey, DefaultShakePercent), 0, 100);
            effectPercent = Mathf.Clamp(PlayerPrefs.GetInt(EffectKey, DefaultPercent), 0, 100);
            prefersFirstPerson = PlayerPrefs.GetInt(PerspectiveKey) == 1;
        }

        internal static void ResetCameraDefaults()
        {
            FirstMousePercent = ThirdMousePercent = DefaultPercent;
            FirstFov = DefaultFirstFov;
            ThirdFov = DefaultThirdFov;
            ShakePercent = DefaultShakePercent;
            PrefersFirstPerson = false;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void RestoreDisplay()
        {
            if (Application.isEditor) return;
            foreach (var argument in System.Environment.GetCommandLineArgs())
                if (argument == "-screen-fullscreen" || argument == "-window-mode") return;

            bool fullscreen = PlayerPrefs.GetInt(DisplayKey) == 1;
            if (Screen.fullScreen != fullscreen)
                ApplyDisplay(DisplayMode(fullscreen), new Vector2Int(Screen.width, Screen.height));
        }

        internal static FullScreenMode DisplayMode(bool fullscreen) =>
            fullscreen ? FullScreenMode.FullScreenWindow : FullScreenMode.Windowed;

        internal static void ApplyDisplay(FullScreenMode mode, Vector2Int size) =>
            Screen.SetResolution(size.x, size.y, mode);

        internal static void ConfirmDisplay(bool fullscreen) => Save(DisplayKey, fullscreen ? 1 : 0);

        static void Set(ref int cache, string key, int value, int min, int max)
        {
            cache = Mathf.Clamp(value, min, max);
            Save(key, cache);
        }

        static void Save(string key, int value)
        {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            // The two local fixture peers share Windows PlayerPrefs.
            if (localInputFixture && key is (PerspectiveKey or EffectKey)) return;
#endif
            PlayerPrefs.SetInt(key, value);
            PlayerPrefs.Save();
        }
    }
}
