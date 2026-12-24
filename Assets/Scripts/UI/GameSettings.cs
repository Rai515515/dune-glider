// T81: the player's own settings, kept on this device.
using UnityEngine;

namespace DuneGlider.UI
{
    public static class GameSettings
    {
        static bool loaded;
        static float volume = 0.8f, look = 1f;
        static bool shake = true, fps;

        public static float Volume { get { Load(); return volume; } set { volume = Mathf.Clamp01(value); Keep(); } }
        public static float Look { get { Load(); return look; } set { look = Mathf.Clamp(value, 0.3f, 2f); Keep(); } }
        public static bool Shake { get { Load(); return shake; } set { shake = value; Keep(); } }
        public static bool ShowFps { get { Load(); return fps; } set { fps = value; Keep(); } }

        static void Load()
        {
            if (loaded) return;
            loaded = true;
            volume = PlayerPrefs.GetInt("set_volume", 80) / 100f;
            look = PlayerPrefs.GetInt("set_look", 100) / 100f;
            shake = PlayerPrefs.GetInt("set_shake", 1) == 1;
            fps = PlayerPrefs.GetInt("set_fps", 0) == 1;
            AudioListener.volume = volume;
        }

        public static void Apply() { Load(); AudioListener.volume = volume; }

        static void Keep()
        {
            PlayerPrefs.SetInt("set_volume", Mathf.RoundToInt(volume * 100f));
            PlayerPrefs.SetInt("set_look", Mathf.RoundToInt(look * 100f));
            PlayerPrefs.SetInt("set_shake", shake ? 1 : 0);
            PlayerPrefs.SetInt("set_fps", fps ? 1 : 0);
            AudioListener.volume = volume;
        }
    }
}
