using UnityEngine;
namespace HW6 {
[RequireComponent(typeof(Camera))]
public class CameraFraming : MonoBehaviour {
    void LateUpdate() {
        Camera cam = GetComponent<Camera>();
        cam.orthographicSize = Mathf.Max(7.2f, 4.4f / Mathf.Max(0.2f, cam.aspect));
    }
}}
