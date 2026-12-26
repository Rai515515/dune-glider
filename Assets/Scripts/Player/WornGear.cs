// T88: shows the parcel on Sora's back while he carries goods, and the lantern on his belt when he has one.
using DuneGlider.Courier;
using UnityEngine;

namespace DuneGlider.Player
{
    public class WornGear : MonoBehaviour
    {
        public GameObject parcel, lantern;    // put on his bones by WornArt

        CourierState courier;

        void Start()
        {
            courier = GetComponent<CourierState>();
            if (courier == null) return;
            courier.Changed += Apply;
            Apply();
        }

        void OnDestroy() { if (courier != null) courier.Changed -= Apply; }

        void Apply()
        {
            if (parcel != null) parcel.SetActive(CargoLook.ShowParcel(courier.CurrentJob));
            if (lantern != null) lantern.SetActive(CargoLook.ShowLantern(courier.Data));
        }
    }
}
