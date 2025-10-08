//https://gamedev.stackexchange.com/questions/167317/scale-camera-to-fit-screen-size-unity
using UnityEngine;

[ExecuteInEditMode]
[RequireComponent(typeof(Camera))]
public class GameplayCamera : MonoBehaviour
{
    public float sceneWidth = 10;
    public float sceneHeight = 10;
    Camera _camera;
    void Start() {
        _camera = GetComponent<Camera>();
    }

    // Adjust the camera's height so the desired scene width fits in view
    // even if the screen/window size changes dynamically.
    void Update() {
        _camera.orthographicSize = Mathf.Max(GetDesiredWidth(), GetDesiredHeight());
    }

    float GetDesiredWidth() {
       float unitsPerPixel = sceneWidth / Screen.width;
       return 0.5f * unitsPerPixel * Screen.height;
    }
    float GetDesiredHeight() {
        float unitsPerPixel = sceneHeight / Screen.height;

        return 0.5f * unitsPerPixel * Screen.width;
    }

    private void OnDrawGizmos() {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireCube(transform.position, new Vector3(sceneWidth, sceneHeight * 2));
    }

}
