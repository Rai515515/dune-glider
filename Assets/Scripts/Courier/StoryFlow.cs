// T82: the order of the story after the six trust deliveries: scenes and story deliveries, one after the other.
// Rahul: words are in the Script*.cs files, pay and places of the war deliveries are in WarJobs below.
using System.Collections.Generic;

namespace DuneGlider.Courier
{
    public class StoryStep
    {
        public string id;
        public int chapter;
        public string who;        // the person you talk to (JobBook id); null = it starts by itself
        public string[] lines;    // null = this step is a delivery (see JobBook ids)
        public string goal;       // shown on the screen while this step waits for you
        public string card;       // big message afterwards
        public bool black;        // told on a black screen (far away from Sora)
    }

    public static class StoryFlow
    {
        public const string Outpost = "outpost", Field = "field", Evac = "evac", Quarry = "quarry", West = "west", Centre = "centre",
            Stranded = "stranded", GuideId = "war_guide", LanternId = "war_lantern";

        static StoryStep Scene(int chapter, string id, string who, string[] lines, string goal, string card = null, bool black = false)
        {
            return new StoryStep { id = id, chapter = chapter, who = who, lines = lines, goal = goal, card = card, black = black };
        }

        static StoryStep Run(int chapter, string id) { return new StoryStep { id = id, chapter = chapter }; }

        static string[] Join(params string[][] parts)
        {
            var all = new List<string>();
            foreach (var p in parts) all.AddRange(p);
            return all.ToArray();
        }

        public static readonly StoryStep[] Steps =
        {
            Scene(3, "palace", null, ScriptTruth.Palace, null, null, true),
            Scene(3, "truth", JobBook.Guild, ScriptTruth.Truth, "Warn Ruggerd at the guild"),
            Scene(3, "council", JobBook.Rebel, ScriptTruth.Council, "Meet Victoria at the rebel camp",
                "ACT 2 COMPLETE\nThe courier has chosen his side"),

            Scene(4, "ultimatum", JobBook.Hessa, ScriptWar.Ultimatum, "Royal soldiers are at the outskirts. Go to Hessa"),
            Scene(4, "prepare", JobBook.Guild, Join(ScriptWar.Prepare, ScriptWar.SupplyOffer), "Prepare with Ruggerd at the guild",
                "THE WAR FOR THE ROADS\nKeep the old road open"),
            Run(4, "supply_run"),
            Scene(4, "causeway", null, ScriptWar.Causeway, null),
            Run(4, "war_medic"),
            Run(4, "war_message"),
            Run(4, "war_quarry"),
            Run(4, "war_return"),
            Scene(4, "held", null, Join(ScriptWar.Held, ScriptWar.WormAttack), null),
            Run(4, "war_lantern"),
            Run(4, GuideId),
            Scene(4, "rescue", null, ScriptWar2.Rescue, null),
            Scene(4, "regent", null, ScriptWar2.RegentArrives, null),
            Scene(4, "battle", null, ScriptWar2.Battle, null),
            Run(4, "war_crate"),
            Scene(4, "won", null, new[]
            {
                "|The rebels push the royal army back from the causeway.",
                "|The Regent retreats towards the royal city."
            }, null, "ACT 3 COMPLETE\nThe causeway is held"),

            Scene(5, "plan", JobBook.Rebel, ScriptEnd.Plan, "Plan the last shipment at the rebel camp"),
            Run(5, "last_south"),
            Run(5, "last_quarry"),
            Run(5, "last_west"),
            Run(5, JobBook.FinalId),

            Scene(6, JobBook.WelcomeId, JobBook.Guild, ScriptEnd.WelcomeBack, "Ruggerd has the board ready at the guild")
        };

        public static int IndexOf(string id)
        {
            for (int i = 0; i < Steps.Length; i++) if (Steps[i].id == id) return i;
            return -1;
        }

        // What comes next in the story, or null (still earning trust, or everything is done).
        public static StoryStep Next(Progress p)
        {
            if (p == null || !p.act1Done) return null;
            if (!p.finished)
                for (int g = 0; g < Progress.Groups; g++)
                    if (p.StoryRuns(g) < Progress.TrustForChapter3) return null;
            foreach (var s in Steps)
            {
                if (p.finished && s.chapter < 6) continue;      // also for games finished before T82
                if (!p.IsDone(s.id)) return s;
            }
            return null;
        }

