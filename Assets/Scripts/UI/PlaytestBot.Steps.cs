// T48: the playtest bot's step list (home -> city -> guild -> tent -> worm warnings -> death -> rebel camp).
using System.Collections;
using DuneGlider.Creatures;
using DuneGlider.UI;
using DuneGlider.World;
using UnityEngine;

namespace DuneGlider.UI
{
    public partial class PlaytestBot
    {
        IEnumerator Steps()
        {
            // 01: wake at home.
            float t = Time.time;
            Vector3 spawn = player.transform.position;
            bool wakeOk = FlatDist(spawn, new Vector3(420f, 0f, 266f)) < 12f && player.IsGrounded;
            yield return Screenshot("01_wake_home");
            Step("01_wake_home", wakeOk, t, "pos=" + P(spawn) + " grounded=" + player.IsGrounded);

            // 02: walk home -> gate -> market square.
            t = Time.time;
            Vector2 gate = CityLayout.GatePoint;
            Vector2 center = CityLayout.Center;
            yield return GoTo(new Vector3(gate.x, 0f, gate.y), 1.5f, 45f);
            yield return GoTo(new Vector3(center.x, 0f, center.y), 2f, 45f);
            float squareDist = FlatDist(player.transform.position, new Vector3(center.x, 0f, center.y));
            if (accept && FlatDist(player.transform.position, spawn) < 5f)    // controls are dead: nothing after this means anything
            {
                Step("accept_smoke", false, t, "Sora never moved; run stopped");
                WriteReportAndQuit();
                yield return new WaitForSecondsRealtime(60f);
            }
            bool cityOk = squareDist <= 4f;
            yield return Screenshot("02_city_square");
            Step("02_reach_city", cityOk, t, "distToSquare=" + squareDist.ToString("0.0") + "m pos=" +
                 P(player.transform.position));

            // 03: guild stairs down into the guild room.
            t = Time.time;
            Vector2 door = CityLayout.GuildDoorPosition;
            Vector2 guild = CityLayout.GuildPosition;
            float floorY = Ground(guild.x, guild.y) - 30f;
            Vector3 arrival = new Vector3(guild.x, floorY + 1.1f, guild.y + 11.2f);
            yield return GoTo(new Vector3(door.x, 0f, door.y), 0.8f, 35f);
            yield return new WaitForSeconds(0.35f);
            yield return TapInteract();
            yield return new WaitForSeconds(0.3f);
            float arriveDist = FlatDist(player.transform.position, arrival);
            bool inRoom = player.transform.position.y < floorY + 4f && arriveDist < 2.5f;
            yield return Screenshot("03_guild_room_arrival");
            Step("03_guild_stairs_down", inRoom, t, "pos=" + P(player.transform.position) +
                 " arrivalDist=" + arriveDist.ToString("0.0") + "m");

            // 04: talk to Guild Master and take the job.
            t = Time.time;
            Transform master = FindTransform("GuildMaster");
            if (master != null) yield return GoTo(master.position + new Vector3(0f, 0f, 1.5f), 0.6f, 15f);
            yield return new WaitForSeconds(0.35f);
            yield return TapInteract();
            bool talkOpen = DialogueBox.IsOpen;
            yield return new WaitForSeconds(0.2f);
            yield return AdvanceDialogue();
            yield return new WaitForSeconds(0.2f);
            bool cargo = courier != null && courier.HasCargo;
            string jobId = courier != null && courier.CurrentJob != null ? courier.CurrentJob.id : "none";
            bool jobOk = master != null && talkOpen && cargo;
            yield return Screenshot("04_guild_job");
            Step("04_guild_job", jobOk, t, "master=" + (master != null) + " dialogue=" + talkOpen +
                 " cargo=" + cargo + " job=" + jobId);

            // 05: exit via the up stairs.
            t = Time.time;
            Transform stairUp = FindTransform("GuildStairUp");
            // A player only has to get close enough for the "Go up" prompt (range 2.2 m from the stair).
            if (stairUp != null) yield return GoTo(stairUp.position, 1.8f, 15f);
            string inTheWay = stairUp != null ? Between(player.transform.position, stairUp.position) : "no stair";
            yield return new WaitForSeconds(0.35f);
            yield return TapInteract();
            yield return new WaitForSeconds(0.3f);
            float doorDist = FlatDist(player.transform.position, new Vector3(door.x, 0f, door.y));
            bool exitOk = player.transform.position.y > floorY + 10f && doorDist < 4.5f;
            yield return Screenshot("05_exit_guild");
            Step("05_exit_guild", exitOk, t, "pos=" + P(player.transform.position) +
                 " doorDist=" + doorDist.ToString("0.0") + "m inTheWay=" + inTheWay);

            // 06: leave the city through the gate, reach checkpoint tent A.
            t = Time.time;
            yield return GoTo(new Vector3(center.x, 0f, center.y), 2f, 35f);
            yield return GoTo(new Vector3(gate.x, 0f, gate.y), 2f, 45f);
            Vector2 outDir = (gate - center).normalized;
            Vector2 outside = center + outDir * 100f; // 130 m is inside the home dome, which is solid since T57
            yield return GoTo(new Vector3(outside.x, 0f, outside.y), 3f, 30f);
            Transform tentA = FindTransform("CheckpointTent_A");
            Vector3 tentPos = tentA != null ? tentA.position : new Vector3(650f, 0f, 650f);
            // In short legs, noting where Sora is after each, so a walk that fails says where it stuck.
            string trail = "";
            for (int leg = 0; leg < 10 && FlatDist(player.transform.position, tentPos) > 11f; leg++)
            {
                yield return GoTo(tentPos + new Vector3(6f, 0f, 6f), 1.5f, 15f);
                trail += P(player.transform.position);
            }
            yield return new WaitForSeconds(0.2f);
            float tentDist = FlatDist(player.transform.position, tentPos);
            bool onSafe = SafeZoneQuery.OnSafeRock(player.transform.position);
            bool tentOk = tentA != null && tentDist <= 13f && onSafe;
            yield return Screenshot("06_checkpoint_tent_a");
            Step("06_reach_tent_a", tentOk, t, "tentDist=" + tentDist.ToString("0.0") + "m safe=" + onSafe +
                 (tentOk ? "" : " trail=" + trail + " inTheWay=" + Between(player.transform.position, tentPos)));

            // 07: enter worm territory until warning levels 1, 2, 3 and 4 all fire.
            t = Time.time;
            bool[] seen = new bool[5];
            float[] when = new float[5];
            float warnStart = Time.time;
            while (!seen[4] && Time.time - warnStart < 95f && worm != null)
            {
                int level = TerritoryMath.WarningLevel(worm.Alert);
                for (int L = 1; L <= Mathf.Min(4, level); L++)
                    if (!seen[L]) { seen[L] = true; when[L] = Time.time - warnStart; }
                if (level < 4)
                {
                    Vector2 c = worm.TerritoryCenter;
                    Vector3 d = new Vector3(c.x - player.transform.position.x, 0f, c.y - player.transform.position.z);
                    if (d.magnitude > 2f) Aim(d.normalized, true, true);
                    else Halt();
                }
                else Halt();
                yield return null;
            }
            Halt();
            yield return Screenshot("07_worm_warning4");
            bool warnOk = seen[1] && seen[2] && seen[3] && seen[4];
            Step("07_worm_warnings_1_4", warnOk, t, "w1=" + T(when[1]) + " w2=" + T(when[2]) +
                 " w3=" + T(when[3]) + " w4=" + T(when[4]) +
                 " alert=" + (worm != null ? worm.Alert.ToString("0.00") : "?"));

            // 08: worm kills, player wakes at tent A with cargo kept.
            t = Time.time;
            bool died = false;
            float waitStart = Time.time;
            while (Time.time - waitStart < 25f)
            {
                if (health != null && health.IsDead) died = true;
                if (died && health != null && !health.IsDead) break;
                yield return null;
            }
            yield return new WaitForSeconds(0.25f);
            Transform tentB = FindTransform("CheckpointTent_B");
            float distA = tentA != null ? FlatDist(player.transform.position, tentA.position) : 999f;
            float distB = tentB != null ? FlatDist(player.transform.position, tentB.position) : 999f;
            float respawnDist = Mathf.Min(distA, distB);
            string respawnTent = distA <= distB ? "A" : "B";
            bool alive = health != null && !health.IsDead && health.Current > 0f;
            bool cargoKept = courier != null && courier.HasCargo;
            bool respawnOk = died && alive && respawnDist <= 6f && cargoKept;
            yield return Screenshot("08_respawn_tent_a");
            Step("08_death_respawn_cargo", respawnOk, t, "died=" + died + " alive=" + alive +
                 " tent=" + respawnTent + " respawnDist=" + respawnDist.ToString("0.0") +
                 "m cargoKept=" + cargoKept +
                 " alert=" + (worm != null ? worm.Alert.ToString("0.00") : "?"));

            // 09: walk a wide arc around the worm territory to the Rebel Leader.
            t = Time.time;
            Transform leader = FindTransform("RebelLeader");
            Vector2 cNow = worm != null ? worm.TerritoryCenter : new Vector2(850f, 850f);
            float radius = (worm != null ? worm.territoryRadius : 220f) + 130f;
            Vector2 me = new Vector2(player.transform.position.x, player.transform.position.z);
            Vector2 leadXZ = leader != null ? new Vector2(leader.position.x, leader.position.z)
                                            : new Vector2(1252f, 1250f);
            float a0 = Mathf.Atan2(me.y - cNow.y, me.x - cNow.x) * Mathf.Rad2Deg;
            float a1 = Mathf.Atan2(leadXZ.y - cNow.y, leadXZ.x - cNow.x) * Mathf.Rad2Deg;
            Vector2 arc0 = cNow + DirDeg(a0) * radius;
            yield return GoTo(new Vector3(arc0.x, 0f, arc0.y), 2.5f, 35f);
            float delta = Mathf.DeltaAngle(a0, a1);
            const int arcSteps = 10;
            for (int i = 1; i <= arcSteps; i++)
            {
                Vector2 w = cNow + DirDeg(a0 + delta * i / arcSteps) * radius;
                yield return GoTo(new Vector3(w.x, 0f, w.y), 2.5f, 45f);
            }
            Vector3 leaderTarget = leader != null ? leader.position + new Vector3(0.5f, 0f, -2.3f)
                                                   : new Vector3(1252f, 0f, 1250f);
            yield return GoTo(leaderTarget, 0.5f, 55f);
            // The prompt's 3 m is measured from Sora's middle, so on flat ground she must be inside about 2.7 m.
            if (leader != null) yield return GoTo(leader.position, 1.8f, 10f);
            yield return new WaitForSeconds(0.35f);
            float leaderDist = leader != null ? FlatDist(player.transform.position, leader.position) : 999f;
            bool nearLeader = leader != null && leaderDist <= 3f;
            yield return Screenshot("09_rebel_camp");
            Step("09_reach_rebel_leader", nearLeader, t, "leaderDist=" + leaderDist.ToString("0.0") +
                 "m routeRadius=" + radius.ToString("0") + "m cargo=" + (courier != null && courier.HasCargo));

            // 10: hand over the cargo -> ACT 1 COMPLETE.
            t = Time.time;
            yield return TapInteract();
            bool deliverTalk = DialogueBox.IsOpen;
            yield return new WaitForSeconds(0.2f);
            yield return AdvanceDialogue();
            yield return new WaitForSeconds(0.25f);
            string card = ActCard.CurrentText;
            bool actDone = courier != null && courier.Act1Done && !courier.HasCargo;
            bool cardOk = !string.IsNullOrEmpty(card) && card.ToUpperInvariant().Contains("ACT 1 COMPLETE");
            yield return Screenshot("10_act1_complete");
            Step("10_act1_complete", nearLeader && deliverTalk && actDone && cardOk, t,
                 "talk=" + deliverTalk + " act1Done=" + (courier != null && courier.Act1Done) +
                 " cargo=" + (courier != null && courier.HasCargo) +
                 " money=" + (courier != null ? courier.Money : 0) +
                 " card=\"" + (card ?? "") + "\"");
        }

        // Names of solid things on the straight line, to explain a walk that did not arrive.
        static string Between(Vector3 from, Vector3 to)
        {
            Vector3 way = to - from;
            var names = new System.Text.StringBuilder();
            foreach (var hit in Physics.RaycastAll(from, way.normalized, way.magnitude, ~0, QueryTriggerInteraction.Ignore))
                if (!hit.transform.CompareTag("Player"))
                    names.Append(hit.collider.name).Append('@').Append(hit.distance.ToString("0.0")).Append(' ');
            return names.Length == 0 ? "nothing" : names.ToString();
        }

        static string T(float seconds) { return seconds.ToString("0.0") + "s"; }
        float Ground(float x, float z)
        {
            return terrain == null ? 0f : terrain.SampleHeight(new Vector3(x, 0f, z)) + terrain.transform.position.y;
        }
    }
}
