// Board pose: lean and crouch Sora on the visual root while sliding (on top of body animation),
// and show the board only while sliding. All checks are null-safe.
using UnityEngine;

namespace DuneGlider.Player
{
    [DefaultExecutionOrder(20)]
    public class BoardPose : MonoBehaviour
    {
        public Transform visual;
        public Transform board;
        public float crouchDrop = 0.25f;   // m the visual lowers at full crouch

        SlideController slide;
        Vector3 basePosition;
        Quaternion baseRotation;

        void Start()
        {
            slide = GetComponent<SlideController>();
            if (visual == null) return;
            basePosition = visual.localPosition;
            baseRotation = visual.localRotation;
        }

        void LateUpdate()
        {
            if (slide == null || visual == null) return;

            float crouch = slide.Crouch01;
            visual.localPosition = basePosition + new Vector3(0f, -crouch * crouchDrop, 0f);
            visual.localRotation = baseRotation * Quaternion.Euler(0f, 0f, -slide.LeanDegrees);

            if (board != null)
            {
                bool show = slide.IsSliding;
                if (board.gameObject.activeSelf != show) board.gameObject.SetActive(show);
            }
        }
    }
}
