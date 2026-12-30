// T85: -restarttest N: the same save checks across real program restarts. tools/runtime-test.sh starts the
// game once per stage (1-5); each stage checks what the one before left behind, sets up the next and closes.
using System.Collections;
using DuneGlider.Courier;
using DuneGlider.World;
using UnityEngine;

namespace DuneGlider.UI
{
    public partial class PlaytestBot
    {
        const string MoneyKey = "dune_test_money";

        public static int RestartStage
        {
            get
            {
                string[] args = System.Environment.GetCommandLineArgs();
                int i = System.Array.IndexOf(args, "-restarttest");
                return i >= 0 && i + 1 < args.Length && int.TryParse(args[i + 1], out int n) ? n : 0;
            }
        }

        bool killAtEnd;    // this stage ends like a crash: the process is killed, not closed

        IEnumerator RestartSteps()
        {
            sky = FindAnyObjectByType<DayNightCycle>();
            yield return new WaitForSecondsRealtime(1f);
            int stage = RestartStage;
            if (stage == 1) yield return Stage1();
            else if (stage == 2) yield return Stage2();
            else if (stage == 3) yield return Stage3();
            else if (stage == 4) yield return Stage4();
            else yield return Stage5();
            yield return new WaitForSecondsRealtime(1.5f);    // the game saves by itself
        }

        IEnumerator Stage1()
        {
            float start = Time.time;
            yield return Idle();
            Rest();
            yield return Press(Target(JobBook.Guild));
            yield return ReadAll();
            Step("restart1_take_first_cargo", courier.HasCargo && courier.CurrentJob.id == JobBook.FirstId, start, "");
        }

        IEnumerator Stage2()
        {
            float start = Time.time;
            bool kept = courier.HasCargo && courier.CurrentJob.id == JobBook.FirstId && courier.Money == 0;
            Step("restart2_cargo_kept", kept, start, "cargo=" + courier.HasCargo);
            start = Time.time;
            yield return Idle();
            Jump(StoryFlow.GuideId);
            yield return Until(() => courier.HasCargo, 45f);
            var families = FindAnyObjectByType<Families>();
            if (families != null)
                for (int i = 0; i < families.people.Length; i++) families.people[i].position = families.gate;
            Rest();
            yield return Deliver(StoryFlow.GuideId);
            yield return Until(() => DialogueBox.Talking, 45f);    // closed during the rescue scene
            Step("restart2_bring_families", delivered && DialogueBox.Talking, start, why);
        }

        IEnumerator Stage3()
        {
            float start = Time.time;
            var families = FindAnyObjectByType<Families>();
            Step("restart3_families_at_gate", families != null && Families.Safe, start, "");
            start = Time.time;
            yield return Until(() => DialogueBox.Talking, 45f);
            yield return ReadAll();
            Step("restart3_scene_replays", Same(ScriptWar2.Rescue) && courier.Data.IsDone("rescue"), start, "lines=" + heard.Count);
            start = Time.time;
            yield return Idle();
            Jump(JobBook.FinalId);
            yield return Until(() => courier.HasCargo, 45f);
            Rest();
            yield return Deliver(JobBook.FinalId);
            PlayerPrefs.SetInt(MoneyKey, courier.Money);
            PlayerPrefs.Save();
            yield return new WaitForSecondsRealtime(3f);
            Step("restart3_ending_started", delivered && ActCard.StoryOpen && courier.Data.endingPending, start, why);
            killAtEnd = true;
        }

        IEnumerator Stage4()
        {
            float start = Time.time;
            yield return Until(() => ActCard.StoryOpen, 30f);
            bool again = ActCard.StoryOpen && courier.Data.endingPending && courier.Money == PlayerPrefs.GetInt(MoneyKey, -1);
            yield return Shot("restart4_ending_again");
            Step("restart4_ending_replays_after_kill", again, start, "money=" + courier.Money);
            start = Time.time;
            Time.timeScale = StoryScale;
            yield return Until(() => !courier.Data.endingPending, 400f);
            Time.timeScale = 1f;
            Step("restart4_ending_watched", !courier.Data.endingPending, start, "");
        }

        IEnumerator Stage5()
        {
            float start = Time.time;
            yield return new WaitForSecondsRealtime(3f);
            bool quiet = courier.Data.finished && !courier.Data.endingPending && !ActCard.StoryOpen &&
                         courier.Money == PlayerPrefs.GetInt(MoneyKey, -1) && DoneCount(JobBook.FinalId) == 1;
            yield return Shot("restart5_free_roam");
            Step("restart5_no_second_ending", quiet, start, "money=" + courier.Money);
            PlayerPrefs.DeleteKey(MoneyKey);
            PlayerPrefs.DeleteKey(SaveKeeper.Key);
        }
    }
}
