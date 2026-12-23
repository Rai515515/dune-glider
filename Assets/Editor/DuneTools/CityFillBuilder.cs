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
                default: Place(terrain, ArtLookup.Well, name, i, 1f, true); break;
            }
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
