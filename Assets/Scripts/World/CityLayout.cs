// T44: the walled city's layout as data (C# tables): walls, gate, streets, houses, stalls and guild.
// Shared by the city builder, the photo tour and the EditMode layout tests.
using System.Collections.Generic;
using UnityEngine;

namespace DuneGlider.World
{
    public static class CityLayout
    {
        public const float CenterX = 300f;
        public const float CenterZ = 300f;
        public const float HomeX = 420f;
        public const float HomeZ = 260f;

        public const float WallRadius = 85f;          // m: ring is ~170 m wide
        public const int WallSegments = 32;           // one is the gate, 31 are wall pieces
        public const float WallStepDeg = 360f / WallSegments;
        // Native art widths in metres (from the FBX bounds): used to close the ring without gaps.
        public const float WallModelWidth = 8.02f;
        public const float GateModelWidth = 13.42f;
        public const float SquareRadius = 17.5f;      // m: ~35 m market square

        public const float GuildAngleOffset = 45f;    // deg from gate direction, beside the square
        public const float GuildRadius = 25.5f;       // m from centre
        public const float GuildDoorReach = 6.2f;     // m from guild centre to its front steps

        public const float StallRadius = 15.5f;       // m from centre, inside the square edge
        public static readonly float[] StallAngles = { 25f, 135f, 225f, 315f };

        public struct StreetDef
        {
            public string Name;
            public float AngleOffset;   // degrees from the gate direction
            public float RStart, REnd;  // metres along the street from the centre
            public float Width;         // clear street width in metres
        }

        // Main street from the gate to the square + three side alleys radiating from the square.
        public static readonly StreetDef[] Streets =
        {
            new StreetDef { Name = "MainStreet", AngleOffset = 0f, RStart = 20.5f, REnd = 79f, Width = 9f },
            new StreetDef { Name = "NorthAlley", AngleOffset = 90f, RStart = 21f, REnd = 79f, Width = 6f },
            new StreetDef { Name = "WestAlley", AngleOffset = 180f, RStart = 21f, REnd = 79f, Width = 6f },
            new StreetDef { Name = "SouthAlley", AngleOffset = -90f, RStart = 21f, REnd = 79f, Width = 6f }
        };

        public struct HouseSlot
        {
            public float X, Z, Yaw;
            public bool Tall;
            public int StreetIndex, Side;
            public float Along, Offset, GapAfter;
        }

        // Model footprints in metres: local +Z is the front facade width, -Z the back.
        public const float SmallWidth = 4.2f, TallWidth = 6.9f;
        public const float SmallFront = 3.13f, SmallBack = 2.30f;
        public const float TallFront = 2.50f, TallBack = 2.50f;
        public const float StallWidth = 4.23f, StallFront = 1.25f, StallBack = 1.58f;
        public const float GuildWidth = 8.04f, GuildFront = 5.56f, GuildBack = 4.02f;
        const float FrontSetback = 0.45f;

        // Tables: mixed small/tall pattern, 2-4 m gaps between houses, tiny rotation variation.
        public static readonly char[] HousePattern = { 'S', 'T', 'S', 'S', 'T', 'S', 'T', 'S' };
        public static readonly float[] HouseGaps = { 3f, 2.5f, 3.5f, 2f, 4f, 2.5f, 3f };
        static readonly float[] YawJitter = { 0f, 2f, -2f, 1.5f, -1.5f, 1f, -1f };

        // Villager spots in the square / streets: angle offset (deg), radius (m).
        // Slight angle offsets keep the street villagers clear of the walking line.
        public static readonly Vector2[] VillagerSpots =
        {
            new Vector2(-75f, 10f), new Vector2(155f, 11f),
            new Vector2(-4f, 44f), new Vector2(4.5f, 60f), new Vector2(177.5f, 45f), new Vector2(87f, 48f)
        };

        public static readonly string[] SellerArt = { "GearSeller", "FoodSeller", "FoodSeller_2", "GearSeller_2" };

        public static float GateAngleDeg =>
            Mathf.Atan2(HomeZ - CenterZ, HomeX - CenterX) * Mathf.Rad2Deg;

        public static Vector2 Center => new Vector2(CenterX, CenterZ);

        public static Vector2 Dir(float angleOffsetDeg)
        {
            float a = (GateAngleDeg + angleOffsetDeg) * Mathf.Deg2Rad;
            return new Vector2(Mathf.Cos(a), Mathf.Sin(a));
        }

        public static Vector2 Point(float angleOffsetDeg, float radius)
        {
            Vector2 d = Dir(angleOffsetDeg);
            return new Vector2(CenterX + d.x * radius, CenterZ + d.y * radius);
        }

        public static Vector2 GatePoint => Point(0f, WallRadius);
        public static Vector2 Outward => Dir(0f);
        public static Vector2 SideDir => new Vector2(-Outward.y, Outward.x);
        // Gate model faces local +Z outward, toward home.
        public static float GateYaw => 90f - GateAngleDeg;
        // Wall segment's long local X follows the ring tangent.
        public static float WallYaw(int index) => -(GateAngleDeg + index * WallStepDeg) - 90f;

        public static Vector2 GuildPosition => Point(GuildAngleOffset, GuildRadius);
        public static float YawToward(float fromX, float fromZ, float toX, float toZ) =>
            Mathf.Atan2(toX - fromX, toZ - fromZ) * Mathf.Rad2Deg;
        public static float GuildYaw
        {
            get { Vector2 p = GuildPosition; return YawToward(p.x, p.y, CenterX, CenterZ); }
        }
        public static Vector2 GuildDoorPosition
        {
            get
            {
                Vector2 p = GuildPosition;
                Vector2 inward = Dir(GuildAngleOffset + 180f);
                return p + inward * GuildDoorReach;
            }
        }

