using UnityEngine;

public class Fruit : MonoBehaviour {

    [Header("Physics")]
    [SerializeField] PhysicsMaterial2D DefaultBouncinessMaterial;
    [SerializeField] PhysicsMaterial2D HighBouncinessMaterial;
    [SerializeField] PhysicsMaterial2D LowBouncinessMaterial;

    [Header("Merge Physics")]
    [SerializeField] float MergeAngularVelocityScale;
    [SerializeField] float MergeSizeBounceScale;
    [SerializeField] float MergeConstantBounceScale;
    [SerializeField] float MaxMergeXVelocity;
    [SerializeField] float MinBounce;
    [SerializeField] float GrowDuration;
    [SerializeField] float MinMergeDelay;
    [SerializeField] float NearbyPullForce;
    [SerializeField] ParticleSystem MergeParticles;
    public delegate void FruitMergeDelegate(Fruit m1);
    public static event FruitMergeDelegate OnFruitMerge;

    public bool Ignore;

    public FruitData Data;
    Rigidbody2D Rigidbody;
    [SerializeField] Collider2D CollisionCollider;
    [SerializeField] Collider2D MergeCollider;
    [SerializeField] SpriteRenderer FaceRenderer;

    [SerializeField] Color UndroppableColor;
    SpriteRenderer MainRenderer;

    Vector3 targetScale;
    Vector3 lastScale;
    float TimeSinceLastDataChange;

    private void Awake() {
        Rigidbody = GetComponent<Rigidbody2D>();
        MainRenderer = GetComponent<SpriteRenderer>();
        Rigidbody.isKinematic = true;
        CollisionCollider.enabled = false;
        CollisionCollider.isTrigger = false;
        MergeCollider.enabled = false;
        MergeCollider.isTrigger = true;
        MainRenderer.sortingOrder += 2;
        FaceRenderer.sortingOrder += 2;
        Ignore = true;

        switch(GameManager.Instance.CurrentGameSettings.BouncinessModifier) {
            case BouncinessModifier.Default:
                CollisionCollider.sharedMaterial = DefaultBouncinessMaterial;
                break;
            case BouncinessModifier.High:
                CollisionCollider.sharedMaterial = HighBouncinessMaterial;
                break;
            case BouncinessModifier.Low:
                CollisionCollider.sharedMaterial = LowBouncinessMaterial;
                break;
        }
    }

    private void Update() {
        bool undroppable = GameplayManager.Instance.ToDrop == this && GameplayManager.Instance.DropTimer.IsRunning;
        Color c = undroppable ? UndroppableColor : Data.SpriteColor;
        MainRenderer.color = c;

        transform.localScale = Vector3.Lerp(lastScale, targetScale, Mathf.Clamp01(TimeSinceLastDataChange / GrowDuration));
        TimeSinceLastDataChange += Time.deltaTime;
    }

    public void Drop() {
        Rigidbody.isKinematic = false;
        CollisionCollider.enabled = true;
        MergeCollider.enabled = true;
        MainRenderer.sortingOrder -= 2;
        FaceRenderer.sortingOrder -= 2;
    }
    public void SetData(FruitData data) {
        Data = data;
        lastScale = targetScale;
        targetScale = Vector3.one * data.Scale;
        Rigidbody.mass = data.Mass;
        FaceRenderer.sprite = data.FaceSprite;
        MainRenderer.color = data.SpriteColor;
        MainRenderer.sprite = data.BodySprite;
        TimeSinceLastDataChange = 0;
    }

    void PostMergeEffects(Vector2 otherPos) {
        FruitData data = GameManager.Instance.GetFruitData(Data.Size + 1, shape: Data.Shape);
        SetData(data);
        Vector2 dir = ((Vector2)transform.position - otherPos).normalized;
        float bounceScale = Mathf.Max(MinBounce, Data.Size * MergeSizeBounceScale + MergeConstantBounceScale);
        Vector2 newVelocity = dir * bounceScale;
        newVelocity.x = Mathf.Clamp(newVelocity.x, -MaxMergeXVelocity, MaxMergeXVelocity);
        switch(GameManager.Instance.CurrentGameSettings.BouncinessModifier) {
            case BouncinessModifier.Low:
                float newMagnitude = newVelocity.magnitude / 2;
                newVelocity = newVelocity.normalized * newMagnitude;
                break;
            case BouncinessModifier.High:
                newMagnitude = newVelocity.magnitude * 2;
                newVelocity = newVelocity.normalized * newMagnitude;
                break;
        }
        Rigidbody.velocity = newVelocity;
        Rigidbody.angularVelocity = newVelocity.x * MergeAngularVelocityScale;
        TimeSinceLastDataChange = 0;
        var main = MergeParticles.main;
        main.startColor = data.SpriteColor;
        MergeParticles.Play();
    }

    public int GetSize() {
        return Data.Size;
    }

    private void OnCollisionEnter2D(Collision2D collision) {
        Fruit other = collision.gameObject.GetComponent<Fruit>();
        if(other == null)
            return;
        Ignore = false;
    }
    private void OnCollisionStay2D(Collision2D collision) {
        Fruit other = collision.gameObject.GetComponent<Fruit>();
        if(other == null)
            return;
        Ignore = false;
    }
    private void OnTriggerEnter2D(Collider2D collision) {
        Fruit other = collision.gameObject.GetComponent<Fruit>();
        TryMerge(other);
    }
    private void OnTriggerStay2D(Collider2D collision) {
        Fruit other = collision.gameObject.GetComponent<Fruit>();
        TryMerge(other);
    }

    void TryMerge(Fruit other) {
        if(!CanMerge(other))
            return;
        Merge(other);
        Ignore = false;
    }
    void Merge(Fruit other) {
        if(other.transform.position.y > transform.position.y) {
            other.Merge(this);
            return;
        }
        if(other.transform.position.y ==  transform.position.y && other.Rigidbody.velocity.sqrMagnitude > Rigidbody.velocity.sqrMagnitude) {
            other.Merge(this);
            return;
        }

        if(TimeSinceLastDataChange < MinMergeDelay || other.TimeSinceLastDataChange < MinMergeDelay) {
            return;
        }

        Vector2 otherPos = other.transform.position;
        Destroy(other.gameObject);
        PostMergeEffects(otherPos);
        OnFruitMerge?.Invoke(this);
    }

    bool CanMerge(Fruit other) {
        if(!other)
            return false;
        if(!Data.Mergable || !other.Data.Mergable)
            return false;
        if(Data.Size != other.Data.Size)
            return false;

        return true;
    }
}
