// T68: saves by itself (after every job, purchase, sleep and each minute) and loads when the game starts.
// Works on phone, computer and in the browser. Test runs (-playtest, -phototour) never load or save.
using System;
using DuneGlider.Courier;
using DuneGlider.Survival;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace DuneGlider.World
{
    public class SaveKeeper : MonoBehaviour
    {
        public const string RealKey = "dune_save_1";

        // T85: the save test uses its own slot, so it can never touch a real game.
        public static bool SaveTest => Array.IndexOf(Environment.GetCommandLineArgs(), "-savetest") >= 0 ||
                                       Array.IndexOf(Environment.GetCommandLineArgs(), "-restarttest") >= 0;
        public static string Key => SaveTest ? "dune_save_test" : ChapterLink.Chapter > 0 ? "dune_save_chapter" : RealKey;

        [Serializable]
        public class SaveData
        {
            public Progress progress = new Progress();
            public float realSeconds;
            public float x, z;
            public float water = 100f, food = 100f;
        }

        public static bool HasSave => !string.IsNullOrEmpty(PlayerPrefs.GetString(Key, ""));

        public float everySeconds = 60f;

        CourierState courier;
        DayNightCycle clock;
        SurvivalMeters meters;
        Health health;
        float next;
        bool dirty, off;
        Vector2 lastSafe;

        public static bool TestRun
        {
            get
            {
                string[] args = Environment.GetCommandLineArgs();
                return Array.IndexOf(args, "-playtest") >= 0 || Array.IndexOf(args, "-phototour") >= 0 ||
                       Array.IndexOf(args, "-accept") >= 0 || Array.IndexOf(args, "-clip") >= 0;
            }
        }

        void Start()
        {
            off = TestRun;
            courier = GetComponent<CourierState>();
            clock = FindAnyObjectByType<DayNightCycle>();
            meters = GetComponent<SurvivalMeters>();
            health = GetComponent<Health>();
            lastSafe = new Vector2(transform.position.x, transform.position.z);
            if (!off) Load();
            if (courier != null) courier.Changed += MarkDirty;
            next = Time.time + everySeconds;
        }

        void OnDestroy()
        {
            if (courier != null) courier.Changed -= MarkDirty;
        }

        void MarkDirty() { dirty = true; }

        void LateUpdate()
        {
            if (off || (!dirty && Time.time < next)) return;
            SaveNow();
        }

        void OnApplicationPause(bool paused) { if (paused) SaveNow(); }

        static float Ground(float x, float z)
        {
            var t = Terrain.activeTerrain;
            return t == null ? 0f : t.SampleHeight(new Vector3(x, 0f, z)) + t.transform.position.y;
        }

        public void SaveNow()
        {
            if (off || UI.GameMenu.OnTitle || courier == null || clock == null || (health != null && health.IsDead)) return;
            dirty = false;
            next = Time.time + everySeconds;
            // Only remember safe places above ground, so nobody loads into a worm or into the guild cellar.
            Vector3 p = transform.position;
            if (p.y > Ground(p.x, p.z) - 3f && SafeZoneQuery.OnSafeRock(p)) lastSafe = new Vector2(p.x, p.z);
            var data = new SaveData
            {
                progress = courier.Data, realSeconds = clock.realSeconds, x = lastSafe.x, z = lastSafe.y,
                water = meters != null ? meters.Water : 100f, food = meters != null ? meters.Food : 100f
            };
            PlayerPrefs.SetString(Key, JsonUtility.ToJson(data));
            PlayerPrefs.Save();
        }

        void Load()
        {
            string json = PlayerPrefs.GetString(Key, "");
            if (string.IsNullOrEmpty(json)) return;
            SaveData data;
            try { data = JsonUtility.FromJson<SaveData>(json); }
            catch (Exception e) { Debug.LogWarning("[Save] could not read the saved game: " + e.Message); return; }
            if (data == null || courier == null) return;
            courier.Restore(data.progress);
            if (clock != null && data.realSeconds > 0f) clock.realSeconds = data.realSeconds;
            if (meters != null) meters.SetMeters(Mathf.Max(20f, data.water), Mathf.Max(20f, data.food));
            var body = GetComponent<CharacterController>();
            if (body != null) body.enabled = false;
            transform.position = new Vector3(data.x, Ground(data.x, data.z) + 1.1f, data.z);
            if (body != null) body.enabled = true;
            lastSafe = new Vector2(data.x, data.z);
            Debug.Log("[Save] loaded chapter " + courier.Data.Chapter + " money " + courier.Money);
        }

        public static void StartOver()
        {
            var keeper = FindAnyObjectByType<SaveKeeper>();
            if (keeper != null) keeper.off = true;   // nothing may write the old game back
            PlayerPrefs.DeleteKey(Key);
            PlayerPrefs.Save();
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
}
