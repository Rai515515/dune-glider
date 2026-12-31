// The board against the world: bumps, carving kick, the edge of the desert and the ground under it.
using System;
using DuneGlider.World;
using UnityEngine;

namespace DuneGlider.Player
{
    public partial class SlideController
    {
        public event Action Knocked;    // P4: a hard hit or a bad landing
        float carved;

        void Carve(float dt)
        {
            if (GameFeel.Plain || InAir) { carved = 0f; return; }
            if (Mathf.Abs(steer) > 0.75f && SlideSpeed > 14f) { carved += dt; return; }
            float kick = SlideMath.CarveKick(carved);
            carved = 0f;
            if (kick <= 0f) return;
            Push(kick, 1.2f);
            Refuel(0.08f);
            Sound.Sfx.Play(Sound.Sfx.Boost, 0.3f, 1.4f);
        }

        void Move(Vector3 delta, Vector3 flat)
        {
            Vector3 before = transform.position;
            body.Move(delta);
            Vector3 went = transform.position - before;
            went.y = 0f;
            float wanted = flat.magnitude;
            if (wanted < 0.01f || went.magnitude > wanted * 0.55f) return;
            // Ran into something solid: slide along it and lose speed.
            if (went.magnitude > wanted * 0.15f)
            {
                travel = went.normalized;
                heading = Flat(Vector3.Slerp(heading, travel, 0.3f));
            }
            if (bumpWait > 0f) return;
            bumpWait = 0.4f;
            if (SlideSpeed > 14f) CameraRig.ThirdPersonCamera.Shake = Mathf.Max(CameraRig.ThirdPersonCamera.Shake, 0.6f);
            float headOn = 1f - went.magnitude / (wanted * 0.55f);
            if (SlideSpeed > 10f) Knocked?.Invoke();
            SlideSpeed *= GameFeel.Plain ? 0.4f : SlideMath.BumpKeep(headOn);
        }

        // Near the edge of the world the board turns back by itself.
        void StayInDesert(float dt)
        {
            var land = Terrain.activeTerrain;
            if (land == null) return;
            Vector3 p = transform.position - land.transform.position, size = land.terrainData.size;
            const float edge = 45f;
            if (p.x > edge && p.z > edge && p.x < size.x - edge && p.z < size.z - edge) return;
            Vector3 middle = Flat(land.transform.position + size * 0.5f - transform.position);
            heading = Flat(Vector3.RotateTowards(heading, middle, 200f * Mathf.Deg2Rad * dt, 0f));
        }

        // Height of the highest solid thing under this point, looking from a little above the board.
        float HeightAt(Vector3 at, float fallback)
        {
            var from = new Vector3(at.x, transform.position.y + 0.9f, at.z);
            int count = Physics.RaycastNonAlloc(from, Vector3.down, hits, 40f, ~0, QueryTriggerInteraction.Ignore);
            float best = float.MinValue;
            for (int i = 0; i < count; i++)
                if (hits[i].transform.root != transform.root && hits[i].point.y > best) best = hits[i].point.y;
            return best > float.MinValue ? best : fallback;
        }

        static float SandAt(Vector3 at)
        {
            var land = Terrain.activeTerrain;
            return land != null ? land.SampleHeight(at) : 0f;
        }

        static Vector3 Flat(Vector3 v)
        {
            v.y = 0f;
            return v.sqrMagnitude > 1e-6f ? v.normalized : Vector3.forward;
        }
    }
}
