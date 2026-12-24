// T59: fills the empty sand between the four streets: back-row houses in rings, small yards with
// props, square dressing, and where the ground is trodden hard. Pure data, tested in CityFillTests.
using System.Collections.Generic;
using UnityEngine;

namespace DuneGlider.World
{
    public static class CityFill
    {
        public enum Prop { PalmTall, PalmYoung, Supplies, WindScreen, Well, Clothes, Jars, Crates, Cart, Bench, Baskets, Firewood, Trough, Arch, Rubble, Lamp, Awning }

        public struct Item
        {
            public float X, Z, Yaw;
            public bool House, Tall;
            public Prop Kind;
        }

        const float Clearance = 1.2f;      // m of walking room around every back-row piece
        const float WallKeepOut = 4f;      // m kept free along the inside of the city wall
        static readonly float[] RingRadii = { 34f, 46f, 58f, 70f };
        static readonly Prop[] YardProps = { Prop.PalmTall, Prop.Clothes, Prop.Jars, Prop.PalmYoung, Prop.Cart, Prop.Supplies, Prop.Crates, Prop.Well, Prop.Bench, Prop.WindScreen,
            Prop.Rubble, Prop.Firewood, Prop.Arch, Prop.Trough, Prop.Baskets };

        // Half diagonal of a footprint (m), so any rotation fits.
        public static float Reach(Item i)
        {
            if (i.House) return i.Tall ? 4.4f : 3.8f;
            return 2.6f;
        }

        public static List<Item> BackRows()
        {
            var streetHouses = CityLayout.BuildHouseSlots();
            var items = new List<Item>();
            int n = 0, yard = 0;
            foreach (float radius in RingRadii)
            {
                float step = 13.5f / radius * Mathf.Rad2Deg;
                for (float angle = step * 0.5f; angle < 360f; angle += step)
                {
                    n++;
                    float r = radius + ((n * 7) % 5 - 2) * 0.8f;             // uneven rows look grown, not stamped
                    Vector2 p = CityLayout.Point(angle, r);
                    var item = new Item
                    {
                        X = p.x, Z = p.y, House = n % 3 != 1, Tall = n % 3 == 0,
                        Yaw = CityLayout.YawToward(p.x, p.y, CityLayout.CenterX, CityLayout.CenterZ)
                              + (n % 2 == 0 ? 90f : 0f) + (n * 11) % 17 - 8f
                    };
                    if (!item.House) item.Kind = YardProps[yard % YardProps.Length];
                    if (!Fits(item, streetHouses, items)) continue;
                    if (!item.House) yard++;
                    items.Add(item);
                }
            }
            return items;
        }

        static bool Fits(Item i, List<CityLayout.HouseSlot> streetHouses, List<Item> placed)
        {
            float reach = Reach(i) + Clearance;
            var p = new Vector2(i.X, i.Z);
            if (Vector2.Distance(p, CityLayout.Center) + reach > CityLayout.WallRadius - WallKeepOut) return false;
            foreach (var st in CityLayout.Streets)
                if (StreetDistance(st, p) < st.Width * 0.5f + reach) return false;
            foreach (var h in streetHouses)
                if (CityLayout.HouseContains(h, i.X, i.Z, reach)) return false;
            for (int s = 0; s < CityLayout.StallAngles.Length; s++)
                if (CityLayout.StallContains(s, i.X, i.Z, reach)) return false;
            if (CityLayout.GuildContains(i.X, i.Z, reach)) return false;
            foreach (var o in placed)
                if (Vector2.Distance(p, new Vector2(o.X, o.Z)) < reach + Reach(o)) return false;
            return true;
        }

