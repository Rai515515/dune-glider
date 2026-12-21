// T46: counts the dressed surroundings and checks all six Rock_* types / oasis pieces exist.
using System.Collections.Generic;
using DuneGlider.World;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace DuneGlider.UI
{
    public static class SurroundingsReport
    {
        public static void Lines(List<string> lines)
        {
            int oasis = 0, palms = 0, reeds = 0, grass = 0, rocks = 0, scatterGrass = 0, scatterRocks = 0, campProps = 0;
            bool bank = false, well = false, drift = false, safeEdge = false;
            var waterSource = Object.FindAnyObjectByType<WaterSource>();
            bool water = waterSource != null && waterSource.name == "OasisWater";
            if (water) oasis++;
            bool arch = false, cliff = false, pillar = false, slab = false, boulderA = false, boulderB = false;
            foreach (var g in SceneManager.GetActiveScene().GetRootGameObjects())
            {
                string n = g.name;
                if (n == "OasisBank") { bank = true; oasis++; }
                else if (n == "OasisWell") { well = true; oasis++; }
                else if (n.StartsWith("OasisPalm_")) { palms++; oasis++; }
                else if (n.StartsWith("OasisReed_")) { reeds++; oasis++; }
                else if (n.StartsWith("OasisGrass_")) { grass++; oasis++; }
                else if (n == "HomeSandDrift") drift = true;
                else if (n.StartsWith("SafeRockEdge_")) safeEdge = true;
                else if (n.StartsWith("RockCluster_"))
                {
                    rocks++;
                    if (n.Contains("_Arch")) arch = true;
                    if (n.Contains("_Cliff")) cliff = true;
                    if (n.Contains("_Pillar")) pillar = true;
                    if (n.Contains("_Slab")) slab = true;
                    if (n.Contains("_BoulderA")) boulderA = true;
                    if (n.Contains("_BoulderB")) boulderB = true;
                }
                else if (n.StartsWith("ScatterGrass_")) scatterGrass++;
                else if (n.StartsWith("ScatterRock_")) scatterRocks++;
                else if (n.StartsWith("CampProp_")) campProps++;
            }
            bool allTypes = arch && cliff && pillar && slab && boulderA && boulderB;
            lines.Add("T46 oasis: pieces=" + oasis + " bank=" + bank + " water=" + water + " palms=" + palms +
                      " reeds=" + reeds + " grass=" + grass + " well=" + well);
            lines.Add("T46 rocks: clusterPieces=" + rocks + " safeEdge=" + safeEdge +
                      " all6Types=" + allTypes + " (arch=" + arch + " cliff=" + cliff + " pillar=" + pillar +
                      " slab=" + slab + " boulderA=" + boulderA + " boulderB=" + boulderB + ")");
            lines.Add("T46 scatter: grass=" + scatterGrass + " rocks=" + scatterRocks +
                      " homeDrift=" + drift + " campProps=" + campProps);
            if (!(bank && water && palms >= 3 && well && allTypes && safeEdge && drift && campProps > 0))
                lines.Add("T46 SURROUNDINGS INCOMPLETE");
        }
    }
}
