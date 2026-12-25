// T82: Chapters 1 and 2, the first run and the six trust deliveries.
// Words from Rahul's final script (25 Dec 2026). "Name|words": who speaks. "|words": told, nobody speaks.
namespace DuneGlider.Courier
{
    public static class ScriptTrust
    {
        public static readonly string[] FirstOffer =
        {
            "Ruggerd|Welcome to the guild, Courier. You're just in time. We have an urgent delivery.",
            "Sora|What's the destination?",
            "Ruggerd|The eastern rebel camp.",
            "Sora|The rebels? I thought the royal government had forbidden deliveries there.",
            "Ruggerd|The government has forbidden many things.",
            "Ruggerd|This parcel is Powder of Petals. It needs to reach the Rebel Leader before 20:00.",
            "Sora|You want me to carry something that attracts sandworms into rebel territory?",
            "Ruggerd|You're beginning to understand the job.",
            "Sora|What's the payment?",
            "Ruggerd|120 coins. Late work pays half.",
            "Sora|I'll take it.",
            "Ruggerd|Keep the container sealed. Stay on the stone roads. And don't take unnecessary risks.",
            "Sora|Anything else?",
            "Ruggerd|Yes. Don't open the parcel.",
        };

        public static readonly string[] FirstDone =
        {
            "Victoria|The guild sent you?",
            "Sora|Your parcel.",
            "Victoria|Powder of Petals. Finally.",
            "|She opens the container carefully.",
            "Victoria|You have no idea how many people are waiting for this.",
            "Sora|I was told it was medicine.",
            "Victoria|It is. But here, medicine is treated like a weapon.",
            "Sora|You are the Rebel Leader?",
            "Victoria|Victoria. And before you ask, no, we don't give this only to our fighters.",
            "Sora|Why not?",
            "Victoria|Because a wound doesn't ask which flag someone carries.",
            "|She gestures toward the medical shelter.",
            "Victoria|Farmers, children, wounded soldiers. Everyone gets treated.",
            "Sora|The royals won't like that.",
            "Victoria|The royals haven't liked us for a long time.",
            "Sora|I only deliver parcels.",
            "Victoria|Perhaps. But remember something, Courier. Sometimes the smallest parcel changes the most lives.",
            "|She pays him.",
            "Victoria|Take your payment. And be careful on the return journey.",
        };

        public static readonly string[] SeedOffer =
        {
            "Hessa|You're the courier with the board. I need these seed jars delivered to the Elder at the oasis.",
            "Sora|Why not send one of your own people?",
            "Hessa|The eastern road is watched. My people can't risk being stopped.",
            "Sora|What's in the jars?",
            "Hessa|Seeds. We have land but not enough water. The oasis has water but not enough food. We need each other.",
            "Sora|Ordinary cargo, then?",
            "Hessa|The worms won't smell it. But don't mistake ordinary cargo for unimportant cargo.",
        };

        public static readonly string[] SeedDone =
        {
            "Elder Lincon|Hessa sent these?",
            "Sora|She said the first green will be yours.",
            "Elder Lincon|That woman never forgets a promise. Tell her the first harvest will be shared.",
            "Sora|You trust her?",
            "Elder Lincon|Trust is like a seed, Courier. You cannot expect it to grow if you never plant it.",
        };

        public static readonly string[] SonOffer =
        {
            "Ruggerd|Hessa's son has fallen from a wall. His wound has become infected, and she needs Powder of Petals.",
            "Sora|Can the guild deliver it openly?",
            "Ruggerd|No. The guards have increased inspections at the gate. Keep the container sealed. Walk calmly.",
            "Sora|You make it sound simple.",
            "Ruggerd|It isn't. That's why you're being paid.",
        };

        public static readonly string[] SonDone =
        {
            "Hessa|You brought it?",
            "Sora|Safe and sealed.",
            "Hessa|Thank you.",
            "|She looks toward her son's shelter.",
            "Hessa|He keeps asking whether he'll walk again.",
            "Sora|Will he?",
            "Hessa|The medicine gives him a chance. The rest will take time.",
            "Sora|I hope he recovers.",
            "Hessa|So do I.",
            "Hessa|You know, Courier, my boy used to say he wanted to become a rider. Now he just wants to walk to the well.",
            "Sora|He'll get there.",
            "Hessa|I hope the desert gives you a safe road.",
        };

        public static readonly string[] SaltOffer =
        {
            "Elder Lincon|The people outside the walls have no clean salt. Take this to Hessa. She will understand what it is for.",
            "Sora|Salt? You could trade this yourself.",
            "Elder Lincon|It is not the salt that matters. It is what we are willing to share.",
        };

