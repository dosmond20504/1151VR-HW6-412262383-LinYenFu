using UnityEngine;
using UnityEngine.EventSystems;
namespace HW6 {
[RequireComponent(typeof(Rigidbody))]
public class BasketController : MonoBehaviour {
    public GameDirector director;
    public Camera gameCamera;
    public float cellSize = 2.2f;
    public float moveSpeed = 20f;
    Rigidbody body;
    Vector3 target;
    void Awake() { body = GetComponent<Rigidbody>(); target = transform.position; }
    public void ResetBasket() { target = new Vector3(0, 0.15f, 0); body.position = target; }
    void Update() {
        if (!director || !director.Running) return;
        Vector2 screen;
        if (!HW6Input.PointerHeld(out screen)) return;
        // Ignore pointer over UI, including touch contacts.
        if (EventSystem.current) {
            var data = new PointerEventData(EventSystem.current) { position = screen };
            var hits = new System.Collections.Generic.List<RaycastResult>();
            EventSystem.current.RaycastAll(data, hits);
            if (hits.Count > 0) return;
        }
        Ray ray = gameCamera.ScreenPointToRay(screen);
        float distance;
        if (!new Plane(Vector3.up, Vector3.zero).Raycast(ray, out distance)) return;
        Vector3 p = ray.GetPoint(distance);
        float edge = cellSize * 1.5f;
        if (Mathf.Abs(p.x) > edge || Mathf.Abs(p.z) > edge) return;
        int x = Mathf.Clamp(Mathf.RoundToInt(p.x / cellSize), -1, 1);
        int z = Mathf.Clamp(Mathf.RoundToInt(p.z / cellSize), -1, 1);
        target = new Vector3(x * cellSize, 0.15f, z * cellSize);
    }
    void FixedUpdate() {
        if (director && director.Running)
            body.MovePosition(Vector3.MoveTowards(body.position, target, moveSpeed * Time.fixedDeltaTime));
    }
    void OnTriggerEnter(Collider other) {
        if (!director || !director.Running) return;
        FallingItem item = other.GetComponentInParent<FallingItem>();
        if (!item || !item.TryCatch()) return;
        if (item.CompareTag("Apple")) director.CatchApple();
        else if (item.CompareTag("Bomb")) director.CatchBomb();
    }
}}
