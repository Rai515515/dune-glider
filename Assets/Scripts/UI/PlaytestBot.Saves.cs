// T85: -savetest: saving and loading for real, in a test save slot. The scene is loaded again after each case.
using System.Collections;
using DuneGlider.Courier;
using DuneGlider.World;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace DuneGlider.UI
{
    public partial class PlaytestBot
    {
        // The game saves by itself; wait a moment, then load the scene as a new start would.
        IEnumerator Reload()
        {
            Halt();
            yield return new WaitForSecondsRealtime(1.5f);
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            for (int i = 0; i < 3; i++) yield return null;
            Bind();
            sky = FindAnyObjectByType<DayNightCycle>();
            yield return new WaitForSecondsRealtime(1f);
        }

        void Jump(string stepId)
        {
            courier.Data.SkipTo(stepId);
            courier.Earn(0);
        }

        int DoneCount(string id) { return courier.Data.done.FindAll(d => d == id).Count; }

        IEnumerator SaveSteps()
        {
            string real = PlayerPrefs.GetString(SaveKeeper.RealKey, "");
            yield return SaveFirstDelivery();
            yield return SaveEscortAndScene();
            yield return SaveEnding();
            yield return SaveFreeRoam();
            Step("real_save_untouched", PlayerPrefs.GetString(SaveKeeper.RealKey, "") == real, Time.time, "");
            PlayerPrefs.DeleteKey(SaveKeeper.Key);
        }

        IEnumerator SaveFirstDelivery()
        {
            float start = Time.time;
            yield return Idle();
            Rest();
            yield return Press(Target(JobBook.Guild));
            yield return ReadAll();
            bool took = courier.HasCargo;
            yield return Reload();
            bool kept = courier.HasCargo && courier.CurrentJob.id == JobBook.FirstId &&
                        courier.CurrentJob.targetId == JobBook.Rebel && courier.Money == 0;
            Step("save_first_cargo", took && kept, start, "took=" + took + " keptAfterLoad=" + kept);
            start = Time.time;
            Rest();
            yield return Deliver(JobBook.FirstId);
            int money = courier.Money;
            yield return Reload();
            bool same = courier.Act1Done && !courier.HasCargo && courier.Money == money && DoneCount(JobBook.FirstId) == 1;
            Step("save_first_delivered", delivered && same, start, "money=" + courier.Money + " " + why);
        }

        IEnumerator SaveEscortAndScene()
        {
            float start = Time.time;
            yield return Idle();
            Jump(StoryFlow.GuideId);
            yield return Until(() => courier.HasCargo, 45f);
            yield return Reload();
            bool kept = courier.HasCargo && courier.CurrentJob.id == StoryFlow.GuideId;
            Step("save_mid_escort", kept, start, "cargoKept=" + kept);
            start = Time.time;
            var families = FindAnyObjectByType<Families>();
            if (families != null)
                for (int i = 0; i < families.people.Length; i++) families.people[i].position = families.gate;
            Rest();
            yield return Deliver(StoryFlow.GuideId);
            string handed = why;
            yield return Until(() => DialogueBox.Talking, 45f);    // the rescue scene starts by itself
            bool began = DialogueBox.Talking;
            yield return TapInteract();
            yield return Reload();
            bool gate = Families.Safe;
            Step("save_families_stay_at_gate", delivered && gate, start, "atGate=" + gate + " " + handed);
            start = Time.time;
            yield return Until(() => DialogueBox.Talking, 45f);
            bool again = DialogueBox.Talking && !courier.Data.IsDone("rescue");
            yield return ReadAll();
            bool whole = Same(ScriptWar2.Rescue) && courier.Data.IsDone("rescue");
            Step("save_interrupted_scene_replays", began && again && whole, start, "replayed=" + again + " whole=" + whole);
        }

        IEnumerator SaveEnding()
        {
            float start = Time.time;
            yield return Idle();
            Jump(JobBook.FinalId);
            yield return Until(() => courier.HasCargo, 45f);
            Rest();
            yield return Deliver(JobBook.FinalId);
            int money = courier.Money;
            bool first = ActCard.StoryOpen && courier.Data.endingPending;
            int replays = 0;
            for (int i = 0; i < 2; i++)    // closed twice during the film
            {
                yield return new WaitForSecondsRealtime(3f);
                yield return Reload();
                yield return Until(() => ActCard.StoryOpen, 20f);
                if (ActCard.StoryOpen && courier.Data.endingPending && courier.Money == money &&
                    DoneCount(JobBook.FinalId) == 1) replays++;
            }
            yield return Shot("save_ending_again");
            Step("save_ending_replays", delivered && first && replays == 2, start, "replays=" + replays + "/2 " + why);
            start = Time.time;
            Time.timeScale = StoryScale;
            yield return Until(() => !courier.Data.endingPending, 300f);
            Time.timeScale = 1f;
            yield return Reload();
            yield return new WaitForSecondsRealtime(3f);
            bool quiet = !courier.Data.endingPending && !ActCard.StoryOpen && courier.Data.finished && courier.Money == money;
            Step("save_ending_seen_once", quiet, start, "money=" + courier.Money + " film=" + ActCard.StoryOpen);
        }

        IEnumerator SaveFreeRoam()
        {
            float start = Time.time;
            yield return Idle();
            Rest();
            yield return Press(Target(JobBook.Guild));    // the welcome scene
            yield return ReadAll();
            yield return Idle();
            yield return Reload();
            bool free = courier.Data.Chapter == Progress.FreeRoam && StoryFlow.Next(courier.Data) == null;
            Step("save_free_roam", free, start, "chapter=" + courier.Data.Chapter);
        }
    }
}