        public static Vector2 StallPosition(int index)
        {
            return Point(StallAngles[index % StallAngles.Length], StallRadius);
        }
        public static float StallYaw(int index)
        {
            Vector2 p = StallPosition(index);
            return YawToward(p.x, p.y, CenterX, CenterZ);
        }
        // Seller stands at the inner (square) side of the stall counter.
        public static Vector2 StallSellerPosition(int index)
        {
            Vector2 p = StallPosition(index);
            Vector2 inward = Dir(StallAngles[index % StallAngles.Length] + 180f);
            return p + inward * 2.3f;
        }

        // Deterministic house slots along both sides of every street (40-60 total).
        public static List<HouseSlot> BuildHouseSlots()
        {
            var slots = new List<HouseSlot>();
            for (int s = 0; s < Streets.Length; s++)
            {
                StreetDef st = Streets[s];
                Vector2 radial = Dir(st.AngleOffset);
                Vector2 side = new Vector2(-radial.y, radial.x);
                for (int sideIndex = 0; sideIndex < 2; sideIndex++)
                {
                    float sideSign = sideIndex == 0 ? -1f : 1f;
                    float cursor = st.RStart;
                    int p = (s * 3 + sideIndex * 2) % HousePattern.Length;
                    int g = (s + sideIndex * 2) % HouseGaps.Length;
                    int j = (s + sideIndex) % YawJitter.Length;
                    while (true)
                    {
                        bool tall = HousePattern[p] == 'T';
                        float width = tall ? TallWidth : SmallWidth;
                        float front = tall ? TallFront : SmallFront;
                        if (cursor + width > st.REnd) break;
                        float along = cursor + width * 0.5f;
                        float offset = st.Width * 0.5f + front + FrontSetback;
                        Vector2 pos = Center + radial * along + side * (sideSign * offset);
                        Vector2 face = -side * sideSign;   // local +Z points at the street
                        float yaw = Mathf.Atan2(face.x, face.y) * Mathf.Rad2Deg + YawJitter[j];
                        float gap = HouseGaps[g];
                        slots.Add(new HouseSlot
                        {
                            X = pos.x, Z = pos.y, Yaw = yaw, Tall = tall,
                            StreetIndex = s, Side = sideIndex, Along = along, Offset = offset, GapAfter = gap
                        });
                        cursor += width + gap;
                        p = (p + 1) % HousePattern.Length;
                        g = (g + 1) % HouseGaps.Length;
                        j = (j + 1) % YawJitter.Length;
                    }
                }
            }
            return slots;
        }

        public static float WallChord => 2f * WallRadius * Mathf.Sin(Mathf.PI / WallSegments);
        public static float WallScaleX => WallChord / WallModelWidth;
        public static float GateScaleX => WallChord / GateModelWidth;

        static bool RectContains(Vector2 point, Vector2 center, float yawDeg,
            float width, float front, float back, float margin)
        {
            float a = yawDeg * Mathf.Deg2Rad;
            float c = Mathf.Cos(a), s = Mathf.Sin(a);
            float dx = point.x - center.x, dz = point.y - center.y;
            // Unity yaw: local +X = (c, -s) in x,z; local +Z = (s, c).
            float lx = dx * c - dz * s;
            float lz = dx * s + dz * c;
            return Mathf.Abs(lx) <= width * 0.5f + margin && lz >= -back - margin && lz <= front + margin;
        }

        public static bool HouseContains(HouseSlot h, float x, float z, float margin)
        {
            float width = h.Tall ? TallWidth : SmallWidth;
            float front = h.Tall ? TallFront : SmallFront;
            float back = h.Tall ? TallBack : SmallBack;
            return RectContains(new Vector2(x, z), new Vector2(h.X, h.Z), h.Yaw, width, front, back, margin);
        }

        public static bool StallContains(int index, float x, float z, float margin)
        {
            return RectContains(new Vector2(x, z), StallPosition(index), StallYaw(index),
                StallWidth, StallFront, StallBack, margin);
        }

        public static bool GuildContains(float x, float z, float margin)
        {
            return RectContains(new Vector2(x, z), GuildPosition, GuildYaw,
                GuildWidth, GuildFront, GuildBack, margin);
        }

        // Samples the walking route gate -> main street -> square -> guild front steps.
        public static bool IsRouteClear(float margin)
        {
            var houses = BuildHouseSlots();
            Vector2 a = Point(0f, WallRadius - 4f);
            Vector2 b = Center;
            Vector2 c = GuildDoorPosition;
            return SegmentClear(a, b, houses, margin) && SegmentClear(b, c, houses, margin);
        }

        static bool SegmentClear(Vector2 from, Vector2 to, List<HouseSlot> houses, float margin)
        {
            float len = Vector2.Distance(from, to);
            int steps = Mathf.Max(2, Mathf.CeilToInt(len / 0.25f));
            for (int i = 0; i <= steps; i++)
            {
                Vector2 p = Vector2.Lerp(from, to, i / (float)steps);
                foreach (var h in houses)
                    if (HouseContains(h, p.x, p.y, margin)) return false;
                for (int s = 0; s < StallAngles.Length; s++)
                    if (StallContains(s, p.x, p.y, margin)) return false;
                if (GuildContains(p.x, p.y, margin)) return false;
            }
            return true;
        }
    }
}
