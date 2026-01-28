using UnityEngine;

public enum GameState
{
    MainMenu,
    Upgrade,
    Drilling,
    GameOver,
    Village,
}

public class GameManagerState : MonoBehaviour
{
    public static GameManagerState Instance { get; private set; }

    [SerializeField] private Player _player;
    [SerializeField] private UIManager uiManager;


    private GameState currentState;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

    }

    private void Start()
    {
        Debug.Log("[GameManager] ▶ Старт игры");
        SetState(GameState.MainMenu);
    }

    public void SetState(GameState newState)
    {
        if (currentState == newState)
        {
            Debug.Log($"[GameManager] ⚠ Попытка перейти в то же состояние: {newState}");
            return;
        }

        Debug.Log($"[GameManager] 🌀 Переход из {currentState} → {newState}");
        OnExitState(currentState);
        currentState = newState;
        OnEnterState(currentState);
    }

    private void OnEnterState(GameState state)
    {
        Debug.Log($"[GameManager] ⬆ Вход в состояние: {state}");

        switch (state)
        {
            case GameState.MainMenu:
                uiManager.ShowStartMenu(true);
                break;

            case GameState.Drilling:
                //spawner.StartSpawn();
                uiManager.ShowGameUI(true);
                _player.StartMove();
                break;

            case GameState.GameOver:
                Debug.Log("[GameManager] 💀 Игра окончена");
                uiManager.ShowGameUI(false);
                uiManager.ShowGameOverUI(true);
                _player.StopMove();
                break;

            case GameState.Upgrade:
                Debug.Log("[GameManager] 📖 Показ сюжетного экрана");
                uiManager.ShowUpgradeMenu(true);
                break;
        }
    }

    private void OnExitState(GameState state)
    {
        Debug.Log($"[GameManager] ⬇ Выход из состояния: {state}");

        switch (state)
        {
            case GameState.MainMenu:
                uiManager.ShowStartMenu(false);
                break;
        }
    }
}
