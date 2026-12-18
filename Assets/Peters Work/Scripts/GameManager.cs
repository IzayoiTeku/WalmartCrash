using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public GameObject PauseObject;
    public GameObject WinObject;
    public GameObject LoseObject;
    public GameObject HTPObject;

    public GemTracker gemTracker;

    public static bool Paused = false;
    private bool GameEnded = false;

    void Start()
    {
        PauseObject.SetActive(false);
        WinObject.SetActive(false);
        LoseObject.SetActive(false);
        HTPObject.SetActive(false);

        Time.timeScale = 1f;
        Paused = false;
        GameEnded = false;
    }

    void Update()
    {
        if (GameEnded)
        {
            return;
        }

        if (Keyboard.current != null &&
            Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (Paused)
            {
                Resume();
            }
            else
            {
                Pause();
            }
        }
    }

    public void Pause()
    {
        if (GameEnded)
        {
            return;
        }

        PauseObject.SetActive(true);
        HTPObject.SetActive(false);

        Time.timeScale = 0f;
        Paused = true;
    }

    public void Resume()
    {
        if (GameEnded)
        {
            return;
        }

        PauseObject.SetActive(false);

        Time.timeScale = 1f;
        Paused = false;
    }

    public void Win()
    {
        if (GameEnded)
        {
            return;
        }

        GameEnded = true;

        // Award the green gem for completing the level
        if (gemTracker != null)
        {
            gemTracker.AwardGreenGem();
        }

        WinObject.SetActive(true);

        Time.timeScale = 0f;
        Paused = true;
    }

    public void Lose()
    {
        if (GameEnded)
        {
            return;
        }

        GameEnded = true;

        LoseObject.SetActive(true);

        Time.timeScale = 0f;
        Paused = true;
    }

    public void Menu()
    {
        SceneManager.LoadScene("MainMenu");
    }

    public void Play()
    {
        SceneManager.LoadScene("Layth_Level");
    }

    public void HowToPlayScene()
    {
        HTPObject.SetActive(true);
        PauseObject.SetActive(false);
    }

    public void ExitGame()
    {
        Application.Quit();
    }
}