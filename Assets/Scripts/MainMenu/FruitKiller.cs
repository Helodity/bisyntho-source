using UnityEngine;

public class FruitKiller : MonoBehaviour
{
    private void OnCollisionEnter2D(Collision2D collision) {
        FruitPreview fruit = collision.gameObject.GetComponent<FruitPreview>();
        if(fruit != null)
            Destroy(fruit.gameObject);
    }
    private void OnCollisionStay2D(Collision2D collision) {
        FruitPreview fruit = collision.gameObject.GetComponent<FruitPreview>();
        if(fruit != null)
            Destroy(fruit.gameObject);
    }
}
