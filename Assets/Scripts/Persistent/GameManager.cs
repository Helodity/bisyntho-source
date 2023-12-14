using System.Collections.Generic;
using UnityEngine;

public class GameManager : PersistentSingleton<GameManager> {
    public GameSettings CurrentGameSettings { get; private set; }

    [Header("Fruit Visuals")]
    public Sprite CircleSprite;
    public Sprite SquareSprite;
    public Sprite TriangleSprite;
    public List<Color> SizeColors;
    public List<Sprite> FaceSprites;
    public Color UnmergableColor;

    [Header("Fruit Size")]
    [SerializeField] float ScalePerSize;
    [SerializeField] float SmallFruitScaleAdder;
    [SerializeField] int SmallFruitCutoff;
    [SerializeField] float MassPerSize;

    #region GameSettings
    public void SetGameSettings(GameSettings newGameSettings) {
        CurrentGameSettings = newGameSettings;
    }
    public void SetGameSettings(GameModifierSO newGameSettings) {
        GameSettings settings = new GameSettings(newGameSettings);
        CurrentGameSettings = settings;
    }
    #endregion

    #region FruitData
    public FruitData GetMainMenuFruitData(int size) {
        Sprite sprite = FaceSprites[size % FaceSprites.Count];
        Color color = SizeColors[size % SizeColors.Count];
        float scale = GetFruitScale(size);
        float mass = 1;
        return new FruitData(size, scale, mass, sprite, color, FruitShape.Circle);
    }
    public FruitData GetFruitData(int size, FruitShape shape = FruitShape.Circle) {
        Sprite sprite = FaceSprites[size % FaceSprites.Count];
        Color color = SizeColors[size % SizeColors.Count];
        float scale = GetFruitScale(size);
        float mass = GetFruitMass(size);
        return new FruitData(size, scale, mass, sprite, color, shape);
    }
    public FruitData GetUnmergableFruit(FruitShape shape = FruitShape.Circle) {
        int size = 0;
        Sprite sprite = FaceSprites[size % FaceSprites.Count];
        Color color = UnmergableColor;
        float scale = GetFruitScale(size);
        float mass = GetFruitMass(size);
        return new FruitData(size, scale, mass, sprite, color, shape, false);
    }
    float GetFruitScale(int size) {
        return (1 + size) * ScalePerSize + Mathf.Max(SmallFruitCutoff - size, 0) * SmallFruitScaleAdder;
    }
    float GetFruitMass(int size) {
        float mass = (1 + size) * MassPerSize;
        switch(CurrentGameSettings.MassModifier) {
            case MassModifier.Light:
                mass = Mathf.Pow(mass, 0.3f);
                break;
            case MassModifier.Heavy:
                mass = Mathf.Pow(mass, 2);
                break;
            case MassModifier.Immovable:
                mass = Mathf.Pow(mass, 3);
                break;
        }
        return mass;
    }
    #endregion

    #region Resolution
    public static void SetScreenSize(Vector2Int size, bool fullscreen) {
        Screen.SetResolution(size.x, size.y, fullscreen);
    }
    public static void SetScreenSize(Vector2Int size) {
        SetScreenSize(size, Screen.fullScreen);
    }
    public static void SetFullscreen(bool fullscreen) {
        Screen.fullScreen = fullscreen;
    }
    public static void SetRefreshRate(int rate) {
        Application.targetFrameRate = rate;
    }
    #endregion
}
