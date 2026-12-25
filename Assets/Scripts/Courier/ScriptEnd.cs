// T82: Chapter 5, the last shipment, the ending and the first talk after it.
// Words from Rahul's final script (25 Dec 2026). "Name|words": who speaks. "|words": told, nobody speaks.
namespace DuneGlider.Courier
{
    public static class ScriptEnd
    {
        public static readonly string[] Plan =
        {
            "Ruggerd|Sit down, Courier. This is the last shipment.",
            "Sora|How much powder?",
            "Ruggerd|Everything the guild has left.",
            "Hessa|That's enough for all three settlements.",
            "Elder Lincon|But if it is lost, we lose our only remaining supply.",
            "Victoria|We cannot allow the Regent to seize it.",
            "Sora|Then we don't transport it as one caravan.",
            "Ruggerd|Explain.",
            "Sora|We divide the shipment into smaller sealed containers. Hessa takes the southern route.",
            "Sora|The Elder takes the quarry road. The rebels take the western causeway. I'll carry the central shipment.",
            "Victoria|You'll be exposed.",
            "Sora|So will everyone else.",
            "Ruggerd|The worms will still detect the powder if a container breaks.",
            "Sora|Then we keep the containers sealed and stay on the stone.",
            "Victoria|This is our last chance.",
            "Sora|No. It's the first time we're all doing this together.",
            "|Before departing, Sora looks across the camp.",
            "Ruggerd|You started here as a courier looking for a payment. Now you're carrying the future of these settlements.",
            "Sora|I still want the payment.",
            "|Ruggerd laughs.",
            "Ruggerd|Of course you do. Take care of yourself, Sora.",
            "Victoria|Are you ready?",
            "Sora|Let's finish this.",
        };

        public static readonly string[] Blockade =
        {
            "Royal Captain|The shipment ends here!",
            "Victoria|Not today.",
            "Royal Captain|The Regent has ordered the destruction of the rebel supply network.",
            "Sora|Then tell him the road is still open.",
        };

        public static readonly string[] Mercy =
        {
            "|A royal soldier is injured.",
            "|A rebel fighter moves to help him.",
            "Royal Captain|Why are you helping him?",
            "Rebel Fighter|Because he's injured.",
            "|The fighting begins to slow.",
        };

        public static readonly string[] LastWords =
        {
            "|The Regent arrives.",
            "Regent Vael|I ordered this road closed! Why are my soldiers standing beside the rebels?",
            "Royal Captain|Because they saved our lives, Your Majesty.",
            "Regent Vael|They are traitors!",
            "Sora|They're people. The same people you were supposed to protect.",
            "Regent Vael|You think opening a few roads will save this kingdom?",
            "Sora|No. But it gives us a chance to save one another.",
            "Regent Vael|I lost my wife because of that powder!",
            "Victoria|And we have lost people because you refused to share it.",
            "Regent Vael|I was trying to prevent another disaster!",
            "Sora|You were trying to make sure nobody could make a decision without you.",
            "Sora|You cannot protect everyone by controlling everyone.",
            "|The Regent looks at the containers.",
            "Regent Vael|And if the worms come again?",
            "Sora|Then we face them together.",
            "Elder Lincon|The desert never promised us safety. It only taught us that we survive together.",
            "|The royal captain lowers his weapon.",
            "|Other soldiers follow.",
            "Regent Vael|What do you want?",
            "Victoria|End the ban. Open the royal medicine stores. Let the settlements govern their own supply routes.",
            "Victoria|And establish a council so this never happens again.",
            "Regent Vael|You would let me remain Regent?",
            "Victoria|That is for the people to decide. Not for me.",
            "|The Regent looks towards the injured soldiers and civilians.",
            "Regent Vael|Open the vaults. The powder will be distributed. The royal roads will be reopened. And the council will be formed.",
            "Sora|Then let the first shipment leave.",
        };

        public static readonly string[] WelcomeBack =
        {
            "Ruggerd|Welcome back, Courier. The board is ready. Three jobs today. Different destinations, different cargo.",
            "Sora|Anything interesting?",
            "Ruggerd|You helped end a war, and you're still asking whether the jobs are interesting?",
            "Sora|I still need to earn a living.",
            "Ruggerd|Some things never change.",
        };

        public static readonly string[] Ending =
        {
            "The war ended. Not because one side destroyed the other, but because the people refused to remain divided.",
            "The royal vaults were opened. The Powder of Petals was made available to every settlement.",
            "The old roads were restored. The oasis shared its water. The outskirts shared their harvest.",
            "The sandworms remained beneath the desert. The danger had not disappeared. But the people no longer faced it alone.",
            "Sora returned to the road. He was the courier who brought an entire kingdom together.",
            "Someone is waiting. One more delivery.\nTHE END",
        };

        public static readonly string[] WeeksLater =
        {
            "A few weeks later. The roads are open. The settlements are rebuilding.",
            "The desert remains dangerous. But there is work to be done. And the guild is waiting.",
        };

        public static readonly string[] GuardAfter =
        {
            "Powder shipment?",
            "Sora|Yes.",
            "Keep it sealed. The eastern road is clear.",
        };

        public static readonly string[] VillagersAfter =
        {
            "My brother works in the oasis now.",
            "Another villager|Strange how quickly things change when people stop fighting.",
        };
    }
}
