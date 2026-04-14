using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PauseMenu : MonoBehaviour
{
    float defaultTimeScale;
    bool isPaused = false;
    [SerializeField] CharacterMovement charaMove;
    [SerializeField] Transform pauseScreen;
    [Space]
    [SerializeField] Transform menuConfirmationScreen;
    [SerializeField] Transform quitConfirmationScreen;
    [SerializeField] Transform settingsScreen;
    [Space]
    [SerializeField] List<Transform> mainButtons;
    [SerializeField] Button ZQSDButton;
    [SerializeField] Button WASDButton;

    // Start is called before the first frame update
    void Start()
    {
        defaultTimeScale = Time.timeScale;
        menuConfirmationScreen.gameObject.SetActive(false);
        quitConfirmationScreen.gameObject.SetActive(false);
        settingsScreen.gameObject.SetActive(false);

        if(ControlValues.up == KeyCode.Z)
        {
            ZQSDButton.GetComponent<Image>().color = Color.grey;
            WASDButton.GetComponent<Image>().color = Color.white;
        }
        else
        {
            ZQSDButton.GetComponent<Image>().color = Color.white;
            WASDButton.GetComponent<Image>().color = Color.grey;
        }
    }

    public void Pause(bool pause)
    {
        SoundManagers.PlaySound(SoundManagers.simpleActivation, charaMove.transform.position);
        Time.timeScale = (pause) ? 0 : defaultTimeScale;
        charaMove.enabled = !pause;

        CancelMenu();
        CancelQuit();
        QuitSettings();

        pauseScreen.gameObject.SetActive(pause);

        isPaused = pause;
    }

    public void Resume()
    {
        Pause(false);
    }

    void ButtonsEnabling(bool state)
    {
        foreach(Transform t in mainButtons)
        {
            t.gameObject.SetActive(state);
        }
    }

    void ButtonsBlocking(bool state)
    {
        foreach(Transform t in mainButtons)
        {
            t.GetComponent<Button>().interactable = state;
        }
    }

    public void ToMenu()
    {
        SoundManagers.PlaySound(SoundManagers.simpleClick, charaMove.transform.position);
        ButtonsBlocking(false);
        menuConfirmationScreen.gameObject.SetActive(true);
    }

    public void ConfirmMenu()
    {
        SoundManagers.PlaySound(SoundManagers.simpleClick, charaMove.transform.position);
        SceneManager.LoadScene(0);
    }

    public void CancelMenu()
    {
        SoundManagers.PlaySound(SoundManagers.simpleClick, charaMove.transform.position);
        ButtonsBlocking(true);
        menuConfirmationScreen.gameObject.SetActive(false);
    }

    public void Settings()
    {
        SoundManagers.PlaySound(SoundManagers.simpleClick, charaMove.transform.position);
        ButtonsEnabling(false);
        settingsScreen.gameObject.SetActive(true);
    }

    public void SelectZQSD()
    {
        SoundManagers.PlaySound(SoundManagers.simpleClick, charaMove.transform.position);
        SetCommandScheme(false);
        ZQSDButton.GetComponent<Image>().color = Color.white;
        WASDButton.GetComponent<Image>().color = Color.grey;
    }

    public void SelectWASD()
    {
        SoundManagers.PlaySound(SoundManagers.simpleClick, charaMove.transform.position);
        SetCommandScheme(true);
        ZQSDButton.GetComponent<Image>().color = Color.grey;
        WASDButton.GetComponent<Image>().color = Color.white;
    }

    void SetCommandScheme(bool useWASD)
    {
        if (useWASD)
        {
            ControlValues.up = KeyCode.W;
            ControlValues.left = KeyCode.A;
            ControlValues.down = KeyCode.S;
            ControlValues.right = KeyCode.D;
        }
        else
        {
            ControlValues.up = KeyCode.Z;
            ControlValues.left = KeyCode.Q;
            ControlValues.down = KeyCode.S;
            ControlValues.right = KeyCode.D;
        }
    }

    public void QuitSettings()
    {
        SoundManagers.PlaySound(SoundManagers.simpleClick, charaMove.transform.position);

        ButtonsEnabling(true);
        settingsScreen.gameObject.SetActive(false);
    }

    public void Quit()
    {
        SoundManagers.PlaySound(SoundManagers.simpleClick, charaMove.transform.position);
        ButtonsBlocking(false);
        quitConfirmationScreen.gameObject.SetActive(true);
    }

    public void ConfirmQuit()
    {
        SoundManagers.PlaySound(SoundManagers.simpleClick, charaMove.transform.position);
        Application.Quit();
    }

    public void CancelQuit()
    {
        SoundManagers.PlaySound(SoundManagers.simpleClick, charaMove.transform.position);
        ButtonsBlocking(true);
        quitConfirmationScreen.gameObject.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.Escape))
        {
            Pause(!isPaused);
        }
    }
}
