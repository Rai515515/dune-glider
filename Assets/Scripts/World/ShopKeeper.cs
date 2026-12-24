// T67: a market seller. Talk to open the shop: buy, chat or leave.
using System.Collections.Generic;
using DuneGlider.Courier;
using DuneGlider.UI;
using UnityEngine;

namespace DuneGlider.World
{
    [RequireComponent(typeof(Interactable))]
    public class ShopKeeper : MonoBehaviour
    {
        public string speaker = "Seller";
        public string shop = ItemBook.Gear;   // which items (see ItemBook)
        public string[] chat;                 // the lines behind "Talk"

        CourierState courier;

        void Start()
        {
            courier = FindAnyObjectByType<CourierState>();
            GetComponent<Interactable>().Used += who => { if (!DialogueBox.IsOpen) Open(); };
        }

        string Greeting => shop == ItemBook.Gear ? "Engines, wax and brass for your board."
            : shop == ItemBook.Straps ? "Cloth, leather and light for the open desert."
            : shop == ItemBook.Drinks ? "Cool water, carried up from the deep well." : "Sweet dates for a long road.";

        void Open()
        {
            if (courier == null) return;
            var p = courier.Data;
            var rows = new List<ChoiceMenu.Row>();
            foreach (var item in ItemBook.SoldBy(shop))
            {
                var it = item;
                int have = p.Count(it.id);
                bool full = have >= it.max;
                string right = full ? (it.max == 1 ? "owned" : "bag full")
                    : it.price + " coins" + (it.max > 1 ? "  (" + have + "/" + it.max + ")" : "");
                rows.Add(new ChoiceMenu.Row(it.name, right,
                    !full && p.money < it.price ? it.detail + " You need " + (it.price - p.money) + " more coins." : it.detail,
                    p.CanBuy(it), () => { courier.Buy(it); Open(); }));
            }
            rows.Add(new ChoiceMenu.Row("Talk", null, "", chat != null && chat.Length > 0,
                () => DialogueBox.Show(speaker, chat, null, gameObject)));
            rows.Add(new ChoiceMenu.Row("Leave", null, "", true, null));
            ChoiceMenu.Show(speaker, Greeting, rows);
        }
    }
}
