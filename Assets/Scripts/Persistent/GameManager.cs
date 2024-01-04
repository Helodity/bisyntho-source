using NUnit.Framework;
using UnityEngine;

public class GameManager : PersistentSingleton<GameManager> {
    public GameSettings CurrentGameSettings { get; private set; }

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
    public FruitData GetFruitDisplay(int size, FruitShape shape = FruitShape.Circle, SkinPackSO skinpack = null, bool mergable = true) {
        if(!skinpack)
            skinpack = SkinManager.Instance.CurrentSkinPack;

        Sprite sprite = skinpack.GetFaceSprite(size);
        Color color = skinpack.GetColor(size, mergable);
        float scale = GetFruitScale(size);
        float mass = 1;
        return new FruitData(size, scale, mass, sprite, color, shape, mergable);
    }

    public FruitData GetFruitData(int size, FruitShape shape = FruitShape.Circle, SkinPackSO skinpack = null, bool mergable = true) {
        if(CurrentGameSettings == null)
            return GetFruitDisplay(size, shape, skinpack, mergable);
        if(!skinpack)
            skinpack = SkinManager.Instance.CurrentSkinPack;

        Sprite sprite = skinpack.GetFaceSprite(size);
        Color color = skinpack.GetColor(size, mergable);
        float scale = GetFruitScale(size);
        float mass = GetFruitMass(size);
        return new FruitData(size, scale, mass, sprite, color, shape, mergable);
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
