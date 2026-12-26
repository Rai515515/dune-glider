// T69: pitches the player's own tent in the desert. It is a bed, a shelter and a wake-up point after death.
using DuneGlider.Creatures;
using DuneGlider.UI;
using DuneGlider.World;
using UnityEngine;

namespace DuneGlider.Player
{
    public class CampKit : MonoBehaviour
    {
        public GameObject template;         // hidden tent made by ProgressionBuilder
        public float maxSlope = 14f;        // degrees
        public float ahead = 5f;            // m in front of Sora
        public const string LooseThing = "CampSet_";   // parts of the camp with this name start stand on the sand by themselves

        GameObject current;

        public void TryPitch()
        {
            var terrain = Terrain.activeTerrain;
            if (template == null || terrain == null) return;
            Vector3 f = transform.forward;
            f.y = 0f;
            Vector3 p = transform.position + f.normalized * ahead;
            Vector3 local = p - terrain.transform.position;
            Vector3 size = terrain.terrainData.size;
            float ground = terrain.SampleHeight(p) + terrain.transform.position.y;
            var worm = FindAnyObjectByType<BurrowerAI>();

            string problem = null;
            if (local.x < 20f || local.z < 20f || local.x > size.x - 20f || local.z > size.z - 20f)
                problem = "Too close to the edge of the desert.";
            else if (Mathf.Abs(transform.position.y - 1f - ground) > 4f || SafeZoneQuery.OnSafeRock(transform.position))
                problem = "Pitch it out on open sand.";
            else if (terrain.terrainData.GetSteepness(local.x / size.x, local.z / size.z) > maxSlope)
                problem = "This sand is too steep.";
            else if (worm != null && TerritoryMath.Depth01(new Vector2(p.x, p.z), worm.TerritoryCenter, worm.territoryRadius) > 0f)
                problem = "The ground hums here. Not a place to sleep.";
            if (problem != null)
            {
                DialogueBox.Show("Sora", new[] { problem }, null, gameObject);
                return;
            }

            if (current != null) Destroy(current);
            current = Instantiate(template);
            current.name = "PlayerCamp";
            current.transform.position = new Vector3(p.x, ground + template.transform.position.y, p.z);
            current.transform.rotation = Quaternion.Euler(0f, transform.eulerAngles.y + 180f, 0f) * template.transform.rotation;
            foreach (Transform thing in current.transform)
            {
                if (!thing.name.StartsWith(LooseThing)) continue;
                Vector3 at = thing.position;
                at.y = terrain.SampleHeight(at) + terrain.transform.position.y + 0.02f;
                thing.position = at;
            }
            current.SetActive(true);
            var interactor = GetComponent<PlayerInteractor>();
            if (interactor != null) interactor.Refresh();
        }
    }
}
