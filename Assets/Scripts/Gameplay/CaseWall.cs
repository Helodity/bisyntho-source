using UnityEngine;

public class CaseWall : MonoBehaviour
{
    [SerializeField] PhysicsMaterial2D DefaultBouncinessMaterial;
    [SerializeField] PhysicsMaterial2D HighBouncinessMaterial;
    [SerializeField] PhysicsMaterial2D LowBouncinessMaterial;
    
    void Start()
    {
        Collider2D collider = GetComponent<Collider2D>();
        switch(GameManager.Instance.CurrentGameSettings.BouncinessModifier) {
            case BouncinessModifier.Default:
                collider.sharedMaterial = DefaultBouncinessMaterial;
                break;
            case BouncinessModifier.High:
                collider.sharedMaterial = HighBouncinessMaterial;
                break;
            case BouncinessModifier.Low:
                collider.sharedMaterial = LowBouncinessMaterial;
                break;
        }

    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
