// T66/T82: the trust deliveries and the guild board (3 ordinary jobs a day). The war is in StoryFlow.cs.
// Rahul: change pay and order here, words in the Script*.cs files. "after" = the job that must be done first.
using System.Collections.Generic;

namespace DuneGlider.Courier
{
    public static class JobBook
    {
        public const string Guild = "guild", Rebel = "rebel_leader", Elder = "oasis_elder", Hessa = "outskirts";
        public const string WelcomeId = "welcome";    // the first talk after the ending
        public const string FirstId = "act1_petals", FinalId = "final_shipment";
        public const string Powder = "Powder of Petals";
        public const float DueHour = 20f;

        public static string NameOf(string id)
        {
            switch (id)
            {
                case Guild: return "Ruggerd at the guild";
                case Rebel: return "Victoria, the Rebel Leader";
                case Elder: return "Elder Lincon at the oasis";
                case Hessa: return "Hessa, outside the gate";
                case StoryFlow.Outpost: return "the causeway outpost";
                case StoryFlow.Field: return "the healer behind the causeway";
                case StoryFlow.Evac: return "Hessa and the families";
                case StoryFlow.Quarry: return "Elder Lincon at the quarry gate";
                case StoryFlow.Stranded: return "the stranded families";
                case StoryFlow.West: return "Victoria at the western ruins";
                case StoryFlow.Centre: return "the meeting place in the middle";
                default: return "someone";
            }
        }

        // "Seed jars to the Oasis Elder"
        public static string Title(DeliveryJob job)
        {
            return char.ToUpperInvariant(job.cargoName[0]) + job.cargoName.Substring(1) + " to " + job.targetName;
        }

        internal static DeliveryJob Make(string id, string from, string to, string cargo, int pay, int group, float pull,
            string after, string[] offer, string[] done)
        {
            return new DeliveryJob
            {
                id = id, client = NameOf(from), giverId = from, targetId = to, targetName = NameOf(to),
                cargoName = cargo, payout = pay, dueHour = DueHour, trustGroup = group, wormPull = pull,
                after = after, offerLines = offer, doneLines = done
            };
        }

        // The two trust deliveries of each group, in the order of Progress.GroupNames.
        public static readonly string[][] TrustRuns =
        {
            new[] { "out_1", "out_2" }, new[] { "oasis_1", "oasis_2" }, new[] { "rebel_1", "rebel_2" }
        };

        // Chapter 2: each group first asks for an ordinary run, then needs the powder.
        public static List<DeliveryJob> Story()
        {
            return new List<DeliveryJob>
            {
                Make("out_1", Hessa, Elder, "seed jars", 80, 0, 0f, null,
                    ScriptTrust.SeedOffer, ScriptTrust.SeedDone),
                Make("out_2", Guild, Hessa, Powder, 100, 0, 1f, "out_1",
                    ScriptTrust.SonOffer, ScriptTrust.SonDone),
                Make("oasis_1", Elder, Hessa, "oasis salt", 80, 1, 0f, null,
                    ScriptTrust.SaltOffer, ScriptTrust.SaltDone),
                Make("oasis_2", Guild, Elder, Powder, 170, 1, 1f, "oasis_1",
                    ScriptTrust.FeverOffer, ScriptTrust.FeverDone),
                Make("rebel_1", Rebel, Elder, "sealed letter", 110, 2, 0f, null,
                    ScriptTrust.LetterOffer, ScriptTrust.LetterDone),
                Make("rebel_2", Guild, Rebel, Powder, 190, 2, 1f, "rebel_1",
                    ScriptTrust.WoundedOffer, ScriptTrust.WoundedDone)
            };
        }

        public static bool IsOpen(Progress p, DeliveryJob job)
        {
            return p.act1Done && !p.IsDone(job.id) && (string.IsNullOrEmpty(job.after) || p.IsDone(job.after));
        }

        // Story jobs this person can hand out right now.
        public static List<DeliveryJob> OffersFrom(Progress p, string giver)
        {
            var list = new List<DeliveryJob>();
            if (!p.act1Done) return list;
            foreach (var job in Story())
                if (job.giverId == giver && IsOpen(p, job)) list.Add(job);
            return list;
        }

        static readonly string[] Brittle = { "lamp glass", "water jars", "clay seals", "bird eggs" };
        static readonly string[] Urgent = { "fever herbs", "a midwife's bag", "pump parts", "a warning letter" };
        static readonly string[] Targets = { Hessa, Elder, Rebel };
        static readonly int[] OrdinaryPay = { 35, 75, 90 };
        static readonly int[] PowderPay = { 60, 140, 160 };

        // The guild board: one job to each group a day. The same day always shows the same board.
        public static List<DeliveryJob> Board(Progress p, int day)
        {
            var list = new List<DeliveryJob>();
            if (!p.act1Done) return list;
            for (int i = 0; i < Targets.Length; i++)
            {
                string id = "board_" + day + "_" + i;
                if (p.IsDone(id)) continue;
                int roll = ((day * 7 + i * 5) % 11 + 11) % 11;
                bool powder = (day + i) % 3 == 0;
                int kind = powder ? JobKinds.Plain : (day + i) % 3 == 1 ? JobKinds.Fragile : JobKinds.Express;
                string cargo = powder ? Powder : kind == JobKinds.Fragile ? Brittle[roll % Brittle.Length]
                    : Urgent[roll % Urgent.Length];
                var job = Make(id, Guild, Targets[i], cargo,
                    (powder ? PowderPay[i] : OrdinaryPay[i]) + roll * 2, i, powder ? 1f : 0f, null,
                    new[] { powder ? "Powder. Stay near rock and listen to the ground."
                        : kind == JobKinds.Fragile ? "This breaks. Land softly and hit nothing, or they pay less."
                        : "They cannot wait. Be there in time and it pays half as much again." },
                    new[] { powder ? "You brought it past the worm. Take your pay."
                        : kind == JobKinds.Fragile ? "Let me count the pieces... here is your pay."
                        : "You came when it mattered. Here is your pay." });
                job.kind = kind;
                list.Add(job);
            }
            return list;
        }
    }
}
