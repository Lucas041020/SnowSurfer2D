using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using Unity.Cinemachine;

public enum LevelState
{
    Playing,
    Paused,
    Dying,
    Dead,
    Completed
}

public class LevelFlow : MonoBehaviour
{
    [SerializeField] private PlayerControler player;
    [SerializeField] private Rigidbody2D playerBody;
    [SerializeField] private CinemachineBrain cinemachineBrain;
    [SerializeField] private GameMenu gameMenu;
    [SerializeField] private string mainMenuSceneName = "Menu";

    public LevelState State { get; private set; } = LevelState.Playing;
    public bool IsPlaying => State == LevelState.Playing;

    private void Awake()
    {
        Time.timeScale = 1f;
    }

    private void Start()
    {
        gameMenu.HideMenu();
    }

    private void Update()
    {
        if (Keyboard.current == null ||
            !Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            return;
        }

        if (State == LevelState.Playing)
        {
            PauseGame();
        }
        else if (State == LevelState.Paused)
        {
            ContinueGame();
        }
    }

    public void PauseGame()
    {
        if (State != LevelState.Playing) return;

        State = LevelState.Paused;

        player.SetControlEnabled(false);
        Time.timeScale = 0f;

        gameMenu.ShowPauseMenu();
    }

    public void ContinueGame()
    {
        if (State != LevelState.Paused) return;

        State = LevelState.Playing;

        player.SetControlEnabled(true);
        gameMenu.HideMenu();

        Time.timeScale = 1f;
    }

    public bool TryBeginDeath()
    {
        if (State != LevelState.Playing) return false;

        // Cambiamos el estado antes de reproducir la animación.
        // Desde este instante ESC ya no puede abrir la pausa.
        State = LevelState.Dying;

        Time.timeScale = 1f;
        gameMenu.HideMenu();
        BlockPlayerForEnd();

        return true;
    }

    public void FinishDeath()
    {
        if (State != LevelState.Dying) return;

        State = LevelState.Dead;

        gameMenu.ShowDeathMenu();
        Time.timeScale = 0f;
    }

    public bool TryCompleteLevel()
    {
        if (State != LevelState.Playing) return false;

        State = LevelState.Completed;
        BlockPlayerForEnd();

        // El tiempo sigue avanzando para permitir el efecto
        // y la espera que utiliza FinishLine.
        return true;
    }

    private void BlockPlayerForEnd()
    {
        player.SetControlEnabled(false);

        playerBody.linearVelocity = Vector2.zero;
        playerBody.angularVelocity = 0f;
        playerBody.simulated = false;

        cinemachineBrain.enabled = false;
    }

    public void RestartLevel()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }

    public void GoToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(mainMenuSceneName);
    }
}
