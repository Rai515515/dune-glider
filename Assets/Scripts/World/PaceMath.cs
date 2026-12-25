// T84: small rules for people who walk: families that follow the light, patrols that notice you.
namespace DuneGlider.World
{
    public static class PaceMath
    {
        public const int Still = 0, Walk = 1, Run = 2;

        // How a person goes to a place that is "distance" m away. led = Sora is close enough to follow.
        public static int Gait(float distance, bool led, float stopWithin)
        {
            return !led || distance <= stopWithin ? Still : Run;
        }

        // 0 = nothing noticed, 1 = stopped. Fills while you are near, empties more slowly than it fills.
        public static float Watch(float alert, bool near, float dt, float fillSeconds)
        {
            alert += near ? dt / fillSeconds : -dt / (fillSeconds * 2f);
            return alert < 0f ? 0f : alert > 1f ? 1f : alert;
        }

        // A patrol never takes more than you have.
        public static int Fine(int money, int fine) { return money < 0 ? 0 : money < fine ? money : fine; }
    }
}
