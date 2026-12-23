// T67: one thing that can be bought. Food and water are used up; gear works as soon as it is owned.
using System;

namespace DuneGlider.Courier
{
    [Serializable]
    public class Item
    {
        public string id;
        public string name;
        public string detail;    // what it does, in plain words
        public int price;        // coins
        public int max = 1;      // how many can be carried
        public string seller;    // who sells it (see ItemBook)
    }
}
