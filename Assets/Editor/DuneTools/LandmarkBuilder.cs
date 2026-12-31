// P4: things to steer by, and a desert that shows what the story has done. Only art already in the game.
using DuneGlider.Courier;
using DuneGlider.World;
using UnityEngine;

namespace DuneTools
{
    public static class LandmarkBuilder
    {
        public static void Build(Terrain t)
        {
            // A flag on every stepping stone across the worm's ground: rock can be picked out from far away.
            for (int i = 0; i < SafeRockBuilder.Islands.Length; i++)
            {
                Vector2 at = SafeRockBuilder.Islands[i] + new Vector2(-6.5f, 4f);
                StoryWorldBuilder.Prop(t, ArtLookup.Banner, "Rock_Flag_" + (i + 1), at, at + Vector2.down, null);
            }

            // The alliance lights the road: a flag and a fire at both checkpoint tents and outside the gate.
            Vector2 gate = CityLayout.GatePoint + CityLayout.Outward * 24f + CityLayout.SideDir * 9f;
            Beacon(t, "Beacon_Gate", gate, "ultimatum");
            Beacon(t, "Beacon_TentA", new Vector2(664f, 660f), "ultimatum");
            Beacon(t, "Beacon_TentB", new Vector2(1014f, 1010f), "ultimatum");
            // Peace: the lights go on across the open sand as well.
            Beacon(t, "Beacon_Middle", StoryBuilder.Centre + new Vector2(8f, 6f), JobBook.WelcomeId);
            Beacon(t, "Beacon_West", StoryBuilder.West + new Vector2(-7f, 5f), JobBook.WelcomeId);

            // While the war lasts its smoke stands over the causeway, seen from half the basin.
            var smoke = new GameObject("War_Smoke");
            Vector2 post = StoryBuilder.Outpost + new Vector2(-18f, -16f);
            smoke.transform.position = SliceSceneBuilder.OnGround(t, post.x, post.y, 1f);
            smoke.AddComponent<SmokeColumn>().smoke = FxArt.Soft(DesertTerrainBuilder.Folder, "WarSmoke",
                "Universal Render Pipeline/Particles/Unlit", new Color(0.16f, 0.13f, 0.12f, 0.6f),
                FxArt.Puff(DesertTerrainBuilder.Folder));
            var actor = smoke.AddComponent<StoryActor>();
            actor.from = "prepare";
            actor.until = JobBook.WelcomeId;
        }

        static void Beacon(Terrain t, string name, Vector2 at, string from)
        {
            StoryWorldBuilder.Prop(t, ArtLookup.Banner, name, at, at + Vector2.down, from);
            Vector2 beside = at + new Vector2(1.8f, 0f);
            StoryWorldBuilder.Prop(t, ArtLookup.Campfire, name + "_Wood", beside, at, from);
            var fire = new GameObject(name + "_Fire");
            fire.transform.position = SliceSceneBuilder.OnGround(t, beside.x, beside.y, 0.25f);
            fire.AddComponent<FireGlow>().flame = SliceSceneBuilder.Flame(name + "Flame");
            fire.AddComponent<StoryActor>().from = from;
        }
    }
}
