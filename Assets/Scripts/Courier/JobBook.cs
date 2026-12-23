// T66: every delivery in the game. Story jobs are written here; the guild board makes 3 ordinary jobs a day.
// Rahul: change words, pay and order here. "after" = the job that must be done first.
using System.Collections.Generic;

namespace DuneGlider.Courier
{
    public static class JobBook
    {
        public const string Guild = "guild", Rebel = "rebel_leader", Elder = "oasis_elder", Hessa = "outskirts";
        public const string FirstId = "act1_petals", FinalId = "final_shipment";
        public const string Powder = "Powder of Petals";
        public const float DueHour = 20f;

        public static string NameOf(string id)
        {
            switch (id)
            {
                case Guild: return "the Guild Master";
                case Rebel: return "the Rebel Leader";
                case Elder: return "the Oasis Elder";
                case Hessa: return "Hessa, outside the gate";
                default: return "someone";
            }
        }

        // "Seed jars to the Oasis Elder"
        public static string Title(DeliveryJob job)
        {
            return char.ToUpperInvariant(job.cargoName[0]) + job.cargoName.Substring(1) + " to " + job.targetName;
        }

        static DeliveryJob Job(string id, string from, string to, string cargo, int pay, int group, float pull,
            string after, string[] offer, string[] done)
        {
            return new DeliveryJob
            {
                id = id, client = NameOf(from), giverId = from, targetId = to, targetName = NameOf(to),
                cargoName = cargo, payout = pay, dueHour = DueHour, trustGroup = group, wormPull = pull,
                after = after, offerLines = offer, doneLines = done
            };
        }

        // Chapter 2: each group first asks for an ordinary run, then needs the powder.
        public static List<DeliveryJob> Story()
        {
            return new List<DeliveryJob>
            {
                Job("out_1", Hessa, Elder, "seed jars", 80, 0, 0f, null,
                    new[] { "You are the one with the board.", "These seed jars must reach the oasis before the heat ruins them.",
                            "Ordinary cargo. The worms will not smell it, but they will hear you." },
                    new[] { "Hessa's seeds. She never forgets us.", "Tell her the first green will be hers." }),
                Job("out_2", Guild, Hessa, Powder, 100, 0, 1f, "out_1",
                    new[] { "Hessa's boy fell from the wall. His leg is broken.", "The guards search everyone at the gate. Walk calmly." },
                    new[] { "You brought it past the guards?", "He will walk again. We will not forget this." }),
                Job("oasis_1", Elder, Hessa, "oasis salt", 80, 1, 0f, null,
                    new[] { "The people outside the walls have no clean salt.", "Take this to Hessa. She will know what it is for." },
                    new[] { "Salt from the Elder. Good.", "You are becoming useful, Courier." }),
                Job("oasis_2", Guild, Elder, Powder, 170, 1, 1f, "oasis_1",
                    new[] { "There is fever at the oasis.", "The worm's ground is all around it, and it will smell this.",
                            "Rest on the flat rock before the last stretch." },
                    new[] { "You crossed the worm's ground with this?", "Then the desert has already decided about you." }),
                Job("rebel_1", Rebel, Elder, "sealed letter", 110, 2, 0f, null,
                    new[] { "You brought the powder. Now carry something lighter.", "This letter goes to the Elder. Nobody else opens it." },
                    new[] { "So she is asking at last.", "Tell her the oasis is listening." }),
                Job("rebel_2", Guild, Rebel, Powder, 190, 2, 1f, "rebel_1",
                    new[] { "The rebel camp has wounded again.", "Same road as your first run. You know what waits there." },
                    new[] { "Every vial is a person who gets up again.", "Stay ready. Something bigger is coming." })
            };
        }

        public static DeliveryJob Final()
        {
            return Job(FinalId, Guild, Rebel, "last shipment", 400, 2, 1.4f, null,
                new[] { "This is all the powder we have left.", "The royals are closing the guild. After today there is no second try.",
                        "So much of it together... every worm out there will smell it." },
                new[] { "All of it. You really brought all of it.", "The oasis is with us. The people outside the walls are with us.",
                        "Tomorrow we stop hiding." });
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
            if (giver == Guild && p.Chapter == 3) list.Add(Final());
            foreach (var job in Story())
                if (job.giverId == giver && IsOpen(p, job)) list.Add(job);
            return list;
        }

        static readonly string[] Ordinary = { "lamp oil", "dried fruit", "mended cloth", "copper pots", "letters", "tea bricks" };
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
                list.Add(Job(id, Guild, Targets[i], powder ? Powder : Ordinary[roll % Ordinary.Length],
                    (powder ? PowderPay[i] : OrdinaryPay[i]) + roll * 2, i, powder ? 1f : 0f, null,
                    new[] { powder ? "Powder. Keep moving and listen to the ground." : "Ordinary cargo. Keep it dry and be on time." },
                    new[] { "Right on time to be useful. Here is your pay." }));
            }
            return list;
        }

        public static readonly string[] Ending =
        {
            "That night the camp fires were not put out.",
            "The people outside the walls opened the gate from the inside.",
            "The oasis gave water to anyone who came.",
            "By morning the powder was no longer a crime.",
            "They still tell of the courier who crossed the worm's ground.\nTHE END"
        };
    }
}