        public static readonly string[] SaltDone =
        {
            "Hessa|Salt from the Elder. Good. He remembered.",
            "Sora|You two seem to have a history.",
            "Hessa|Before the walls and the royal restrictions, our settlements traded regularly.",
            "Hessa|We shared water, food, seeds, everything.",
            "Sora|What changed?",
            "Hessa|People became afraid. Then they became suspicious. Eventually, they forgot how to trust one another.",
            "Sora|Sounds like a long time ago.",
            "Hessa|Long enough for an entire generation to think this is normal.",
        };

        public static readonly string[] FeverOffer =
        {
            "Ruggerd|There is fever spreading through the oasis. The Elder needs Powder of Petals immediately.",
            "Sora|That's a dangerous route.",
            "Ruggerd|The worm's ground is all around the settlement.",
            "Sora|Then why send it?",
            "Ruggerd|Because people are sick. And because a courier's job is to reach the people waiting at the other end.",
            "Ruggerd|Stay on the flat rock before the final stretch.",
            "Sora|Understood.",
        };

        public static readonly string[] FeverDone =
        {
            "Elder Lincon|You crossed the worm's ground with this?",
            "Sora|I followed the marked route.",
            "Elder Lincon|That route was built by our ancestors. It connected the oasis to the old eastern settlements.",
            "Sora|Why was it abandoned?",
            "Elder Lincon|The royals closed it after the great disaster. They called it protection.",
            "Elder Lincon|But a road that cannot be used by the people who need it is nothing but a monument.",
            "Sora|Could it be reopened?",
            "Elder Lincon|Perhaps. But it would require the cooperation of all three communities.",
            "Elder Lincon|And that is something we have not had in years.",
        };

        public static readonly string[] LetterOffer =
        {
            "Victoria|You have delivered medicine for us. Now I need you to carry something lighter. A letter for the Elder.",
            "Victoria|Nobody else opens it.",
            "Sora|What's in it?",
            "Victoria|A proposal.",
            "Sora|For an attack?",
            "Victoria|For cooperation. We want the oasis to join us.",
            "Sora|Why?",
            "Victoria|Because we cannot fight a government that controls the medicine, the roads, and the water supply while the settlements remain divided.",
            "Victoria|We need an alliance.",
            "Sora|And if the Elder refuses?",
            "Victoria|Then we keep trying.",
        };

        public static readonly string[] LetterDone =
        {
            "Elder Lincon|So she is asking at last.",
            "Sora|What does she want?",
            "Elder Lincon|A meeting. A shared agreement between the oasis, the outskirts, and the rebels.",
            "Sora|Will you accept?",
            "Elder Lincon|The oasis is listening. Tell her that.",
        };

        public static readonly string[] WoundedOffer =
        {
            "Ruggerd|The rebel camp has wounded again. A royal patrol attacked their supply route. They need medicine.",
            "Sora|Is the fighting getting worse?",
            "Ruggerd|Yes.",
            "Sora|Then this is no longer just a delivery job.",
            "Ruggerd|It never was, Courier.",
        };

        public static readonly string[] WoundedDone =
        {
            "Victoria|You came back.",
            "Sora|You said the powder was for the wounded.",
            "Victoria|And it is.",
            "Sora|I heard about the royal patrol.",
            "Victoria|They attacked our supply road and took two of our couriers. We are not going to let that happen again.",
            "Sora|What happens now?",
            "Victoria|We prepare. The Elder has agreed to meet us. Hessa is willing to help.",
            "Victoria|For the first time, we have a chance of standing together.",
            "Sora|And the Regent?",
            "Victoria|He won't allow it.",
            "Sora|Then what?",
            "Victoria|Then we stop asking for permission to survive.",
        };

        public static readonly string[] Opening =
        {
            "There is a flower in the desert whose powder can heal wounds that ordinary medicine cannot. It is known as the Powder of Petals.",
            "But its scent travels through the sand. The great worms follow it. No rider outruns them. Only stone offers protection.",
            "After a terrible disaster, the royals banned the Powder of Petals. The palace still keeps its supply. Beyond its walls, people die waiting for medicine.",
            "You are Sora. A courier with a simple job. Somewhere in the desert, somebody is waiting.",
        };

        public static readonly string[] GuardBefore =
        {
            "State your cargo.",
            "Sora|Ordinary supplies.",
            "Then keep moving. Don't make trouble.",
        };

        public static readonly string[] VillagersBefore =
        {
            "Do you think the rebels will win?",
            "Another villager|I just want the medicine to reach my family.",
        };

        public static readonly string[] Thoughts =
        {
            "Someone is waiting at the other end.",
            "Keep to the stone. The sand remembers.",
            "One more delivery.",
            "I used to think this was just a job.",
            "The desert hasn't changed. We have.",
            "I wonder what the settlements are doing today.",
        };

        // The first three fit from the start, the next two once Sora has chosen a side, the last one in peace.
        public static string Thought(Progress p, int roll)
        {
            int fit = p.finished ? 6 : p.Chapter >= 4 ? 5 : 3;
            return Thoughts[roll % fit];
        }
    }
}
