//FROM PROJECT ROROPE || REAL GAMES STUDIO
//************************************************
//https://realgamesss.weebly.com
//https://gamejolt.com/@RealGamesss
//https://realgamesss.newgrounds.com/
//https://real-games.itch.io/
//https://youtube.com/channel/UC_Adg-mo-IPg6uLacuQCZCQ
//************************************************

using UnityEngine;

[ExecuteInEditMode]
[AddComponentMenu("Image Effects/Pixelation")]
public class Pixelation : MonoBehaviour {
    public int w = 720;
    int h;

    int targetWidth;

    void Update() {
        float effectScale = SaveManager.GetFloat("post_process_pixel_strength", 1);
        targetWidth = Mathf.RoundToInt(Mathf.Lerp(Screen.width, w, effectScale));
        float ratio = Camera.main.pixelHeight / (float)Camera.main.pixelWidth;
        h = Mathf.RoundToInt(targetWidth * ratio);
    }

    void OnRenderImage(RenderTexture source, RenderTexture destination) {
        source.filterMode = FilterMode.Point;
        if(targetWidth <= 0 || h <= 0)
            return;
        RenderTexture buffer = RenderTexture.GetTemporary(targetWidth, h, -1);

        buffer.filterMode = FilterMode.Point;
        Graphics.Blit(source, buffer);
        Graphics.Blit(buffer, destination);
        RenderTexture.ReleaseTemporary(buffer);
    }
}
