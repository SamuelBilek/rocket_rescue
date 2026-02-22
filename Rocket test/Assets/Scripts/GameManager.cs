using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public enum GameState
{
    Menu,
    Playing,
}

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    private GameState _gameState = GameState.Menu;
    private bool _isGameOver = false;
    [SerializeField] private int _maxSavedCount = 10;
    [SerializeField] private int _currentSavedCount = 0;
    public int MaxSavedCount { get => _maxSavedCount; }
    public int CurrentSavedCount { get => _currentSavedCount;  set => _currentSavedCount = value; }
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            {
                SceneManager.LoadScene("MainMenu");
            }
        }
        if (SceneManager.GetActiveScene().name.StartsWith("Level") && _gameState != GameState.Playing)
        {
            _gameState = GameState.Playing;
            _isGameOver = false;
            SoundManager.Instance.StopMusic();
            SoundManager.Instance.PlayAmbiance();
        }
        else if (!SceneManager.GetActiveScene().name.StartsWith("Level"))
        {
            _gameState = GameState.Menu;
            SoundManager.Instance.PlayMenuMusic();
            SoundManager.Instance.StopAmbiance();
        }
        if (_gameState == GameState.Playing)
        {
            if (_isGameOver)
            {
                return;
            }
            if (CurrentSavedCount >= MaxSavedCount)
            {
                _isGameOver = true;
                StartCoroutine(DelayedEndScreen(1f, true));
            }
            Robot robot = FindFirstObjectByType<Robot>();
            Rocket rocket = FindFirstObjectByType<Rocket>();
            FuelTank rocketFuelTank = rocket.GetComponent<FuelTank>();
            if ((robot.Energy <= 0f && rocketFuelTank.IsEmpty()) || rocket.HitPoints <= 0)
            {
                _isGameOver = true;
                StartCoroutine(DelayedEndScreen(2f, false));
            }
        }
        else
        {
            CurrentSavedCount = 0;
        }
    }

    private IEnumerator DelayedEndScreen(float delaySeconds, bool win)
    {
        yield return new WaitForSeconds(delaySeconds);
        if (win)
        {
            SceneManager.LoadScene("WinScreen");
        }
        else
        {
            SceneManager.LoadScene("LossScreen");
        }
    }
}
