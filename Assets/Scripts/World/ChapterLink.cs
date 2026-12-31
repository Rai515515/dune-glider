// Test link for the web build: "?chapter=2".."?chapter=6" starts at that chapter, "?chapter=7" plays the ending.
// It has a save slot of its own, so it never touches a normal game. Without the word in the address nothing changes.
using System.Collections;
using System.Text.RegularExpressions;
using DuneGlider.Courier;
using DuneGlider.UI;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace DuneGlider.World
{
    public class ChapterLink : MonoBehaviour
    {
        const int Coins = 500;    // roughly what a player has earned by the middle of the story

        public static int Chapter
        {
            get
            {
                var m = Regex.Match(Application.absoluteURL ?? "", @"[?&]chapter=([1-7])(&|#|$)");
                return m.Success ? m.Groups[1].Value[0] - '0' : 0;
            }
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Boot()
        {
            if (Chapter == 0) return;
            PlayerPrefs.DeleteKey(SaveKeeper.Key);    // every test link starts fresh
            SceneManager.sceneLoaded += (scene, mode) => new GameObject("ChapterLink").AddComponent<ChapterLink>();
        }

        IEnumerator Start()
        {
            yield return null;    // after the save keeper and the courier have started
            var courier = FindAnyObjectByType<CourierState>();
            int chapter = Chapter;
            if (courier == null || chapter < 2) yield break;
            var d = courier.Data;
            if (chapter == 2) { d.act1Done = true; d.done.Add(JobBook.FirstId); }
            else
            {
                d.SkipTo(chapter == 3 ? "palace" : chapter == 4 ? "ultimatum" : chapter == 5 ? "plan" : JobBook.WelcomeId);
                for (int i = 0; i < d.trust.Length; i++) d.trust[i] = Progress.TrustForChapter3;
                d.money = Coins;
                d.endingPending = chapter == 7;
            }
            courier.Earn(0);
            Debug.Log("[Chapter] test start at " + chapter);
        }
    }
}
