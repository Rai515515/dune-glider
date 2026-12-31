// T82: moves the story on: puts people on the stage, starts scenes and hands Sora the story deliveries.
// The order is in Courier/StoryFlow.cs.
using System.Collections;
using System.Collections.Generic;
using DuneGlider.Courier;
using DuneGlider.Player;
using DuneGlider.Survival;
using DuneGlider.UI;
using UnityEngine;

namespace DuneGlider.World
{
    public class StoryTeller : MonoBehaviour
    {
        public float pause = 0.8f;    // s of quiet before something starts by itself

        CourierState courier;
        PlayerInteractor hands;
        Health health;
        SlideController board;
        float quiet, nextThought = 60f;

        void Start()
        {
            courier = GetComponent<CourierState>();
            hands = GetComponent<PlayerInteractor>();
            health = GetComponent<Health>();
            board = GetComponent<SlideController>();
            if (courier == null) { enabled = false; return; }
            courier.Changed += SetStage;
            if (board != null) board.Knocked += courier.Knock;
            SetStage();
        }

        void OnDestroy() { if (courier != null) courier.Changed -= SetStage; }

        void SetStage()
        {
            if (StoryActor.SetStage(courier.Data) && hands != null) hands.Refresh();
        }

        void Update()
        {
            Think();
            // T85: the game was closed during the ending: play it again (nothing is paid twice).
            if (courier.Data.endingPending)
            {
                if (!DialogueBox.IsOpen && (health == null || !health.IsDead)) TheEnd();
                return;
            }
            if (DialogueBox.IsOpen || ActCard.BannerOpen || courier.HasCargo || (health != null && health.IsDead)) { quiet = 0f; return; }
            var step = StoryFlow.Next(courier.Data);
            if (step == null || step.who != null) { quiet = 0f; return; }
            quiet += Time.deltaTime;
            if (quiet < pause) return;
            quiet = 0f;
            if (step.lines != null) { Play(courier, step, null); return; }
            var job = StoryFlow.JobFor(step.id);
            if (job == null) return;
            courier.TakeJob(job);
            Toast.Show("Next: " + JobBook.Title(job), 5f);
        }

        // Sora thinks out loud on long rides.
        void Think()
        {
            if (board == null || !board.IsSliding || DialogueBox.IsOpen || ActCard.BannerOpen) return;
            nextThought -= Time.deltaTime;
            if (nextThought > 0f) return;
            nextThought = Random.Range(90f, 150f);    // s of riding between two thoughts
            Toast.Show("Sora: " + ScriptTrust.Thought(courier.Data, Random.Range(0, 1000)), 5f);
        }

        // Plays the scene this person has for you. False = nothing right now.
        public static bool TryPlay(CourierState courier, string who, GameObject owner)
        {
            var step = StoryFlow.SceneWith(courier.Data, who);
            if (step == null) return false;
            Play(courier, step, owner);
            return true;
        }

        static void Play(CourierState courier, StoryStep step, GameObject owner)
        {
            DialogueBox.Scene(step.lines, step.black, () =>
            {
                if (!courier.Data.IsDone(step.id)) courier.Data.done.Add(step.id);
                courier.Earn(0);    // tells the screen, the stage and the save
                if (step.card != null) ActCard.Show(step.card, 5f);
            }, owner);
            if (step.id == "battle")
            {
                var teller = FindAnyObjectByType<StoryTeller>();
                if (teller != null) teller.StartCoroutine(teller.Battle(courier.transform));
            }
        }

        // P4: while the voices of the battle are heard, the ground shakes, sand is thrown up and drums beat.
        IEnumerator Battle(Transform sora)
        {
            var worm = FindAnyObjectByType<Creatures.BurrowerAI>();
            Sound.Sfx.Play(Sound.Sfx.Roar, 0.5f, 0.8f);
            int beat = 0;
            while (DialogueBox.IsOpen)
            {
                Sound.Sfx.Play(Sound.Sfx.Land, 0.7f, beat++ % 4 == 0 ? 0.6f : 0.85f);
                if (beat % 4 == 0)
                {
                    CameraRig.ThirdPersonCamera.Shake = Mathf.Max(CameraRig.ThirdPersonCamera.Shake, 0.5f);
                    Vector2 off = Random.insideUnitCircle.normalized * Random.Range(12f, 26f);
                    if (worm != null) worm.Spray(sora.position + new Vector3(off.x, 0f, off.y), 30);
                }
                yield return new WaitForSeconds(0.55f);
            }
        }

        // The ending is filmed in the late afternoon; the game goes on in the morning.
        IEnumerator Light()
        {
            var clock = FindAnyObjectByType<DayNightCycle>();
            if (clock == null) yield break;
            clock.SkipRealSeconds(DayClock.RealSecondsUntilHour(clock.realSeconds, 16.6f));
            while (ActCard.Filming) yield return null;
            clock.SkipRealSeconds(DayClock.RealSecondsUntilHour(clock.realSeconds, 7f));
        }

        public static void TheEnd()
        {
            var pages = new List<string>(ScriptEnd.Ending);
            pages.AddRange(ScriptEnd.WeeksLater);
            var film = new FilmMark[pages.Count];
            for (int i = 0; i < film.Length; i++) film[i] = FilmMark.For(i);
            var sora = FindAnyObjectByType<CourierState>();
            ActCard.Story(pages.ToArray(), 7f, film, () => { if (sora != null) sora.EndingShown(); });
            var teller = FindAnyObjectByType<StoryTeller>();
            if (teller != null) teller.StartCoroutine(teller.Light());
        }
    }
}
