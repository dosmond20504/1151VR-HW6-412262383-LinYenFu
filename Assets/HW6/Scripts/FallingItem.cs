using UnityEngine;
namespace HW6 {
[RequireComponent(typeof(Rigidbody))]
public class FallingItem : MonoBehaviour {
    public float speed = 3f;
    public float destroyBelowY = -3f;
    GameDirector director;
    Rigidbody body;
    bool caught;
    void Awake() { body = GetComponent<Rigidbody>(); }
    public void Initialize(GameDirector owner, float fallSpeed) { director = owner; speed = fallSpeed; }
    void FixedUpdate() {
        if (caught || !director || !director.Running) return;
        body.MovePosition(body.position + Vector3.down * speed * Time.fixedDeltaTime);
        if (body.position.y < destroyBelowY) Destroy(gameObject);
    }
    public bool TryCatch() {
        if (caught) return false;
        caught = true;
        GetComponent<Collider>().enabled = false;
        Destroy(gameObject);
        return true;
    }
}}
