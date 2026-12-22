// T47: runtime proof that mouse-look turns the camera while the player walks (simulated input events).
using System.Collections;
using System.Collections.Generic;
using DuneGlider.CameraRig;
using DuneGlider.Player;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

namespace DuneGlider.UI
{
    public static class PhotoTourLookProbe
    {
        public static IEnumerator Run(List<string> lines, System.Action<bool> onResult)
        {
            var player = Object.FindAnyObjectByType<PlayerMotor>();
            var camera = Object.FindAnyObjectByType<ThirdPersonCamera>();
            var reader = player != null ? player.GetComponent<PlayerInputReader>() : null;
            if (player == null || camera == null || reader == null)
            {
                lines.Add("T47 look-while-moving: components MISSING -> FAIL");
                onResult?.Invoke(false);
                yield break;
            }

            player.gameObject.SetActive(true);
            var cc = player.GetComponent<CharacterController>();
            if (cc != null) cc.enabled = false;
            player.transform.position = new Vector3(440f, player.transform.position.y + 0.2f, 282f);
            player.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
            if (cc != null) cc.enabled = true;
            player.SetVelocity(Vector3.zero);
            reader.enabled = true;
            player.enabled = true;
            camera.enabled = true;
            camera.transform.GetComponent<Camera>().fieldOfView = camera.baseFov;
            yield return null;

            var cam = camera.transform.GetComponent<Camera>();
            float startYaw = camera.transform.eulerAngles.y;
            float startFov = cam.fieldOfView;
            Vector3 startPos = player.transform.position;

            Keyboard keyboard = Keyboard.current ?? InputSystem.AddDevice<Keyboard>();
            Mouse mouse = Mouse.current ?? InputSystem.AddDevice<Mouse>();
            InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.W));
            for (int i = 0; i < 45; i++)
            {
                InputSystem.QueueStateEvent(mouse, new MouseState { delta = new Vector2(10f, 0f) });
                yield return null;
            }
            InputSystem.QueueStateEvent(keyboard, new KeyboardState());
            yield return null;

            float moved = Vector3.Distance(new Vector3(startPos.x, 0f, startPos.z),
                new Vector3(player.transform.position.x, 0f, player.transform.position.z));
            float yaw = Mathf.DeltaAngle(startYaw, camera.transform.eulerAngles.y);
            float fov = cam.fieldOfView;
            bool pass = moved > 0.8f && Mathf.Abs(yaw) > 4f && fov > startFov + 0.2f;
            string line = "T47 look-while-moving: moved=" + moved.ToString("0.00") + "m yaw=" +
                          yaw.ToString("0.0") + "deg fov=" + startFov.ToString("0.0") + "->" +
                          fov.ToString("0.0") + " -> " + (pass ? "PASS" : "FAIL");
            lines.Add(line);
            Debug.Log("[PhotoTour] " + line);
            onResult?.Invoke(pass);
        }
    }
}
