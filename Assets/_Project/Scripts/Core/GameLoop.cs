using UnityEngine;

/// <summary>
/// Game Loop - Quản lý vòng lặp game chính
/// Wave management, game states
/// </summary>
public class GameLoop : MonoBehaviour
{
    public enum GameState
    {
        Menu,
        Preparation,
        Playing,
        Paused,
        Victory,
        GameOver
    }

    [Header("Game State")]
    [SerializeField] private GameState currentState = GameState.Menu;

    [Header("Game Settings")]
    [SerializeField] private int startingMana = 1000;
    [SerializeField] private int currentMana;
    [SerializeField] private int baseHealth = 100;
    [SerializeField] private int currentBaseHealth;

    [Header("Wave Settings")]
    [SerializeField] private int currentWave = 0;
    [SerializeField] private int maxWaves = 10;
    [SerializeField] private float timeBetweenWaves = 30f;

    private static GameLoop _instance;
    public static GameLoop Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindObjectOfType<GameLoop>();
            }
            return _instance;
        }
    }

    void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }
        _instance = this;
        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
        InitializeGame();
    }

    void Update()
    {
        switch (currentState)
        {
            case GameState.Playing:
                UpdatePlayingState();
                break;
            case GameState.Paused:
                // Game paused
                break;
        }
    }

    private void InitializeGame()
    {
        currentMana = startingMana;
        currentBaseHealth = baseHealth;
        currentWave = 0;
        ChangeState(GameState.Preparation);
    }

    private void UpdatePlayingState()
    {
        // TODO: Update game logic
        CheckWinCondition();
        CheckLoseCondition();
    }

    public void ChangeState(GameState newState)
    {
        currentState = newState;
        Debug.Log($"Game state changed to: {newState}");

        switch (newState)
        {
            case GameState.Preparation:
                OnPreparationStart();
                break;
            case GameState.Playing:
                OnPlayingStart();
                break;
            case GameState.Victory:
                OnVictory();
                break;
            case GameState.GameOver:
                OnGameOver();
                break;
        }
    }

    private void OnPreparationStart()
    {
        Debug.Log("Preparation phase - Place your defenders!");
        // TODO: Show UI, allow tower placement
    }

    private void OnPlayingStart()
    {
        Debug.Log("Wave started!");
        currentWave++;
        // TODO: Spawn enemies via WaveManager
    }

    private void OnVictory()
    {
        Debug.Log("Victory! You defended successfully!");
        // TODO: Show victory screen
    }

    private void OnGameOver()
    {
        Debug.Log("Game Over! Your base was destroyed!");
        // TODO: Show game over screen
    }

    private void CheckWinCondition()
    {
        if (currentWave >= maxWaves)
        {
            ChangeState(GameState.Victory);
        }
    }

    private void CheckLoseCondition()
    {
        if (currentBaseHealth <= 0)
        {
            ChangeState(GameState.GameOver);
        }
    }

    #region Resource Management

    public bool SpendMana(int amount)
    {
        if (currentMana >= amount)
        {
            currentMana -= amount;
            Debug.Log($"Spent {amount} mana. Remaining: {currentMana}");
            return true;
        }
        Debug.LogWarning("Not enough mana!");
        return false;
    }

    public void AddMana(int amount)
    {
        currentMana += amount;
        Debug.Log($"Gained {amount} mana. Total: {currentMana}");
    }

    public void DamageBase(int damage)
    {
        currentBaseHealth -= damage;
        Debug.Log($"Base took {damage} damage. Health: {currentBaseHealth}/{baseHealth}");

        if (currentBaseHealth <= 0)
        {
            CheckLoseCondition();
        }
    }

    #endregion

    #region Getters

    public GameState CurrentState => currentState;
    public int CurrentMana => currentMana;
    public int CurrentWave => currentWave;
    public int CurrentBaseHealth => currentBaseHealth;

    #endregion
}
