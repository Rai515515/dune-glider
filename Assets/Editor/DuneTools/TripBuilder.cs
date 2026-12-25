// T74: hidden templates for the things met on a trip (see TripEvents) and three travellers stuck on the road.
using DuneGlider.World;
using UnityEditor;
using UnityEngine;

namespace DuneTools
{
    public static class TripBuilder
    {
        public const string Crates = ArtLookup.Root + "env_city/fbx/CrateStack.fbx";
        public const string Cart = ArtLookup.Root + "env_city/fbx/HandCart.fbx";
        const string Particles = "Universal Render Pipeline/Particles/Unlit";

        public static void Build(Terrain terrain, string folder)
        {
            var trips = new GameObject("TripEvents").AddComponent<TripEvents>();
            trips.dust = FxArt.Soft(folder, "TripDust", Particles, new Color(1f, 1f, 1f, 0.85f), FxArt.Puff(folder));

            var parcel = ArtLookup.Spawn(Crates, PrimitiveType.Cube, Vector3.one, new Color(0.5f, 0.35f, 0.2f), "TripParcel");
            var glow = FxArt.Soft(folder, "TripBeam", Particles, new Color(1f, 0.78f, 0.35f, 0.42f),
                FxArt.Paint(folder, "FxBeam", (x, y) => 0.5f * (1f - Mathf.Clamp01(y))));
            var beam = SceneCommon.Shape(PrimitiveType.Cylinder, "Beam", glow, false);
            beam.transform.SetParent(parcel.transform, false);
            beam.transform.position = new Vector3(0f, 7f, 0f);
            beam.transform.rotation = Quaternion.identity;
            beam.transform.localScale = new Vector3(0.5f, 7f, 0.5f);
            trips.parcel = Hide(parcel, trips.transform);

            var gold = EngineArt.Metal(folder, "TripCoin", new Color(0.98f, 0.70f, 0.22f), 0.7f);
            gold.EnableKeyword("_EMISSION");                       // T81: coins shine from far away
            gold.SetColor("_EmissionColor", new Color(0.75f, 0.42f, 0.08f));
            gold.EnableKeyword("_EMISSION");
            gold.SetColor("_EmissionColor", new Color(0.55f, 0.34f, 0.08f));
            var coin = SceneCommon.Shape(PrimitiveType.Cylinder, "TripCoin", gold, false);
            coin.transform.position = new Vector3(0f, 1.05f, 0f);
            coin.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
            coin.transform.localScale = new Vector3(0.75f, 0.045f, 0.75f);
            trips.coin = Hide(coin, trips.transform);

            var pole = ArtLookup.Spawn(ArtLookup.Banner, PrimitiveType.Cube, new Vector3(0.3f, 5f, 0.3f),
                new Color(0.75f, 0.25f, 0.18f), "TripPole");
            trips.pole = Hide(pole, trips.transform);

            Traveller(terrain, 1, "Gary", 556f, 528f, 1200f, 1200f, ArtLookup.Villager,
                new[] { "Hey! You with the noisy board!", "My cart sank, my water is gone, and the city is a long walk.", "Could you spare a flask?" },
                new[] { "I will name my next goat after you.", "And believe me, that's an honour." });
            Traveller(terrain, 2, "Maisy", 1092f, 1066f, 300f, 300f, ArtLookup.GearSeller,
                new[] { "Quiet! I felt the ground move an hour ago.", "I have not dared to walk on. And I am so thirsty." },
                new[] { "Stay on the rocks, Courier. I mean it." });
            Traveller(terrain, 3, "Dast", 812f, 486f, 420f, 260f, ArtLookup.FoodSeller,
                new[] { "I sell water. I drank all of it. Do not tell anyone.", "One flask. I pay more than I ever charge." },
                new[] { "Best customer I ever had. And I was the customer." });
            Debug.Log("[DuneTools] TRIPS OK");
        }

        static GameObject Hide(GameObject go, Transform parent)
        {
            go.transform.SetParent(parent, true);
            go.SetActive(false);
            return go;
        }

        static void Traveller(Terrain terrain, int number, string name, float x, float z, float lookX, float lookZ,
            string art, string[] lines, string[] thanks)
        {
            float yaw = Mathf.Atan2(lookX - x, lookZ - z) * Mathf.Rad2Deg;
            var npc = WorldPlacesBuilder.SpawnNpc(terrain, art, new Color(0.5f, 0.45f, 0.35f), "Traveller_" + number,
                x, z, yaw, name, null, false);
            var talk = npc.AddComponent<DuneGlider.World.Traveller>();
            talk.speaker = name;
            talk.lines = lines;
            talk.thanks = thanks;
            npc.GetComponent<Interactable>().range = 4.5f;

            Vector3 at = SliceSceneBuilder.OnGround(terrain, x + 2.6f, z + 0.6f, 0f);
            var cart = ArtLookup.Spawn(Cart, PrimitiveType.Cube, new Vector3(1.4f, 1.2f, 2f), new Color(0.5f, 0.35f, 0.2f),
                "TravellerCart_" + number);
            Vector3 size = terrain.terrainData.size, local = at - terrain.transform.position;
            Vector3 up = terrain.terrainData.GetInterpolatedNormal(local.x / size.x, local.z / size.z);
            cart.transform.position = at;
            cart.transform.rotation = Quaternion.FromToRotation(Vector3.up, up) * Quaternion.Euler(0f, yaw + 70f, 0f) *
                                      cart.transform.rotation;
        }
    }
}
