// T82: Chapter 4, the war for the roads, up to the worm attack.
// Words from Rahul's final script (25 Dec 2026). "Name|words": who speaks. "|words": told, nobody speaks.
namespace DuneGlider.Courier
{
    public static class ScriptWar
    {
        public static readonly string[] Ultimatum =
        {
            "Royal Messenger|By order of Regent Vael, all settlements are to surrender their Powder of Petals.",
            "Royal Messenger|The rebel alliance is hereby declared unlawful.",
            "Royal Messenger|Any person assisting the rebels will be considered an enemy of the crown.",
            "Hessa|We are farmers. We have no interest in fighting your kingdom.",
            "Royal Messenger|Then surrender the medicine.",
            "Elder Lincon|And what happens when our children fall sick again?",
            "Royal Messenger|The royal government will decide when medicine is distributed.",
            "Victoria|That's enough. You don't get to decide who deserves to live.",
            "Royal Messenger|The Regent has given you a choice.",
            "Victoria|No. He has given us an order. There is a difference.",
            "|The soldiers leave.",
            "Sora|They'll be back.",
            "Victoria|Yes. And next time, they won't bring a messenger.",
        };

        public static readonly string[] Prepare =
        {
            "Ruggerd|Listen carefully. We cannot afford to lose the old roads.",
            "Ruggerd|They are our only reliable connection between the settlements.",
            "Ruggerd|If the royal army takes the causeway, we lose the ability to move supplies.",
            "Sora|Then we keep it open.",
            "Victoria|The army will be stronger than us. We need to use the terrain.",
            "Sora|We know the routes better than they do.",
            "Ruggerd|And we know where the worms travel. Don't forget that.",
        };

        public static readonly string[] SupplyOffer =
        {
            "Ruggerd|The eastern outpost is running out of supplies. Take these provisions to them.",
            "Sora|What about the royal patrols?",
            "Ruggerd|Avoid confrontation. The road is more important than any fight.",
        };

        public static readonly string[] SupplyDone =
        {
            "Rebel Soldier|You made it! We thought the road had been lost.",
            "Sora|Not yet.",
            "Rebel Soldier|Then we'll hold it.",
        };

        public static readonly string[] Causeway =
        {
            "Royal Captain|By order of the Regent, surrender the causeway!",
            "Victoria|This road belongs to everyone.",
            "Royal Captain|Then everyone can surrender it.",
            "|The royal soldiers advance.",
        };

        public static readonly string[] Held =
        {
            "Victoria|We held them back.",
            "Sora|For how long?",
            "Victoria|Long enough for people to escape.",
            "Sora|That's not victory.",
            "Victoria|Today, it is.",
        };

        public static readonly string[] WormAttack =
        {
            "|During the retreat, a damaged medicine container spills Powder of Petals onto loose sand.",
            "|The scent spreads. The ground begins to shake.",
            "Rebel Soldier|The worms!",
            "Victoria|Everyone onto the stone! Move!",
            "Sora|The eastern route is blocked!",
            "Hessa|The old quarry path!",
            "Elder Lincon|It hasn't been opened in generations!",
            "Sora|Then today is a good day to open it!",
        };
    }
}
