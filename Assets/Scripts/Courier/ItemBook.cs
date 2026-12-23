// T67: every item in the game, its price and what it changes. Rahul: tune prices and numbers here.
using System.Collections.Generic;

namespace DuneGlider.Courier
{
    public static class ItemBook
    {
        public const string Water = "water", Dates = "dates", WaterSkin = "water_skin", Wax = "board_wax",
            Rails = "brass_rails", Wraps = "quiet_wraps", Case = "sealed_case", Cloak = "warm_cloak",
            Lantern = "lantern", CampKit = "camp_kit", Engine2 = "engine_2", Engine3 = "engine_3";

        public const string Gear = "gear", Straps = "straps", Drinks = "drinks", Food = "food";

        public const float WaterPerFlask = 40f;   // water meter points
        public const float FoodPerDates = 35f;    // food meter points

        public static readonly Item[] All =
        {
            new Item { id = Water, name = "Water flask", price = 8, max = 5, seller = Drinks,
                detail = "Drink it anywhere from your bag. Fills 40 water." },
            new Item { id = WaterSkin, name = "Big water skin", price = 60, seller = Drinks,
                detail = "You get thirsty much more slowly." },
            new Item { id = Dates, name = "Dates", price = 10, max = 5, seller = Food,
                detail = "Eat them anywhere from your bag. Fills 35 food." },
            new Item { id = Wax, name = "Board wax", price = 90, seller = Gear,
                detail = "The engine stays cool: your boost comes back much sooner." },
            new Item { id = Engine2, name = "Twin engine", price = 150, seller = Gear,
                detail = "Faster board: 85 km/h, or 120 with boost." },
            new Item { id = Rails, name = "Brass rails", price = 220, seller = Gear,
                detail = "Much sharper turns." },
            new Item { id = Engine3, name = "Storm engine", price = 350, seller = Gear,
                detail = "The fastest board in the desert: 100 km/h, or 135 with boost." },
            new Item { id = Case, name = "Sealed case", price = 260, seller = Gear,
                detail = "Hides most of the powder's smell. Worms notice it half as fast." },
            new Item { id = Wraps, name = "Quiet wraps", price = 140, seller = Straps,
                detail = "Soft cloth on boots and board. Worms hear you less." },
            new Item { id = Cloak, name = "Warm cloak", price = 110, seller = Straps,
                detail = "Keeps out the night cold." },
            new Item { id = Lantern, name = "Lantern", price = 70, seller = Straps,
                detail = "Lights the sand around you at night." },
            new Item { id = CampKit, name = "Camp kit", price = 150, seller = Straps,
                detail = "Pitch a tent on quiet, flat sand. Sleep there and wake there." }
        };

        public static Item Find(string id)
        {
            foreach (var item in All) if (item.id == id) return item;
            return null;
        }

        public static List<Item> SoldBy(string seller)
        {
            var list = new List<Item>();
            foreach (var item in All) if (item.seller == seller) list.Add(item);
            return list;
        }

        // What the gear changes. 1 = no change.
        public static float NoiseScale(Progress p) { return p.Has(Wraps) ? 0.6f : 1f; }
        public static float CargoScale(Progress p) { return p.Has(Case) ? 0.5f : 1f; }
        public static float WaterTimeScale(Progress p) { return p.Has(WaterSkin) ? 1.6f : 1f; }
        public static float RefillScale(Progress p) { return p.Has(Wax) ? 0.62f : 1f; }
        public static float SteerScale(Progress p) { return p.Has(Rails) ? 1.25f : 1f; }
        public static float EngineScale(Progress p) { return p.Has(Engine3) ? 1.4f : p.Has(Engine2) ? 1.18f : 1f; }
        public static float BoostScale(Progress p) { return p.Has(Engine3) ? 1.25f : p.Has(Engine2) ? 1.11f : 1f; }
    }
}
