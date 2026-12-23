// T71: a named place on the map. targetId links it to a delivery target (see JobBook).
using System.Collections.Generic;
using UnityEngine;

namespace DuneGlider.World
{
    public class MapPlace : MonoBehaviour
    {
        public static readonly List<MapPlace> All = new List<MapPlace>();

        public string label = "";
        public string targetId = "";
        public bool labelLeft;      // write the name left of the dot
        public float labelDown;     // move the name down (map units), so close places do not overlap

        void OnEnable() { All.Add(this); }
        void OnDisable() { All.Remove(this); }

        public static Vector3? TargetPosition(string id)
        {
            foreach (var p in All)
                if (p != null && !string.IsNullOrEmpty(id) && p.targetId == id) return p.transform.position;
            return null;
        }
    }
}
