// T82: Chapter 3, the palace, the Red Crossing and Sora's choice.
// Words from Rahul's final script (25 Dec 2026). "Name|words": who speaks. "|words": told, nobody speaks.
namespace DuneGlider.Courier
{
    public static class ScriptTruth
    {
        public static readonly string[] Palace =
        {
            "Captain|Your Majesty. We have reports from the eastern settlements.",
            "Captain|The courier guild has been transporting Powder of Petals to the rebels.",
            "Regent Vael|How much?",
            "Captain|Enough to treat several settlements.",
            "Regent Vael|And the oasis?",
            "Captain|They are negotiating an alliance with the rebels.",
            "Regent Vael|An alliance?",
            "|He stands and walks towards a window overlooking the desert.",
            "Regent Vael|Do they know what happened the last time someone tried to transport that much powder?",
            "Captain|They believe the old stone roads are safe.",
            "Regent Vael|Safe? No road is safe when the sand begins to move.",
            "|He opens a small box containing a pendant.",
            "Regent Vael|I watched an entire caravan disappear beneath the desert. My wife was among them.",
            "Regent Vael|I will not allow another Red Crossing.",
            "Captain|Then should we send additional guards to protect the settlements?",
            "Regent Vael|No. Close the courier guild. Seize its maps and remaining medicine. And bring me the courier.",
            "Captain|Alive?",
            "Regent Vael|Alive. I want to know who is directing him.",
        };

        public static readonly string[] Truth =
        {
            "Sora|The Regent knows about the deliveries.",
            "Ruggerd|I was afraid this would happen.",
            "Sora|You knew the royal government would come after us?",
            "Ruggerd|I knew the risk.",
            "Sora|Then why did you keep sending me?",
            "Ruggerd|Because people were dying. And because I spent too many years doing nothing.",
            "Sora|What happened at Red Crossing?",
            "|Ruggerd pauses.",
            "Ruggerd|I was a royal courier before I became Guild Master.",
            "Ruggerd|I was part of the expedition that carried medicine across the desert. We transported too much powder in one caravan.",
            "Ruggerd|A container broke. Its scent spread across the sand. The worms came. We lost almost everyone.",
            "Ruggerd|The Regent lost his wife that day. I lost my entire crew.",
            "Sora|So the ban happened because of that?",
            "Ruggerd|Yes. At first, I supported it. But the Regent didn't stop at restricting dangerous shipments.",
            "Ruggerd|He kept the medicine for the capital and military. He closed the roads and abandoned the settlements.",
            "Sora|You could have told us.",
            "Ruggerd|I should have. But I was afraid of making the same mistake twice.",
            "Sora|And now?",
            "Ruggerd|Now I think the greater mistake would be allowing everyone to suffer because we are too afraid to act.",
            "|Ruggerd takes out an old map.",
            "Ruggerd|There is an ancient route connecting the outskirts, oasis, and eastern camp.",
            "Ruggerd|If we reopen it, the settlements can transport medicine in small, sealed shipments.",
            "Sora|Then we reopen it.",
            "Ruggerd|The Regent will send soldiers.",
            "Sora|Then we'll need more than couriers.",
        };

        public static readonly string[] Council =
        {
            "Victoria|The royal army has begun moving east. The Regent knows about the alliance.",
            "Hessa|My people cannot fight an army. We have farms, not soldiers.",
            "Elder Lincon|And the oasis cannot survive a prolonged siege.",
            "Victoria|We don't have to defeat the entire royal army. We have to protect the roads long enough to distribute the medicine.",
            "Sora|Then I'll help.",
            "Victoria|You have already helped.",
            "Sora|I delivered parcels because I needed money. But now I know what happens when those parcels don't arrive.",
            "Sora|I know what the medicine means to these people. I know what happens when the roads are closed.",
            "Sora|I'm not staying out of this anymore.",
            "Victoria|You understand what joining us means? The Regent will consider you an enemy of the crown.",
            "Sora|Then I suppose I'm no longer just a courier.",
            "Victoria|No. You're one of us now.",
            "|She hands him a small rebel insignia.",
            "Victoria|Welcome to the resistance, Sora.",
        };
    }
}