        // The scene this person has for you right now, or null.
        public static StoryStep SceneWith(Progress p, string who)
        {
            var s = Next(p);
            return s != null && s.lines != null && s.who != null && s.who == who && !p.hasJob ? s : null;
        }

        // Someone who should be on the stage in the given steps only.
        public static bool OnStage(Progress p, string[] steps)
        {
            if (steps == null || steps.Length == 0) return true;
            var s = Next(p);
            return s != null && System.Array.IndexOf(steps, s.id) >= 0;
        }

        // From one step on, until another one (null = for good). Used by things that come and go with the story.
        public static bool Between(Progress p, string from, string until)
        {
            var next = Next(p);
            int now = p.finished ? IndexOf(JobBook.WelcomeId) : next != null ? IndexOf(next.id) : -1;
            return now >= IndexOf(from) && (string.IsNullOrEmpty(until) || now < IndexOf(until));
        }

        static DeliveryJob War(string id, string from, string to, string cargo, int pay, float pull, params string[] done)
        {
            return JobBook.Make(id, from, to, cargo, pay, -1, pull, null, new string[0], done);
        }

        // The deliveries of the war and the last shipment. They are handed to Sora by the scene before them.
        public static DeliveryJob JobFor(string id)
        {
            switch (id)
            {
                case "supply_run":
                    return War(id, JobBook.Guild, Outpost, "food and bandages", 220, 0f, ScriptWar.SupplyDone);
                case "war_medic":
                    return War(id, Outpost, Field, "medicine", 40, 1f,
                        "Healer|Put it here. Quickly.", "Sora|How many are hurt?",
                        "Healer|Fewer than there would be without you. Hessa is moving the families. She has to know the road still holds.");
                case "war_message":
                    return War(id, Field, Evac, "message", 40, 0f,
                        "Hessa|Tell me the road is open.", "Sora|It is. For now.",
                        "Hessa|Then we keep walking. Ask the Elder for the quarry route. If the causeway falls, it is all we have.");
                case "war_quarry":
                    return War(id, Evac, JobBook.Elder, "request for the quarry route", 40, 0f,
                        "Elder Lincon|The quarry route. Nobody has asked for it in my lifetime.", "Sora|Hessa is asking now.",
                        "Elder Lincon|Then my people will open it. Go back to Victoria before the soldiers close the road.");
                case "war_return":
                    return War(id, JobBook.Elder, JobBook.Rebel, "Elder's answer", 40, 0f,
                        "Sora|The Elder is with us. The quarry route is ours.");
                case "war_lantern":
                    return War(id, JobBook.Rebel, Stranded, "guide lantern", 40, 1f,
                        "Mother|We saw the sand move. We can't cross that.", "Sora|You can. Follow the light, and stay close to me.");
                case GuideId:
                    return War(id, Stranded, Quarry, "last families", 60, 1f,
                        "Sora|Follow the light! Stay on the stone!", "Elder Lincon|The gate is moving. Bring them through!");
                case "war_crate":
                    return War(id, Quarry, Outpost, "last crate of medicine", 60, 1.2f,
                        "Rebel Soldier|The crate! He got through!", "Victoria|Then we still have a line to hold.");
                case "last_south":
                    return War(id, JobBook.Rebel, JobBook.Hessa, "southern container", 60, 1.2f,
                        "Hessa|The southern route is ours. My people know every stone of it.", "Sora|Keep it sealed.");
                case "last_quarry":
                    return War(id, JobBook.Hessa, Quarry, "quarry container", 60, 1.2f,
                        "Elder Lincon|The quarry road carries medicine again. I did not think I would see it.",
                        "Sora|Two more, and it is done.");
                case "last_west":
                    return War(id, Quarry, West, "western container", 60, 1.2f,
                        "Victoria|The western causeway is ready. Only yours is left.", "Sora|Then I'll see you in the middle.");
                case JobBook.FinalId:
                    return War(id, West, Centre, "last shipment", 400, 1.4f,
                        Join(ScriptEnd.Blockade, ScriptEnd.Mercy, ScriptEnd.LastWords));
                default: return null;
            }
        }
    }
}
