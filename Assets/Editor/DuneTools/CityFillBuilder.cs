// T59: places the back-row houses, yard props and square dressing from CityFill.
using DuneGlider.World;
using UnityEditor;
using UnityEngine;

namespace DuneTools
{
    public static class CityFillBuilder
    {
        public static void Build(Terrain terrain)
        {
            var small = Art2.Variants(ArtLookup.CityHouse);
            var tall = Art2.Variants(ArtLookup.CityHouseTwoStorey);
            int houses = 0, props = 0;
            foreach (var i in CityFill.BackRows())
            {
                if (!i.House) { PlaceProp(terrain, i, "YardProp_" + (++props)); continue; }
                houses++;
                var art = i.Tall ? tall : small;
                Place(terrain, art[ArtRules.VariantIndex(houses, art.Count)], "BackHouse_" + houses, i, 1f, true);
            }
            foreach (var i in CityFill.SquareDressing()) PlaceProp(terrain, i, "SquareProp_" + (++props));
            int street = 0;
            foreach (var i in CityFill.StreetLamps()) PlaceProp(terrain, i, "StreetLamp_" + (++street));
            foreach (var i in CityFill.Awnings()) PlaceProp(terrain, i, "StreetAwning_" + (++street));
            Debug.Log("[DuneTools] city street pieces=" + street);
            Debug.Log("[DuneTools] city fill: houses=" + houses + " props=" + props);
        }

        static void PlaceProp(Terrain terrain, CityFill.Item i, string name)
        {
            switch (i.Kind)
            {
                case CityFill.Prop.PalmTall: Place(terrain, ArtLookup.PalmTall, name, i, 0.9f, false); break;
                case CityFill.Prop.PalmYoung: Place(terrain, ArtLookup.PalmYoung, name, i, 1.2f, false); break;
                case CityFill.Prop.Supplies: Place(terrain, ArtLookup.SupplyPile, name, i, 1f, true); break;
                case CityFill.Prop.WindScreen: Place(terrain, ArtLookup.WindScreen, name, i, 1f, true); break;
                case CityFill.Prop.Clothes: PlaceNew(terrain, "ClothLine", name, i, false); break;
                case CityFill.Prop.Jars: PlaceNew(terrain, "JarGroup", name, i, true); break;
                case CityFill.Prop.Crates: PlaceNew(terrain, "CrateStack", name, i, true); break;
                case CityFill.Prop.Cart: PlaceNew(terrain, "HandCart", name, i, true); break;
                case CityFill.Prop.Bench: PlaceNew(terrain, "Bench", name, i, true); break;
                case CityFill.Prop.Baskets: PlaceNew(terrain, "BasketGroup", name, i, false); break;
                case CityFill.Prop.Firewood: PlaceNew(terrain, "Firewood", name, i, false); break;
                case CityFill.Prop.Trough: PlaceNew(terrain, "Trough", name, i, true); break;
                case CityFill.Prop.Arch: PlaceNew(terrain, "ArchPassage", name, i, true); break;
                case CityFill.Prop.Rubble: PlaceNew(terrain, "RubbleCorner", name, i, true); break;
                case CityFill.Prop.Awning: PlaceNew(terrain, "StreetAwning", name, i, false); break;
                case CityFill.Prop.Lamp: PlaceLamp(terrain, name, i); break;
                default: Place(terrain, ArtLookup.Well, name, i, 1f, true); break;
            }
        }

        // T74: Duet's street props; nothing is placed while a file is missing.
        static void PlaceNew(Terrain terrain, string model, string name, CityFill.Item i, bool solid)
        {
            string path = ArtLookup.Root + "env_city/fbx/" + model + ".fbx";
            if (Art2.Has(path)) Place(terrain, path, name, i, 1f, solid);
        }

        static void PlaceLamp(Terrain terrain, string name, CityFill.Item i)
        {
            PlaceNew(terrain, "StreetLantern", name, i, true);
            var post = GameObject.Find(name);
            if (post == null) return;
            var glow = new GameObject("Glow");
            glow.transform.SetParent(post.transform, false);
            glow.transform.localPosition = new Vector3(0f, 2.1f, 0.3f);
            glow.AddComponent<NightLamp>();
        }

        static void Place(Terrain terrain, string path, string name, CityFill.Item i, float scale, bool solid)
        {
            var go = ArtLookup.Spawn(path, PrimitiveType.Cube, new Vector3(3f, 3f, 3f),
                new Color(0.75f, 0.6f, 0.45f), name);
            if (AssetDatabase.LoadAssetAtPath<GameObject>(path) != null) go.transform.localScale = Vector3.one * scale;
            if (solid) SolidArt.Add(go);
            PlacementHelper.PlaceOnTerrain(terrain, go, i.X, i.Z, i.Yaw);
        }
    }
}
