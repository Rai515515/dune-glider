// T84: a place for the camera in the ending. It looks along its blue arrow and drifts slowly.
using System.Collections.Generic;
using DuneGlider.CameraRig;
using UnityEngine;

namespace DuneGlider.World
{
    public class FilmMark : MonoBehaviour
    {
        public int order;                 // which ending card it belongs to, from 0
        public Vector3 drift;             // m per second
        public float fov = 42f;
        public bool followSora;           // over Sora's shoulder instead of a fixed place

        static readonly List<FilmMark> All = new List<FilmMark>();
        Transform sora;

        void Awake() { All.Add(this); }
        void OnDestroy() { All.Remove(this); }

        public static FilmMark For(int page)
        {
            foreach (var m in All) if (m != null && m.order == page) return m;
            return null;
        }

        // Call every frame while the card is on the screen.
        public void Shoot(float seconds)
        {
            Vector3 place = transform.position, ahead = transform.forward;
            if (followSora)
            {
                if (sora == null)
                {
                    var player = FindAnyObjectByType<Courier.CourierState>();
                    if (player == null) return;
                    sora = player.transform;
                }
                ahead = sora.forward;
                place = sora.position - ahead * (2.6f + 0.18f * seconds) + sora.right * 0.9f + Vector3.up * 0.9f;
            }
            place += drift * seconds;
            var land = Terrain.activeTerrain;
            if (land != null) place.y = Mathf.Max(place.y, land.SampleHeight(place) + land.transform.position.y + 0.6f);
            // P4: the lens closes in slowly, so every ending picture moves towards what it shows.
            ThirdPersonCamera.Shot(place, place + ahead * 10f, fov - Mathf.Min(7f, seconds * 0.9f), 100f);
        }
    }
}
