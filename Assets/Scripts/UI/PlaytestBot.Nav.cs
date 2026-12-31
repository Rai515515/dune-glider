// P3: walks and rides to a place with the ordinary controls. A* over 2 m cells finds the way round walls.
using System.Collections;
using System.Collections.Generic;
using DuneGlider.Player;
using DuneGlider.World;
using UnityEngine;

namespace DuneGlider.UI
{
    public partial class PlaytestBot
    {
        const float Cell = 2f;
        const int Solid = ~(1 << CameraRoof.Layer);
        readonly Dictionary<int, bool> open = new Dictionary<int, bool>();
        readonly Collider[] found = new Collider[8];

        static int Key(int x, int z) => (x + 2048) * 4096 + (z + 2048);
        static int Cx(int key) => key / 4096 - 2048;
        static int Cz(int key) => key % 4096 - 2048;
        static int KeyOf(Vector3 p) => Key(Mathf.RoundToInt(p.x / Cell), Mathf.RoundToInt(p.z / Cell));
        Vector3 At(int key)
        {
            float x = Cx(key) * Cell, z = Cz(key) * Cell;
            return new Vector3(x, Ground(x, z), z);
        }

        bool Free(int key)
        {
            if (open.TryGetValue(key, out bool ok)) return ok;
            Vector3 p = At(key);
            int n = Physics.OverlapCapsuleNonAlloc(p + Vector3.up * 0.75f, p + Vector3.up * 1.6f, 0.45f, found,
                Solid, QueryTriggerInteraction.Ignore);
            ok = true;
            for (int i = 0; i < n; i++)
                if (!(found[i] is TerrainCollider) && found[i].transform.root != player.transform.root) ok = false;
            open[key] = ok;
            return ok;
        }

        // A thin wall can stand between two free cells, so the step itself has to be clear too.
        readonly RaycastHit[] crossed = new RaycastHit[8];
        bool Walled(Vector3 from, Vector3 to, bool touching = false)
        {
            Vector3 way = to - from;
            int n = Physics.CapsuleCastNonAlloc(from + Vector3.up * 0.75f, from + Vector3.up * 1.6f, 0.4f, way.normalized,
                crossed, way.magnitude, Solid, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < n; i++)
                if (!(crossed[i].collider is TerrainCollider) && crossed[i].transform.root != player.transform.root &&
                    !(touching && crossed[i].distance <= 0f)) return true;    // leaning on a wall is not walking into it
            return false;
        }

        // The way from here to there, or null. Worm ground costs more, as a careful player would go round it.
        List<Vector3> Route(Vector3 from, Vector3 to)
        {
            int start = KeyOf(from), goal = KeyOf(to);
            var cost = new Dictionary<int, float> { { start, 0f } };
            var came = new Dictionary<int, int>();
            var queue = new SortedSet<(float, int)> { (0f, start) };
            int best = start;
            float bestLeft = FlatDist(At(start), to);
            for (int looked = 0; queue.Count > 0 && looked < 300000; looked++)
            {
                var first = queue.Min;
                queue.Remove(first);
                int k = first.Item2;
                if ((At(k) - At(goal)).sqrMagnitude <= 10f) return Trace(came, start, k, to);
                float left = FlatDist(At(k), to);
                if (left < bestLeft) { bestLeft = left; best = k; }
                // The first step leaves from where Sora really stands: the cell centre may be inside a wall.
                Vector3 here = k == start ? new Vector3(from.x, Ground(from.x, from.z), from.z) : At(k);
                for (int dx = -1; dx <= 1; dx++)
                    for (int dz = -1; dz <= 1; dz++)
                    {
                        if (dx == 0 && dz == 0) continue;
                        int next = Key(Cx(k) + dx, Cz(k) + dz);
                        Vector3 there = At(next);
                        bool near = (there - to).sqrMagnitude < 9f;    // the person or door we came for is solid
                        if (!near && (!Free(next) || Walled(here, there, k == start) || Mathf.Abs(there.y - here.y) > 2.4f)) continue;
                        float step = (dx != 0 && dz != 0 ? 1.41f : 1f) * Cell;
                        if (worm != null && Vector2.Distance(new Vector2(there.x, there.z), worm.TerritoryCenter) <
                            worm.territoryRadius + 30f) step *= 5f;
                        float c = cost[k] + step;
                        if (cost.TryGetValue(next, out float old) && old <= c) continue;
                        cost[next] = c;
                        came[next] = k;
                        queue.Add((c + FlatDist(there, to) * 1.4f, next));    // leans towards the goal: long roads stay searchable
                    }
            }
            // Too far to solve in one search: go as far as it got, then search again from there.
            return bestLeft < FlatDist(from, to) - 20f ? Trace(came, start, best, At(best)) : null;
        }

        List<Vector3> Trace(Dictionary<int, int> came, int start, int end, Vector3 last)
        {
            var path = new List<Vector3> { last };
            for (int at = end; at != start; at = came[at]) path.Add(At(at));
            path.Reverse();
            return path;
        }

