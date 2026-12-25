// T82: someone who can speak in a story scene. With steps set, the person is only there during those steps.
using System.Collections.Generic;
using DuneGlider.Courier;
using UnityEngine;

namespace DuneGlider.World
{
    public class StoryActor : MonoBehaviour
    {
        public const string Sora = "Sora";
        const float HearWithin = 45f;    // m: a speaker further away than this is only heard

        static readonly List<StoryActor> All = new List<StoryActor>();

        public string speaker = "";
        public string[] steps;           // StoryFlow ids; empty = always there
        public string from, until;       // instead of steps: there from one step on (until another)

        void Awake() { All.Add(this); }
        void OnDestroy() { All.Remove(this); }

        // Shows and hides people for the step the story is at. True when anyone came or went.
        public static bool SetStage(Progress progress)
        {
            bool changed = false;
            foreach (var a in All)
            {
                if (a == null) continue;
                bool on = string.IsNullOrEmpty(a.from) ? StoryFlow.OnStage(progress, a.steps) : StoryFlow.Between(progress, a.from, a.until);
                if (a.gameObject.activeSelf == on) continue;
                a.gameObject.SetActive(on);
                changed = true;
            }
            return changed;
        }

        // The nearest person with this name, or null when nobody like that is close.
        public static GameObject Find(string name, GameObject sora)
        {
            if (name == Sora || sora == null) return sora;
            GameObject best = null;
            float near = HearWithin;
            foreach (var a in All)
            {
                if (a == null || a.speaker != name || !a.gameObject.activeInHierarchy) continue;
                float d = Vector3.Distance(a.transform.position, sora.transform.position);
                if (d >= near) continue;
                near = d;
                best = a.gameObject;
            }
            return best;
        }
    }
}
