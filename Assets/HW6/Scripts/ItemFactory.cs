using UnityEngine;
namespace HW6 {
public class ItemFactory : MonoBehaviour {
    public GameDirector director;
    public FallingItem applePrefab, bombPrefab;
    public Transform liveItems;
    public float cellSize = 2.2f;
    public float spawnHeight = 7f;
    [Min(0.1f)] public float interval = 1.1f;
    [Min(0.1f)] public float speed = 3f;
    [Range(0, 1)] public float bombRate = 0.15f;
    public bool progressiveDifficulty = true;
    [Min(0.1f)] public float middleInterval = 0.85f;
    [Min(0.1f)] public float middleSpeed = 3.8f;
    [Range(0, 1)] public float middleBombRate = 0.23f;
    [Min(0.1f)] public float finalInterval = 0.65f;
    [Min(0.1f)] public float finalSpeed = 4.6f;
    [Range(0, 1)] public float finalBombRate = 0.30f;
    float countdown;
    public int Stage { get {
        if (!progressiveDifficulty || !director) return 1;
        float progress = 1f - director.Remaining / Mathf.Max(1f, director.duration);
        return progress < 1f/3f ? 1 : (progress < 2f/3f ? 2 : 3);
    }}
    public void ResetFactory() { countdown = 1f; }
    void Update() {
        if (!director || !director.Running) return;
        countdown -= Time.deltaTime;
        if (countdown > 0) return;
        int stage = Stage;
        float delay = stage == 1 ? interval : stage == 2 ? middleInterval : finalInterval;
        float fallSpeed = stage == 1 ? speed : stage == 2 ? middleSpeed : finalSpeed;
        float chance = stage == 1 ? bombRate : stage == 2 ? middleBombRate : finalBombRate;
        countdown = Mathf.Max(0.1f, delay);
        FallingItem prefab = Random.value < chance ? bombPrefab : applePrefab;
        if (!prefab) return;
        Vector3 position = new Vector3(Random.Range(-1, 2)*cellSize, spawnHeight, Random.Range(-1, 2)*cellSize);
        FallingItem item = Instantiate(prefab, position, Quaternion.identity, liveItems);
        item.Initialize(director, Mathf.Max(0.1f, fallSpeed));
    }
}}