        // Palms, a well and stacked goods round the square, clear of the gate-to-guild walk.
        public static List<Item> SquareDressing()
        {
            var list = new List<Item>();
            foreach (float a in new[] { 70f, 112f, 248f, 292f }) list.Add(At(a, 18.5f, Prop.PalmTall));
            foreach (float a in new[] { 153f, 243f, 333f }) list.Add(At(a, 16.5f, Prop.Supplies));
            list.Add(At(200f, 8f, Prop.Well));
            foreach (float a in new[] { 91f, 271f }) list.Add(At(a, 17.5f, Prop.Bench));   // T74
            foreach (float a in new[] { 60f, 305f }) list.Add(At(a, 17f, Prop.Jars));
            return list;
        }

        // T77: lamps at the street mouths and along the street edges.
        public static List<Item> StreetLamps()
        {
            var list = new List<Item>();
            for (int s = 0; s < CityLayout.Streets.Length; s++)
            {
                var st = CityLayout.Streets[s];
                int n = s;
                for (float along = 19.5f; along < st.REnd; along += 17f, n++)
                    list.Add(OnStreet(st, along, (n % 2 == 0 ? 1f : -1f) * (st.Width * 0.5f - 0.2f), Prop.Lamp));
            }
            return list;
        }

        // Shade sails across the narrow alleys, hung only where a house stands on both sides.
        public static List<Item> Awnings()
        {
            var list = new List<Item>();
            var houses = CityLayout.BuildHouseSlots();
            for (int s = 1; s < CityLayout.Streets.Length; s++)
            {
                var st = CityLayout.Streets[s];
                float last = -99f;
                for (float along = 26f; along < st.REnd - 4f; along += 1f)
                {
                    if (along - last < 20f || !HouseBeside(houses, s, 0, along) || !HouseBeside(houses, s, 1, along)) continue;
                    list.Add(OnStreet(st, along, 0f, Prop.Awning));
                    last = along;
                }
            }
            return list;
        }

        static bool HouseBeside(List<CityLayout.HouseSlot> houses, int street, int side, float along)
        {
            foreach (var h in houses)
            {
                float half = (h.Tall ? CityLayout.TallWidth : CityLayout.SmallWidth) * 0.5f;
                if (h.StreetIndex == street && h.Side == side && Mathf.Abs(h.Along - along) <= half - 1.85f + 0.3f) return true;
            }
            return false;
        }

        // Local X of the piece points across the street.
        static Item OnStreet(CityLayout.StreetDef st, float along, float across, Prop kind)
        {
            Vector2 d = CityLayout.Dir(st.AngleOffset);
            var side = new Vector2(-d.y, d.x);
            Vector2 p = CityLayout.Center + d * along + side * across;
            return new Item { X = p.x, Z = p.y, Yaw = Mathf.Atan2(-side.y, side.x) * Mathf.Rad2Deg, Kind = kind };
        }

        static Item At(float angle, float radius, Prop kind)
        {
            Vector2 p = CityLayout.Point(angle, radius);
            return new Item { X = p.x, Z = p.y, Yaw = angle * 3f, Kind = kind };
        }

        // Metres from a street's centre line.
        static float StreetDistance(CityLayout.StreetDef st, Vector2 p)
        {
            Vector2 d = CityLayout.Dir(st.AngleOffset);
            Vector2 rel = p - CityLayout.Center;
            float along = Mathf.Clamp(Vector2.Dot(rel, d), st.RStart, st.REnd);
            return Vector2.Distance(rel, d * along);
        }

        // 0 = loose desert sand, 1 = hard trodden earth.
        public static float Trodden(float x, float z)
        {
            var p = new Vector2(x, z);
            float r = Vector2.Distance(p, CityLayout.Center);
            if (r > CityLayout.WallRadius + 14f) return 0f;
            float best = 1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(CityLayout.SquareRadius, CityLayout.SquareRadius + 5f, r));
            foreach (var st in CityLayout.Streets)
            {
                float d = StreetDistance(st, p) - st.Width * 0.5f;
                best = Mathf.Max(best, 1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(-0.5f, 3f, d)));
            }
            float inside = 0.4f * (1f - Mathf.InverseLerp(CityLayout.WallRadius - 6f, CityLayout.WallRadius, r));
            return Mathf.Clamp01(Mathf.Max(best, inside));
        }
    }
}
