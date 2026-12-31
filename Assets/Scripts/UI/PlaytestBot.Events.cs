// T85: things that happen during story deliveries: royal patrol, death, the family escort, the ending film.
using System.Collections;
using DuneGlider.Courier;
using DuneGlider.World;
using UnityEngine;

namespace DuneGlider.UI
{
    public partial class PlaytestBot
    {
        IEnumerator PatrolCheck(string id)
        {
            patrolled = true;    // once: the patrol stays quiet for two minutes after a stop
            float start = Time.time, end = Time.realtimeSinceStartup + 25f;
            var patrol = FindAnyObjectByType<Patrol>();
            if (courier.Money < patrol.fine) courier.Earn(patrol.fine);
            int money = courier.Money;
            while (!DialogueBox.Talking && Time.realtimeSinceStartup < end && !health.IsDead)
            {
                var guard = patrol.transform.GetChild(0).position;
                if (FlatDist(player.transform.position, guard) > 8f) Place(Beside(guard, new Vector3(3f, 0f, 0f)));
                yield return null;
            }
            bool stopped = DialogueBox.Talking;
            yield return ReadAll("patrol_" + id);
            bool guardSpoke = heard.Count > 0 && heard[0] == "State your cargo.";
            int fine = money - courier.Money;
            Step("patrol_" + id, stopped && guardSpoke && fine == patrol.fine && courier.HasCargo, start,
                "stopped=" + stopped + " fine=" + fine + " cargo=" + courier.HasCargo);
        }

        IEnumerator DeathKeepsCargo()
        {
            float start = Time.time;
            string job = courier.HasCargo ? courier.CurrentJob.id : "-";
            int money = courier.Money;
            health.Kill();
            yield return Until(() => !health.IsDead, 30f);
            yield return new WaitForSecondsRealtime(0.5f);
            bool kept = !health.IsDead && courier.HasCargo && courier.CurrentJob.id == job && courier.Money == money;
            Step("death_keeps_cargo", kept, start, "job=" + job + " money=" + courier.Money);
        }

        // On foot: the families only move while Sora's light is near them.
        IEnumerator Escort()
        {
            float start = Time.time;
            var families = FindAnyObjectByType<Families>();
            yield return Press(Target(StoryFlow.Quarry));
            yield return ReadAll("escort_without_families");
            bool blocked = courier.HasCargo && heard.Count > 0 && heard[0] == "Where are the families?";
            Time.timeScale = 1f;
            var first = families.people[0];
            Vector3 way = Flat(families.gate - first.position).normalized;
            float whole = FlatDist(first.position, families.gate), end = Time.realtimeSinceStartup + 300f;
            int deaths = 0;
            bool killed = accept, keptAfterDeath = accept;    // the forced death is only for the test run
            yield return Reach(Beside(first.position, way * 3f));
            while (!Families.Safe && Time.realtimeSinceStartup < end)
            {
                if (!killed && FlatDist(first.position, families.gate) < whole * 0.5f)
                {
                    killed = true;
                    Halt();
                    health.Kill();
                    yield return Until(() => !health.IsDead, 30f);
                    keptAfterDeath = courier.HasCargo && courier.CurrentJob.id == StoryFlow.GuideId;
                    Place(Beside(first.position, way * 3f));
                }
                else if (health.IsDead)
                {
                    deaths++;
                    Halt();
                    yield return Until(() => !health.IsDead, 30f);
                    Place(Beside(first.position, way * 3f));
                }
                float far = 0f;
                Transform straggler = first;
                foreach (var p in families.people)
                {
                    float d = FlatDist(p.position, player.transform.position);
                    if (d > far) { far = d; straggler = p; }
                }
                Vector3 ahead = Flat(families.gate - player.transform.position);
                if (far > families.seesLight - 2f) yield return Reach(Beside(straggler.position, way * 3f));    // go back for them
                else if (ahead.magnitude > 2f)    // GoTo gets itself unstuck
                    yield return GoTo(player.transform.position + ahead.normalized * Mathf.Min(6f, ahead.magnitude), 1f, 5f);
                else Halt();
                yield return null;
            }
            Halt();
            yield return Shot("escort_at_gate");
            Time.timeScale = Scale;
            Step("family_escort", blocked && Families.Safe && killed && keptAfterDeath, start,
                "blockedWithoutThem=" + blocked + " safe=" + Families.Safe + " midwayDeathKeptCargo=" + keptAfterDeath +
                " wormDeaths=" + deaths + " fromGate=" + FromGate(families));
        }

        static string FromGate(Families families)
        {
            string s = "";
            foreach (var p in families.people) s += FlatDist(p.position, families.gate).ToString("0") + "m ";
            return s;
        }

        IEnumerator Ending()
        {
            float start = Time.time, end = Time.realtimeSinceStartup + 300f;
            bool rolling = ActCard.StoryOpen && courier.Data.finished && courier.Data.endingPending;
            int money = courier.Money, pages = 0;
            string last = null;
            while (courier.Data.endingPending && Time.realtimeSinceStartup < end)
            {
                string now = ActCard.CurrentText;
                if (now != null && now != last)
                {
                    last = now;
                    pages++;
                    yield return new WaitForSecondsRealtime(0.6f);
                    yield return Shot("ending_" + pages.ToString("00"));
                }
                yield return null;
            }
            int expected = ScriptEnd.Ending.Length + ScriptEnd.WeeksLater.Length;
            bool finished = !courier.Data.endingPending;
            Step("ending_film", rolling && finished && pages >= expected - 1 && courier.Money == money, start,
                "rolling=" + rolling + " pages=" + pages + "/" + expected + " finished=" + finished);
        }
    }
}
