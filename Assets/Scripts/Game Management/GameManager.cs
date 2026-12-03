using System;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class GameManager : MonoBehaviour
{
    // Indicates whether the player is using a gamepad or a keyboard
    [SerializeField]
    public static bool isController = false;
    
    [SerializeField]
    private PlayerInput playerInput;

    public Vector2 checkpointPosition;
    public GameObject player;
    public int starbits;
    public TMP_Text starbitCounter;
    public GameObject pauseMenu;
    public bool isPaused = false;
    public AudioMixer mainMixer;

    private void Start()
    {
        pauseMenu.SetActive(false);
    }

    private void LateUpdate()
    {
        var gamepad = 0.0;
        var keyboard = 0.0;

        if (Gamepad.current != null)
            gamepad = Gamepad.current.lastUpdateTime;
        keyboard = Keyboard.current.lastUpdateTime;
        isController = (gamepad > keyboard) ? true : false;
        
    }

    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            TogglePause();
        }

        if (Gamepad.current != null && Gamepad.current.selectButton.wasPressedThisFrame)
        {
            TogglePause();
        }
    }

    public void EnableUIMode()
    {
        playerInput.SwitchCurrentActionMap("UI");
    }

    public void EnableGameMode()
    {
        playerInput.SwitchCurrentActionMap("Player");
    }

    public void ResetToCheckpoint()
    {
        player.transform.position = new Vector3(checkpointPosition.x, checkpointPosition.y, -1);
        player.GetComponent<Armor>().RestoreArmor(100);
    }

    public void UpdateCheckpoint(Vector2 position)
    {
        checkpointPosition = position;
    }

    void OnEnable()
    {
        EventManager.OnPlayerDeath += ResetToCheckpoint;
        EventManager.OnCheckPointUpdate += UpdateCheckpoint;
    }

    void OnDisable()
    {
        EventManager.OnPlayerDeath -= ResetToCheckpoint;
        EventManager.OnCheckPointUpdate -= UpdateCheckpoint;
    }

    public void TogglePause()
    {
        if (isPaused)
        {
            //unpause
            isPaused = false;
            pauseMenu.SetActive(false);
            Time.timeScale = 1;
            return;
        }

        if (!isPaused)
        {
            //pause
            isPaused = true;
            EventSystem.current.SetSelectedGameObject(pauseMenu.transform.GetChild(1).GetChild(0).gameObject);
            pauseMenu.SetActive(true);
            Time.timeScale = 0f;
            return;
        }
    }

    public void OnMusicVolumeChange(float amount)
    {
        float voldB = Mathf.Log10(amount) * 20f;
        mainMixer.SetFloat("Music", voldB);
    }
    
    public void OnSoundEFXVolumeChange(float amount)
    {
        float voldB = Mathf.Log10(amount) * 20f;
        mainMixer.SetFloat("SoundEFX", voldB);
    }

    public void Quit()
    {
        print("quitting!");
        Application.Quit();
        //doesnt do anything for web player
    }
}
