using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class GameplayManager : MonoBehaviour
{
    public delegate void FruitSizeDelegate(int size);
    public static event FruitSizeDelegate OnDiscoverSize;

    [Header("Fruits")]
    [SerializeField] Fruit CirclePrefab;
    [SerializeField] Fruit SquarePrefab;
    [SerializeField] Fruit TrianglePrefab;

    [Header("Map")]
    public float MapXMin;
    public float MapXMax;
    public float SpawnY;
    public float MediumFillLineY;
    public float HighFillLineY;
    public float LoseY;
    public List<NoDropZone> NoDropAreas;

    [Header("Menus")]
    [SerializeField] MenuTab LoseOverlay;
    [SerializeField] MenuTab PauseOverlay;
    [SerializeField] MenuTab SettingsOverlay;

    [Header("Objects")]
    [SerializeField] LineRenderer DropPreview;
    [SerializeField] ComboText ComboPrefab;
    [SerializeField] GameplayMusicManager MusicManager;
    [SerializeField] MenuController Menu;
    [SerializeField] float DropDelay;

    [Header("Gamepad")]
    [SerializeField] float BaseSensitivity;

    public Fruit ToDrop { get; private set; }
    public Fruit HeldFruit;
    public FruitData NextFruit;
    public static GameplayManager Instance;

    //Input
    InputAction MoveAction;
    InputAction HoldAction;
    InputAction DropAction;
    InputAction PauseAction;
    InputAction PointAction;
    Vector2 MoveAmt;
    Vector2 InputPos;

    [Header("Game State")]
    public int Score;
    public int FruitsSpawned;
    public int Combo;
    public Timer LoseTimer;
    public Timer DropTimer;
    public Timer ComboTimer;

    public GameplayMenuState CurMenuState = GameplayMenuState.Closed;
    void Awake()
    {
        Fruit.OnFruitMerge += Fruit_OnFruitMerge;
        AddInputEvents();
        Instance = this;
        LoseTimer = new Timer(3.2f, LoseGame);
        DropTimer = new Timer(DropDelay, null);
        ComboTimer = new Timer(1.0f, () => { Combo = 0; });
    }

    private void Start() {
        //Setup main menu
        Menu.RegisterTab(LoseOverlay);
        Menu.RegisterTab(PauseOverlay);
        Menu.RegisterTab(SettingsOverlay);
        SetGameplayMenuState(GameplayMenuState.Closed);
        FadeManager.Instance.StartFadeIn();

        NextFruit = GenerateFruit(0);
        SpawnNextFruit();
        NextFruit = GenerateFruit();
    }

    private void OnApplicationFocus(bool focus) {
        if(!focus) {
            if(CurMenuState == GameplayMenuState.Closed)
                SetGameplayMenuState(GameplayMenuState.Pause);
        }
    }
    private void AddInputEvents() {
        InputActionMap map = InputManager.CurrentInputSystem.actions.FindActionMap("Player");
        MoveAction = map.FindAction("Move");
        PointAction = map.FindAction("Point");
        DropAction = map.FindAction("Drop");
        HoldAction = map.FindAction("Hold");
        PauseAction = map.FindAction("Pause");
    }

    private void OnDisable() {
        Fruit.OnFruitMerge -= Fruit_OnFruitMerge;
    }

    private void Fruit_OnFruitMerge(Fruit m1) {
        int size = m1.GetSize();
        OnDiscoverSize?.Invoke(size);
        Combo++;
        ComboTimer.StartTimer(true);
        Score += 2 * Combo * size;
        if(Combo > 1) {
            ComboText comboText = Instantiate(ComboPrefab);
            comboText.Init(Combo, m1.transform.position);
        }
        SFXPlayer.PlaySFX(SoundEffectTypes.Combo, Combo);
        FruitsSpawned--;
    }

    void Update()
    {
        if(CurMenuState != GameplayMenuState.Closed) {
            Time.timeScale = 0;
            return;
        }
        Time.timeScale = 1;
        LoseTimer.Tick(Time.deltaTime);
        DropTimer.Tick(Time.deltaTime);
        ComboTimer.Tick(Time.deltaTime);

        CheckInputs();

        UpdateTargetPos();
        Vector2 targetPos = GetDropPosition(ToDrop.Data);

        ToDrop.transform.position = targetPos;

        UpdateDropPreview(targetPos);

        //Score check so the player can wait before dropping the first piece
        if(GameManager.Instance.CurrentGameSettings.AutoDrop && !DropTimer.IsRunning && Score > 0) {
            DropFruit();
        }

        if(FruitsOutsideBox() > 0) {
            if(!ComboTimer.IsRunning) {
                LoseTimer.StartTimer();
            } else {
                LoseTimer.PauseTimer();
            }
        } else {
            LoseTimer.StopTimer();
        }
    }

    void CheckInputs() {
        if(MoveAction.WasPerformedThisFrame()) {
            Vector2 value = MoveAction.ReadValue<Vector2>();
            OnInputMove(value);
        }
        if(MoveAction.WasReleasedThisFrame()) {
            Vector2 value = MoveAction.ReadValue<Vector2>();
            OnInputMove(value);
        }
        if(PointAction.WasPerformedThisFrame()) {
            Vector2 value = PointAction.ReadValue<Vector2>();
            OnInputPoint(value);
        }
        if(DropAction.WasReleasedThisFrame()) {
            OnInputDrop();
        }
        if(PauseAction.WasPerformedThisFrame()) {
            OnInputPause();
        }
        if(HoldAction.WasPerformedThisFrame()) {
            OnInputHold();
        }
    }

    private void UpdateTargetPos() {
        if(InputManager.GetCurrentInputMode() == InputMode.Mouse)
            return;
        InputPos.x = Mathf.Clamp(InputPos.x, MapXMin, MapXMax);
        InputPos.y = SpawnY;
        InputPos.x += MoveAmt.x * Time.deltaTime;
    }

    void UpdateDropPreview(Vector2 dropPos) {
        Vector2 startPos = new Vector2(dropPos.x, dropPos.y - ToDrop.Data.Scale / 2);
        RaycastHit2D[] hit = Physics2D.RaycastAll(startPos, Vector2.down);
        for(int i = 0; i < hit.Length; i++) {
            if(hit[i].collider.gameObject == ToDrop.gameObject) continue;
            if(hit[i].collider.isTrigger) continue;
            if(hit[i].collider.gameObject.layer != 0) continue;

            DropPreview.SetPosition(0, startPos);
            DropPreview.SetPosition(1, hit[i].point);
            break;
        }
    }

    FruitData GenerateFruit(int size = -1) {
        if(size == -1)
            size = Random.Range(GameManager.Instance.CurrentGameSettings.MinDropSize, GameManager.Instance.CurrentGameSettings.MaxDropSize);

        int fruitIndex = Random.Range(0, GameManager.Instance.CurrentGameSettings.EnabledShapes.Count);
        FruitShape shape = GameManager.Instance.CurrentGameSettings.EnabledShapes[fruitIndex];

        float rng = Random.Range(0, 1f);
        bool mergable = rng >= GameManager.Instance.CurrentGameSettings.UnblockableDropChance;
        if(!mergable)
            size = 0;
        return GameManager.Instance.GetFruitData(size, shape: shape, mergable: mergable);
    }

    void PressHold() {
        if(CurMenuState != GameplayMenuState.Closed) return;
        if(!GameManager.Instance.CurrentGameSettings.HoldEnabled) return;

        DropTimer.StartTimer(true);

        SFXPlayer.PlaySFX(SoundEffectTypes.Hold);
        if(HeldFruit == null) {
            HeldFruit = ToDrop;
            HeldFruit.gameObject.SetActive(false);
            SpawnNextFruit();
            ToDrop.SetData(NextFruit);
            NextFruit = GenerateFruit();
            return;
        }

        Fruit newData = HeldFruit;
        HeldFruit = ToDrop;
        ToDrop = newData;

        HeldFruit.gameObject.SetActive(false);
        ToDrop.gameObject.SetActive(true);
    }
    
    public Vector2 GetDropPosition(FruitData data) {
        Vector2 targetPos = InputPos;
        targetPos.x = Mathf.Clamp(targetPos.x, MapXMin + (data.Scale / 2), MapXMax - (data.Scale / 2));
        targetPos.y = SpawnY;
        return targetPos;
    }

    void LoseGame() {
        SetGameplayMenuState(GameplayMenuState.Lose);
    }

    void CompleteGame() {
        SaveHighscore();
        CurrencyData.AddCurrency(GetCurrencyReward());
    }

    void SaveHighscore() {
        if(Score > HighscoreData.GetHighScore()) {
            HighscoreData.SetHighscore(GameManager.Instance.CurrentGameSettings.GameMode, Score);
            SaveManager.Save();
        }
    }

    public int GetCurrencyReward() {
        return Score / 10;
    }

    void DropFruit() {
        DropTimer.StartTimer();
        SFXPlayer.PlaySFX(SoundEffectTypes.Drop);
        ToDrop.Drop();
        Score++;
        FruitsSpawned++;
        //Spawn the fruit in the next section
        SpawnNextFruit();

        //Create the new next fruit
        NextFruit = GenerateFruit();
        if(GameManager.Instance.CurrentGameSettings.NextPreviewEnabled)
            OnDiscoverSize?.Invoke(NextFruit.Size);
    }

    void SpawnNextFruit() {
        switch(NextFruit.Shape) {
            case FruitShape.Circle:
                ToDrop = Instantiate(CirclePrefab, GetDropPosition(NextFruit), Quaternion.identity);
                break;
            case FruitShape.Square:
                ToDrop = Instantiate(SquarePrefab, GetDropPosition(NextFruit), Quaternion.identity);
                break;
            case FruitShape.Triangle:
                ToDrop = Instantiate(TrianglePrefab, GetDropPosition(NextFruit), Quaternion.identity);
                break;

        }
        ToDrop.SetData(NextFruit);
        OnDiscoverSize?.Invoke(NextFruit.Size);
    }
    public int FruitsOutsideBox() {
        return FruitsAboveLine(LoseY);
    }

    public int FruitsAboveMediumFill() {
        return FruitsAboveLine(MediumFillLineY);
    }
    public int FruitsAboveHighFill() {
        return FruitsAboveLine(HighFillLineY);
    }

    int FruitsAboveLine(float minY) {
        Vector2 br = new Vector2(MapXMax, minY);
        //Literally some arbitrary number, surely nothing gets above this
        Vector2 tl = new Vector2(MapXMin, LoseY + 1000);

        Collider2D[] hits = Physics2D.OverlapAreaAll(br, tl);

        int amt = 0;

        for(int i = 0; i < hits.Length; i++) {
            Fruit fruit = hits[i].transform.GetComponent<Fruit>();
            if(!fruit) continue;
            if(fruit.Ignore) continue;
            amt++;
        }
        return amt;
    }

    bool IsValidDropPosition(Vector2 targetPos) {
        for(int i = 0; i < NoDropAreas.Count; i++) {
            if(!NoDropAreas[i])
                continue;
            if(!NoDropAreas[i].gameObject.activeInHierarchy)
                continue;
            if(NoDropAreas[i].PointInRange(targetPos)) {
                return false;
            }
        }
        return true;
    }

    public void RestartButton() {
        CompleteGame();
        SceneManager.LoadScene("Gameplay");
    }

    public void QuitButton() {
        CompleteGame();
        SFXPlayer.PlaySFX(SoundEffectTypes.ButtonClick);
        FadeManager.Instance.FadeToScene("MainMenu");
    }
    //Has to be an int since unity doesnt like enums working
    public void SetMenuStateButton(int state) {
        SFXPlayer.PlaySFX(SoundEffectTypes.ButtonClick);
        SetGameplayMenuState((GameplayMenuState)state);
    }
    public void HoldButton() {
        if(!CanReceiveGameplayButtons())
            return;
        PressHold();
    }
    void SetGameplayMenuState(GameplayMenuState state) {
        switch(state) {
            case GameplayMenuState.Closed:
                PauseOverlay.SetActive(false);
                SettingsOverlay.SetActive(false);
                LoseOverlay.SetActive(false);
                Menu.SelectTab(null);
                break;
            case GameplayMenuState.Pause:
                PauseOverlay.SetActive(true);
                SettingsOverlay.SetActive(false);
                LoseOverlay.SetActive(false);
                Menu.SelectTab(PauseOverlay);
                break;
            case GameplayMenuState.Settings:
                PauseOverlay.SetActive(false);
                SettingsOverlay.SetActive(true);
                LoseOverlay.SetActive(false);
                Menu.SelectTab(SettingsOverlay);
                break;
            case GameplayMenuState.Lose:
                PauseOverlay.SetActive(false);
                SettingsOverlay.SetActive(false);
                LoseOverlay.SetActive(true);
                Menu.SelectTab(LoseOverlay);
                break;
        }

        CurMenuState = state;
    }

    #region input
    bool CanReceiveGameplayButtons() {
        if(CurMenuState != GameplayMenuState.Closed)
            return false;
        return true;
    }
    public void OnInputMove(Vector2 value) {
        MoveAmt = value;
        float sensitivity = BaseSensitivity * ControllerData.GetSensitivity();
        MoveAmt *= sensitivity;
    }
    public void OnInputPoint(Vector2 value) {
        MoveAmt = Vector2.zero;
        if(value == Vector2.zero)
            return;
        InputPos = Camera.main.ScreenToWorldPoint(value);
    }
    public void OnInputDrop() {
        if(!CanReceiveGameplayButtons())
            return;
        if(DropTimer.IsRunning) 
            return;
        if(!IsValidDropPosition(InputPos)) 
            return;

        DropFruit();
    }
    public void OnInputHold() {
        if(!CanReceiveGameplayButtons())
            return;
        PressHold();
    }
    public void OnInputPause() {
        if(!CanReceiveGameplayButtons())
            return;
        SetMenuStateButton((int)GameplayMenuState.Pause);
    }
    #endregion

    private void OnDrawGizmos() {
        //Draw Map Edges
        Gizmos.color = Color.blue;
        Ray ray = new Ray(new Vector2(MapXMin, SpawnY), Vector2.down);
        Gizmos.DrawRay(ray);
        ray = new Ray(new Vector2(MapXMax, SpawnY), Vector2.down);
        Gizmos.DrawRay(ray);

        //Draw Lose Area
        Gizmos.color = Color.red;
        Vector2 r = new Vector2(MapXMax, LoseY);
        Vector2 l = new Vector2(MapXMin, LoseY);
        Gizmos.DrawLine(r, l);

        //Draw Lose Area
        Gizmos.color = Color.green;
        r = new Vector2(MapXMax, MediumFillLineY);
        l = new Vector2(MapXMin, MediumFillLineY);
        Gizmos.DrawLine(r, l);

        //Draw Lose Area
        Gizmos.color = Color.yellow;
        r = new Vector2(MapXMax, HighFillLineY);
        l = new Vector2(MapXMin, HighFillLineY);
        Gizmos.DrawLine(r, l);

    }
}