        // What is solid right next to Sora, for the report of a stuck leg.
        string Around()
        {
            var names = new List<string>();
            foreach (var c in Physics.OverlapSphere(player.transform.position, 1.5f, Solid, QueryTriggerInteraction.Ignore))
                if (!(c is TerrainCollider) && c.transform.root != player.transform.root && names.Count < 4)
                    names.Add(c.transform.root.name + "/" + c.name);
            return names.Count == 0 ? "nothing" : string.Join(",", names.ToArray());
        }

        bool Under(Vector3 p) => p.y < Ground(p.x, p.z) - 5f;
        static bool InTown(Vector3 p) =>
            Vector2.Distance(new Vector2(p.x, p.z), CityLayout.Center) < CityLayout.WallRadius + 12f;

        bool arrived;
        int deathsOnWay, replans;
        float rodeSeconds;

        IEnumerator Travel(Vector3 goal, float limit)
        {
            arrived = false;
            var board = player.GetComponent<SlideController>();
            float began = Time.time, checkAt = Time.time + 4f, noRideUntil = 0f;
            Vector3 last = player.transform.position;
            List<Vector3> path = null;
            int i = 0;
            while (Time.time - began < limit)
            {
                if (health.IsDead)
                {
                    deathsOnWay++;
                    Halt();
                    yield return Until(() => !health.IsDead, 30f);
                    path = null;
                    continue;
                }
                if (DialogueBox.Talking)
                {
                    Halt();
                    if (FlatDist(player.transform.position, goal) < 30f) { arrived = true; break; }    // the scene we came for
                    yield return TapInteract();
                    continue;
                }
                Vector3 p = player.transform.position;
                if (FlatDist(p, goal) < 1.4f && Under(p) == Under(goal)) { arrived = true; break; }
                if (Under(p) && !Under(goal))
                {
                    var up = FindTransform("GuildStairUp");
                    if (up == null) break;
                    yield return GoTo(up.position, 1.8f, 20f);
                    yield return TapInteract();
                    yield return new WaitForSeconds(0.5f);
                    path = null;
                    continue;
                }
                if (Under(p)) { yield return GoTo(goal, 1.3f, 20f); arrived = FlatDist(player.transform.position, goal) < 1.8f; break; }
                Vector2 door = CityLayout.GuildDoorPosition;
                Vector3 aim = Under(goal) ? new Vector3(door.x, Ground(door.x, door.y), door.y) : goal;
                if (Under(goal) && FlatDist(p, aim) < 1.5f)
                {
                    if (board.IsSliding) { reader.touchBoardFrame = Time.frameCount + 1; yield return null; yield return null; }
                    Halt();
                    yield return new WaitForSeconds(0.4f);
                    yield return TapInteract();
                    yield return new WaitForSeconds(0.6f);
                    path = null;
                    continue;
                }
                if (path == null)
                {
                    path = Route(p, aim);
                    i = 0;
                    if (path == null) break;
                }
                while (i < path.Count - 1 && FlatDist(p, path[i]) < (board.IsSliding ? 9f : 1.6f)) i++;
                if (i == path.Count - 1 && FlatDist(path[i], aim) > 3f && FlatDist(p, path[i]) < 9f) { path = null; continue; }
                bool ride = !InTown(p) && !InTown(path[Mathf.Min(i + 15, path.Count - 1)]) && Time.time > noRideUntil &&
                            (path.Count - i) * Cell > (board.IsSliding ? 30f : 90f);
                if (ride != board.IsSliding)
                {
                    reader.touchBoardFrame = Time.frameCount + 1;
                    yield return null;
                    yield return null;
                    if (ride && !board.IsSliding) noRideUntil = Time.time + 10f;
                    continue;
                }
                if (board.IsSliding)
                {
                    Vector3 d = Flat(path[Mathf.Min(i + 6, path.Count - 1)] - p);
                    float angle = Vector3.SignedAngle(Flat(player.transform.forward), d, Vector3.up);
                    move = new Vector2(Mathf.Clamp(angle / 35f, -1f, 1f), Mathf.Abs(angle) < 75f ? 0.6f : -0.8f);
                    look = Vector2.zero;
                    rodeSeconds += Time.deltaTime;
                }
                else
                {
                    Vector3 d = Flat(path[Mathf.Min(i + 1, path.Count - 1)] - p);
                    Aim(d.normalized, FlatDist(p, aim) > 6f, true);
                }
                if (Time.time > checkAt)
                {
                    if (FlatDist(p, last) < 3f)
                    {
                        replans++;
                        if (replans > 25) break;
                        if (board.IsSliding) noRideUntil = Time.time + 20f;
                        else
                        {
                            reader.touchJumpFrame = Time.frameCount + 1;
                            Vector3 ahead = p + Flat(player.transform.forward).normalized * Cell;
                            open[KeyOf(ahead)] = false;
                        }
                        path = null;
                    }
                    last = p;
                    checkAt = Time.time + 4f;
                }
                yield return null;
            }
            if (board.IsSliding) { reader.touchBoardFrame = Time.frameCount + 1; yield return null; yield return null; }
            Halt();
            yield return null;
        }
    }
}
