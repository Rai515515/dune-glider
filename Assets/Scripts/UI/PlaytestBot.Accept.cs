// P3: the acceptance run (-accept). Normal speed, no teleport, no refills. A leg the bot cannot walk is a
// FAIL; it is then moved there, clearly counted, so that the rest of the game still gets looked at.
using System.Collections;
using DuneGlider.Courier;
using DuneGlider.Survival;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace DuneGlider.UI
{
    public partial class PlaytestBot
    {
        static bool Accept => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-accept") >= 0;
        bool accept;
        int legs, rescues;
        float walkedMetres, lowestWater = 100f;

        float Scale => accept ? 1f : StoryScale;

        // The cloud machine draws in software. Drawing fewer pixels keeps game time close to real time;
        // nothing about movement, meters or missions changes.
        IEnumerator Settle()
        {
            var pipe = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;
            if (pipe != null) { pipe.renderScale = 0.3f; pipe.shadowDistance = 0f; }
            yield return new WaitForSeconds(3f);
        }

        IEnumerator Reach(Vector3 to)
        {
            if (!accept) { Place(to); yield break; }
            float straight = FlatDist(player.transform.position, to);
            if (straight < 2.5f && Under(player.transform.position) == Under(to)) yield break;
            legs++;
            float t = Time.time, rode = rodeSeconds;
            int died = deathsOnWay, again = replans;
            replans = 0;
            yield return Travel(to, 90f + straight / 2.5f);
            var meters = player.GetComponent<SurvivalMeters>();
            if (meters != null) lowestWater = Mathf.Min(lowestWater, meters.Water);
            walkedMetres += straight;
            Step("leg_" + legs.ToString("00"), arrived, t, "straight=" + straight.ToString("0") + "m rode=" +
                (rodeSeconds - rode).ToString("0") + "s deaths=" + (deathsOnWay - died) + " replans=" + replans +
                " water=" + (meters != null ? meters.Water.ToString("0") : "?") + " health=" + health.Current.ToString("0") +
                (arrived ? "" : " STUCK at " + P(player.transform.position) + " wanted " + P(to) + " beside " + Around()));
            replans += again;
            if (!arrived) { rescues++; Place(to); }
        }

        // What a player can do about thirst: drink what is in the bag.
        void Sip()
        {
            var meters = player.GetComponent<SurvivalMeters>();
            if (meters == null) return;
            lowestWater = Mathf.Min(lowestWater, meters.Water);
            if (meters.Water < 40f && courier.UseUp(ItemBook.Water)) meters.Drink(ItemBook.WaterPerFlask);
        }

        string AcceptSummary() => !accept ? "" : "\nACCEPTANCE RUN: minutes=" + ((Time.time - startTime) / 60f).ToString("0") +
            " legs=" + legs + " rescued=" + rescues + " deaths=" + deathsOnWay + " straightLine=" +
            walkedMetres.ToString("0") + "m rodeSeconds=" + rodeSeconds.ToString("0") + " lowestWater=" +
            lowestWater.ToString("0") + " money=" + courier.Money;
    }
}
