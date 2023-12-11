using UnityEngine;

public class FruitSpawner : MonoBehaviour
{
    [SerializeField] FruitPreview FruitPrefab;
    [Header("Spawn Delay")]
    [SerializeField] float MinSpawnDelay;
    [SerializeField] float MaxSpawnDelay;

    [Header("Spawn Location")]
    [SerializeField] Vector2 TopLeft;
    [SerializeField] Vector2 BottomRight;

    Timer SpawnTimer;
    void Start()
    {
        StartTimer();
    }

    private void Update() {
        SpawnTimer.Tick(Time.unscaledDeltaTime);
        if(!SpawnTimer.IsRunning)
            StartTimer();
    }
    void StartTimer() {
        float dur = Random.Range(MinSpawnDelay, MaxSpawnDelay);
        SpawnTimer = new Timer(dur, () => { OnTimerEnd(); });
        SpawnTimer.StartTimer();
    }
    void OnTimerEnd() {
        FruitData fruitData = GameManager.Instance.GetMainMenuFruitData(Random.Range(0, 5));
        Vector2 position = (Vector2)transform.position + new Vector2(Random.Range(TopLeft.x, BottomRight.x), Random.Range(TopLeft.y, BottomRight.y));
        fruitData.SpriteColor.a = 0.5f;
        FruitPreview newFruit = Instantiate(FruitPrefab, position, Quaternion.identity, transform);
        newFruit.transform.localScale = Vector3.one * fruitData.Scale;
        newFruit.SetData(fruitData);
    }

    private void OnDrawGizmos() {
        Gizmos.color = Color.yellow;

        Gizmos.DrawLine((Vector2)transform.position + TopLeft, (Vector2)transform.position + BottomRight);

    }

}
