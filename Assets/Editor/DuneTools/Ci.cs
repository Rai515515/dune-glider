// Tiny method the helper script calls to prove the project compiled.
// If C# has errors, Unity cannot run this method and tools/ai.sh check reports FAIL.
using UnityEngine;

namespace DuneTools
{
    public static class Ci
    {
        public static void Ping()
        {
            Debug.Log("[DuneTools] COMPILE OK");
        }
    }
}
