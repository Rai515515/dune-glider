// T81: the title screen, the pause menu, settings, "how to ride" and credits.
// The game world keeps living behind it. The clock is held only on the title screen; a pause does not stop it
// (GAME_PLAN: the clock never pauses).
using System.Collections.Generic;
using DuneGlider.CameraRig;
using DuneGlider.Courier;
using DuneGlider.Player;
using DuneGlider.Sound;
using DuneGlider.Survival;
using DuneGlider.World;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace DuneGlider.UI
{
    [DefaultExecutionOrder(-60)]
    public class GameMenu : MonoBehaviour
    {
        enum Page { None, Title, Pause, Settings, Help, Credits, NewGame }

        class Item
        {
            public string label, note, icon;
            public System.Action pick;
            public System.Func<float> amount;          // 0..1 = a slider
            public System.Action<int> step;            // left or right
            public System.Func<string> value;          // text on the right
        }

        const float SunsetHour = 18.05f;               // the light on the title screen

        static readonly string[] Opening =
        {
            "The royals banned the Powder of Petals, because it heals what nothing else can.",
            "The worms smell it through the sand. No rider outruns them. Only rock is safe.",
            "You are Sora, a courier. Somebody out there is waiting."
        };

        static GameMenu instance;
        static bool skipTitle, opening;

        Page page = Page.None;
        readonly List<Page> trail = new List<Page>();
        readonly List<Item> items = new List<Item>();
        int index;
        float openedAt, movedAt, lockedFor, pageAt;
        int openedFrame;
        bool held;
        float heldClock, heldWater, heldFood;

        PlayerInputReader input;
        CourierState courier;
        DayNightCycle clock;
        SurvivalMeters meters;
        Transform player;

        public static bool IsOpen => instance != null && instance.page != Page.None;
        public static bool OnTitle => instance != null && instance.held;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Boot()
        {
            GameSettings.Apply();
            if (instance != null || SaveKeeper.TestRun) return;
            var go = new GameObject("GameMenu");
            DontDestroyOnLoad(go);
            instance = go.AddComponent<GameMenu>();
            instance.useGUILayout = false;
            SceneManager.sceneLoaded += (scene, mode) => { if (instance != null) instance.Begin(); };
            string url = Application.absoluteURL;
            // The automatic test starts in the game, unless it asks for the title.
            skipTitle = !string.IsNullOrEmpty(url) && url.Contains("dunetest") && !url.Contains("dunetitle");
            instance.Begin();
        }

        void Begin()
        {
            var motor = FindAnyObjectByType<PlayerMotor>();
            player = motor != null ? motor.transform : null;
            courier = FindAnyObjectByType<CourierState>();
            clock = FindAnyObjectByType<DayNightCycle>();
            meters = FindAnyObjectByType<SurvivalMeters>();
            input = FindAnyObjectByType<PlayerInputReader>();
            held = false;
            page = Page.None;
            trail.Clear();
            if (player == null || courier == null || clock == null) return;
            if (skipTitle)
            {
                skipTitle = false;
                if (opening) ActCard.Story(Opening, 5.2f);
                opening = false;
                return;
            }
            held = true;
            heldClock = -1f;
            Go(Page.Title);
        }

        // ---- pages ----
        void Go(Page next, bool back = false)
        {
            if (!back && page != Page.None) trail.Add(page);
            if (page == Page.None) openedAt = Ui.Now;
            page = next;
            pageAt = movedAt = Ui.Now;
            openedFrame = Time.frameCount;
            index = 0;
            Fill();
            if (!PlayerInputReader.TouchMode) Cursor.lockState = next == Page.None ? CursorLockMode.Locked : CursorLockMode.None;
            lockedFor = 0f;
        }

        void Back()
        {
            Sfx.Play(Sfx.Tick, 0.25f);
            if (trail.Count == 0)
            {
                if (page != Page.Title) Leave();
                return;
            }
            var last = trail[trail.Count - 1];
            trail.RemoveAt(trail.Count - 1);
            Go(last, true);
        }

        // Into the game.
        void Leave()
        {
            trail.Clear();
            if (held) Release();
            Go(Page.None, true);
            DialogueBox.ClosedFrame = Time.frameCount;
        }

        void Release()
        {
            held = false;
            if (heldClock < 0f) return;
            if (clock != null) clock.realSeconds = heldClock;
            if (meters != null) meters.SetMeters(heldWater, heldFood);
        }

        public static void Pause()
        {
            if (instance == null || DialogueBox.IsOpen || instance.player == null) return;
            var life = instance.player.GetComponent<Health>();
            if (life != null && life.IsDead) return;
            Sfx.Play(Sfx.Open, 0.4f);
            instance.Go(Page.Pause);
        }

        void Fill()
        {
            items.Clear();
            switch (page)
            {
                case Page.Title:
                    if (SaveKeeper.HasSave)
                        Add("Continue", "play", Leave, (courier.Data.Chapter > 3 ? "Free roam" : "Chapter " + courier.Data.Chapter) + "   Day " + DayClock.DayNumber(heldClock < 0f ? clock.realSeconds : heldClock) + "   " + courier.Money + " coins");
                    Add("New journey", "board", () => { if (SaveKeeper.HasSave) Go(Page.NewGame); else StartNew(); });
                    Add("How to ride", "book", () => Go(Page.Help));
                    Add("Settings", "gear", () => Go(Page.Settings));
                    Add("Credits", "quill", () => Go(Page.Credits));
                    break;
                case Page.Pause:
                    Add("Ride on", "play", Leave);
                    Add("How to ride", "book", () => Go(Page.Help));
                    Add("Settings", "gear", () => Go(Page.Settings));
                    Add("Save and leave", "leave", SaveAndLeave);
                    break;
                case Page.NewGame:
                    Add("Keep my journey", "check", Back);
                    Add("Begin again", "skull", StartNew);
                    break;
                case Page.Settings:
                    items.Add(new Item { label = "Sound", icon = "sound", amount = () => GameSettings.Volume, step = d => GameSettings.Volume += d * 0.1f });
                    items.Add(new Item { label = "Look speed", icon = "compass", amount = () => (GameSettings.Look - 0.3f) / 1.7f, step = d => GameSettings.Look += d * 0.17f });
                    Switch("Camera shake", "devil", () => GameSettings.Shake, on => GameSettings.Shake = on);
                    Switch("Show frame rate", "speed", () => GameSettings.ShowFps, on => GameSettings.ShowFps = on);
                    if (!Application.isMobilePlatform) Switch("Full screen", "plus", () => Screen.fullScreen, on => Screen.fullScreen = on);
                    Add("Back", "leave", Back);
                    break;
                default:
                    Add("Back", "leave", Back);
                    break;
            }
        }

        void Add(string label, string icon, System.Action pick, string note = null)
        {
            items.Add(new Item { label = label, icon = icon, pick = pick, note = note });
        }

        void Switch(string label, string icon, System.Func<bool> get, System.Action<bool> set)
        {
            items.Add(new Item { label = label, icon = icon, value = () => get() ? "On" : "Off", pick = () => set(!get()), step = d => set(!get()) });
        }

        void StartNew()
        {
            skipTitle = opening = true;
            held = false;
            page = Page.None;
            trail.Clear();
            if (!PlayerInputReader.TouchMode) Cursor.lockState = CursorLockMode.Locked;
            SaveKeeper.StartOver();
        }

        void SaveAndLeave()
        {
            var save = FindAnyObjectByType<SaveKeeper>();
            if (save != null) save.SaveNow();
            page = Page.None;
            trail.Clear();
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        // ---- every frame ----
        void Update()
        {
            if (held) HoldTheWorld();
            if (page == Page.None) { WatchForPause(); return; }
            if (Time.frameCount <= openedFrame + 1) return;
            Navigate();
        }

        // A low evening sun over Sora's home while the title is up. SaveKeeper does not save meanwhile.
        void HoldTheWorld()
        {
            if (clock == null) return;
            if (heldClock < 0f)
            {
                if (Time.timeSinceLevelLoad < 0.05f) return;      // SaveKeeper loads in its Start
                heldClock = clock.realSeconds;
                heldWater = meters != null ? meters.Water : 100f;
                heldFood = meters != null ? meters.Food : 100f;
                if (page == Page.Title) Fill();
            }
            clock.realSeconds = DayClock.RealSecondsUntilHour(0f, SunsetHour);
            if (player == null) return;
            float t = Time.time * 0.035f;
            Vector3 feet = player.position + Vector3.down * 0.95f;
            float around = player.eulerAngles.y * Mathf.Deg2Rad + 0.55f + Mathf.Sin(t) * 0.5f;
            Vector3 away = new Vector3(Mathf.Sin(around), 0f, Mathf.Cos(around));
            Vector3 eye = feet + away * 5.2f + Vector3.up * 1.15f;
            var land = Terrain.activeTerrain;
            if (land != null) eye.y = Mathf.Max(eye.y, land.SampleHeight(eye) + land.transform.position.y + 0.5f);
            // Sora stands to the right; the name and the menu are on the left.
            Vector3 left = Vector3.Cross(-away, Vector3.up);
            ThirdPersonCamera.Shot(eye, feet + Vector3.up * 1.35f + left * 1.35f, 46f, 100f);
        }

        // Esc, P, or the browser taking the mouse back.
        void WatchForPause()
        {
            if (player == null || DialogueBox.IsOpen) { lockedFor = 0f; return; }
            bool want = input != null && input.PausePressed;
            if (!PlayerInputReader.TouchMode)
            {
                if (Cursor.lockState == CursorLockMode.Locked) lockedFor += Time.unscaledDeltaTime;
                else { if (lockedFor > 1.5f) want = true; lockedFor = 0f; }
            }
            if (want) Pause();
        }

        void Navigate()
        {
            var touch = Touchscreen.current;
            if (touch != null && touch.primaryTouch.press.wasPressedThisFrame) { Press(touch.primaryTouch.position.ReadValue()); return; }
            var mouse = Mouse.current;
            if (mouse != null)
            {
                Vector2 at = mouse.position.ReadValue();
                int over = ItemAt(at);
                if (over >= 0 && over != index && mouse.delta.ReadValue().sqrMagnitude > 0f) Move(over);
                if (mouse.leftButton.wasPressedThisFrame) { Press(at); return; }
            }
            int step = 0, side = 0;
            bool pick = false, back = false;
            var k = Keyboard.current;
            if (k != null)
            {
                if (k.wKey.wasPressedThisFrame || k.upArrowKey.wasPressedThisFrame) step = -1;
                if (k.sKey.wasPressedThisFrame || k.downArrowKey.wasPressedThisFrame) step = 1;
                if (k.aKey.wasPressedThisFrame || k.leftArrowKey.wasPressedThisFrame) side = -1;
                if (k.dKey.wasPressedThisFrame || k.rightArrowKey.wasPressedThisFrame) side = 1;
                pick = k.enterKey.wasPressedThisFrame || k.eKey.wasPressedThisFrame || k.spaceKey.wasPressedThisFrame;
                back = k.escapeKey.wasPressedThisFrame || k.qKey.wasPressedThisFrame || k.pKey.wasPressedThisFrame;
            }
            var pad = Gamepad.current;
            if (pad != null)
            {
                if (pad.dpad.up.wasPressedThisFrame) step = -1;
                if (pad.dpad.down.wasPressedThisFrame) step = 1;
                if (pad.dpad.left.wasPressedThisFrame) side = -1;
                if (pad.dpad.right.wasPressedThisFrame) side = 1;
                pick |= pad.buttonSouth.wasPressedThisFrame;
                back |= pad.buttonEast.wasPressedThisFrame || pad.startButton.wasPressedThisFrame;
            }
            if (step != 0) Move((index + step + items.Count) % items.Count);
            var item = items[index];
            if (side != 0 && item.step != null) { item.step(side); Sfx.Play(Sfx.Tick, 0.25f); }
            if (pick) Choose(index);
            else if (back) Back();
        }

        public static bool AnyPress()
        {
            var k = Keyboard.current;
            var m = Mouse.current;
            var t = Touchscreen.current;
            return (k != null && (k.eKey.wasPressedThisFrame || k.spaceKey.wasPressedThisFrame || k.enterKey.wasPressedThisFrame)) ||
                   (m != null && m.leftButton.wasPressedThisFrame) || (t != null && t.primaryTouch.press.wasPressedThisFrame) ||
                   (Gamepad.current != null && Gamepad.current.buttonSouth.wasPressedThisFrame);
        }

        void Move(int to)
        {
            index = to;
            movedAt = Ui.Now;
            Sfx.Play(Sfx.Tick, 0.16f);
        }

        void Choose(int i)
        {
            index = i;
            Sfx.Play(Sfx.Open, 0.3f);
            if (items[i].pick != null) items[i].pick();
            else if (items[i].step != null) items[i].step(1);
        }

        void Press(Vector2 screen)
        {
            int i = ItemAt(screen);
            if (i < 0) return;
            index = i;
            movedAt = Ui.Now;
            var item = items[i];
            if (item.amount == null) { Choose(i); return; }
            Rect bar = Slider(ItemRect(i));
            float x = screen.x / Ui.Scale;
            float want = Mathf.Clamp01((x - bar.x) / bar.width), now = item.amount();
            // Tap on the bar to set it.
            for (int n = 0; n < 12 && Mathf.Abs(want - item.amount()) > 0.051f; n++) item.step(want > now ? 1 : -1);
            Sfx.Play(Sfx.Coin, 0.4f);
        }

        // ---- places on the screen ----
        Rect Box()
        {
            float w = page == Page.Pause || page == Page.NewGame ? 520f : Mathf.Min(Ui.Width - 60f, 860f);
            float h = page == Page.Pause ? 470f : page == Page.NewGame ? 390f : 610f;
            return new Rect((Ui.Width - w) * 0.5f, (720f - h) * 0.5f, w, h);
        }

        Rect ItemRect(int i)
        {
            if (page == Page.Title)
            {
                float first = items.Count > 4 ? 318f : 344f;
                return new Rect(74f, first + i * 63f, 372f, 55f);
            }
            Rect b = Box();
            if (page == Page.Help || page == Page.Credits) return new Rect(b.x + b.width * 0.5f - 110f, b.yMax - 78f, 220f, 48f);
            float top = page == Page.NewGame ? 206f : 146f;
            return new Rect(b.x + 44f, b.y + top + i * 66f, b.width - 88f, 56f);
        }

        static Rect Slider(Rect r) { return new Rect(r.xMax - 330f, r.y, 300f, r.height); }

        int ItemAt(Vector2 screen)
        {
            Vector2 p = new Vector2(screen.x, Screen.height - screen.y) / Ui.Scale;
            for (int i = 0; i < items.Count; i++) if (ItemRect(i).Contains(p)) return i;
            return -1;
        }

        // ---- drawing ----
        void OnGUI()
        {
            if (page == Page.None || !Ui.Painting) return;
            GUI.depth = -20;
            if (held) Backdrop();
            if (page == Page.Title) TitlePage();
            else Window();
            Ui.Alpha = 1f;
            Ui.Shift = Vector2.zero;
        }

        void Backdrop()
        {
            float width = Ui.Width, a = Ui.Ease(openedAt, 1.6f);
            for (int i = 0; i < 2; i++) Ui.Image("fade_side", new Rect(0f, 0f, width * 0.66f, 720f), new Color(0.03f, 0.035f, 0.09f, 0.8f));
            Ui.Vignette(new Color(0.03f, 0.03f, 0.08f, 0.55f));
            Ui.Band(new Rect(0f, 690f, width, 30f));
            if (a < 1f) Ui.Fill(new Rect(0f, 0f, width, 720f), new Color(0.02f, 0.02f, 0.05f, 1f - a));
        }

        void TitlePage()
        {
            float since = Ui.Now - openedAt, name = Ui.Ease(openedAt + 0.35f, 1f);
            Ui.Alpha = name;
            Ui.Shift = new Vector2(-40f * (1f - name), 0f);
            Ui.Image("logo", new Rect(40f, 20f, 580f, 580f * 0.46f), Color.white);
            for (int i = 0; i < items.Count; i++)
            {
                float come = Ui.Ease(openedAt + 0.75f + i * 0.09f, 0.5f);
                Ui.Alpha = come;
                Ui.Shift = new Vector2(-34f * (1f - come), 0f);
                Row(i, 27f);
            }
            Ui.Alpha = Mathf.Clamp01(since - 1.5f);
            Ui.Shift = Vector2.zero;
            string hint = PlayerInputReader.TouchMode ? "Best with the phone held sideways and the sound on" : "W and S to move, Enter to choose. Best with the sound on";
            Ui.Text(new Rect(76f, 656f, 700f, 26f), hint, Face.Body, 17f, Ui.Fade(Ui.Ivory, 0.75f));
        }

        void Window()
        {
            float ease = Ui.Ease(pageAt, 0.3f);
            Ui.Fill(new Rect(0f, 0f, Ui.Width, 720f), new Color(0.02f, 0.02f, 0.06f, held ? 0.35f : 0.6f));
            Ui.Alpha = ease;
            Ui.Shift = new Vector2(0f, 22f * (1f - ease));
            Rect b = Box();
            Ui.Panel(b);
            string title = page == Page.Pause ? "Resting" : page == Page.Settings ? "Settings" : page == Page.Help ? "How to ride" :
                page == Page.Credits ? "Credits" : "Begin again?";
            Ui.Text(new Rect(b.x, b.y + 24f, b.width, 56f), title, Face.Head, 42f, Ui.Brass, TextAnchor.MiddleCenter);
            Ui.Band(new Rect(b.x + 32f, b.y + 96f, b.width - 64f, 24f));
            if (page == Page.Help) Help(b);
            if (page == Page.Credits) Credits(b);
            if (page == Page.NewGame)
                Ui.Text(new Rect(b.x + 50f, b.y + 132f, b.width - 100f, 64f), "Your money, gear and story will be gone. This cannot be undone.", Face.Body, 22f, Ui.Ivory, TextAnchor.MiddleCenter, true);
            for (int i = 0; i < items.Count; i++) Row(i, 25f);
            if (page == Page.Pause)
                Ui.Text(new Rect(b.x, b.yMax - 50f, b.width, 24f), "The sun does not wait.   " + Mathf.RoundToInt(DebugHud.Fps) + " FPS",
                    Face.Bold, 17f, Ui.Fade(Ui.Ivory, 0.65f), TextAnchor.MiddleCenter);
        }

        void Row(int i, float size)
        {
            Rect r = ItemRect(i);
            var item = items[i];
            bool on = i == index;
            if (on)
            {
                float go = Ui.Ease(movedAt, 0.18f);
                Ui.Plate(new Rect(r.x, r.y, r.width * (0.9f + 0.1f * go), r.height), Ui.Madder, 11f);
                Ui.Edge(new Rect(r.x, r.y, r.width * (0.9f + 0.1f * go), r.height), Ui.Brass, 11f);
            }
            else Ui.Plate(r, Ui.Fade(page == Page.Title ? Ui.Ink : Ui.Indigo, page == Page.Title ? 0.72f : 0.8f), 11f);
            float mid = r.y + r.height * 0.5f;
            Ui.Icon(item.icon, r.x + 33f, mid, 34f, on ? Ui.Ivory : Ui.Brass);
            bool two = !string.IsNullOrEmpty(item.note);
            Ui.Text(new Rect(r.x + 66f, r.y - (two ? 9f : 0f), r.width, r.height), item.label, Face.Head, two ? size - 2f : size, Ui.Ivory);
            if (two) Ui.Text(new Rect(r.x + 67f, r.y + 14f, r.width, r.height), item.note, Face.Bold, 15.5f, Ui.Fade(Ui.Ivory, 0.85f));
            if (item.value != null)
                Ui.Text(new Rect(r.xMax - 130f, r.y, 100f, r.height), item.value(), Face.Head, size - 2f, item.value() == "On" ? Ui.Brass : Ui.Fade(Ui.Ivory, 0.6f), TextAnchor.MiddleRight);
            if (item.amount == null) return;
            Rect bar = Slider(r);
            float v = Mathf.Clamp01(item.amount());
            Ui.Plate(new Rect(bar.x, mid - 5f, bar.width, 10f), Ui.Fade(Ui.Ink, 0.9f), 4f);
            if (v > 0.03f) Ui.Plate(new Rect(bar.x, mid - 5f, bar.width * v, 10f), Ui.Brass, 4f);
            Ui.Icon("diamond", bar.x + bar.width * v, mid, 32f, Ui.Ivory);
        }

        static readonly string[] touchHelp =
        {
            "board", "Board", "Step on the engine board. It drives by itself.",
            "compass", "Left thumb", "Steer. Pull down to brake and stop.",
            "boost", "Boost", "Hold it. The bar fills again when you let go.",
            "hop", "Hop", "Jump. Press again in the air for a backflip.",
            "use", "Use", "Talk, open doors, drink, sleep.",
            "worm", "Worms", "They hear noise and smell powder. Only rock saves you."
        };
        static readonly string[] keyHelp =
        {
            "board", "C", "Step on the engine board. It drives by itself.",
            "compass", "A  D  S", "Steer left and right. S brakes and stops.",
            "boost", "Shift", "Hold to boost. The bar fills again when you let go.",
            "hop", "Space", "Jump. Press again in the air for a backflip.",
            "use", "E", "Talk, open doors, drink, sleep.",
            "worm", "Worms", "They hear noise and smell powder. Only rock saves you."
        };

        static void Help(Rect b)
        {
            string[] help = PlayerInputReader.TouchMode ? touchHelp : keyHelp;
            for (int i = 0; i < help.Length; i += 3)
            {
                int n = i / 3;
                float w = (b.width - 88f) * 0.5f, x = b.x + 40f + (n % 2) * (w + 10f), y = b.y + 142f + (n / 2) * 126f;
                Ui.Plate(new Rect(x, y, w, 114f), Ui.Fade(Ui.Indigo, 0.7f), 11f);
                bool worm = help[i] == "worm";
                Ui.Image(worm ? "disc_on" : "disc", new Rect(x + 12f, y + 18f, 78f, 78f), Color.white);
                Ui.Icon(help[i], x + 51f, y + 57f, 46f, worm ? Ui.Ivory : Ui.Brass);
                Ui.Text(new Rect(x + 104f, y + 12f, w - 116f, 30f), help[i + 1], Face.Head, 23f, Ui.Brass);
                Ui.Text(new Rect(x + 104f, y + 42f, w - 116f, 64f), help[i + 2], Face.Body, 19f, Ui.Ivory, TextAnchor.UpperLeft, true);
            }
        }

        static void Credits(Rect b)
        {
            float y = b.y + 150f;
            Line(b, ref y, "A game by Rahul", 30f, Ui.Ivory);
            Line(b, ref y, "Code and 3D models made with Claude", 22f, Ui.Ivory);
            y += 14f;
            Ui.Ornament(b.x + b.width * 0.5f, y + 8f, 420f, Ui.Fade(Ui.Brass, 0.8f));
            y += 30f;
            Line(b, ref y, "Body movements: Quaternius, Universal Animation Library (CC0)", 19f, Ui.Fade(Ui.Ivory, 0.85f));
            Line(b, ref y, "Icons: game-icons.net by Lorc, Delapouite and contributors (CC BY 3.0), some redrawn", 19f, Ui.Fade(Ui.Ivory, 0.85f));
            Line(b, ref y, "Letters: Reem Kufi, Alegreya Sans, Rakkas (SIL Open Font License)", 19f, Ui.Fade(Ui.Ivory, 0.85f));
            Line(b, ref y, "Made with Unity", 19f, Ui.Fade(Ui.Ivory, 0.85f));
        }

        static void Line(Rect b, ref float y, string text, float size, Color c)
        {
            Ui.Text(new Rect(b.x + 40f, y, b.width - 80f, size * 1.4f), text, size > 24f ? Face.Head : Face.Body, size, c, TextAnchor.MiddleCenter);
            y += size * 1.75f;
        }
    }
}
