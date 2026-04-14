using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using DG.Tweening;
using TMPro;

public class MainMenu : MonoBehaviour
{
    [SerializeField] Image blackoutCurtain;
    [SerializeField] Transform spawnBallLocation;
    [SerializeField] GameObject spawnBallPrefab;

    [SerializeField] Transform optionMenu;
    [SerializeField] Transform baseMenu;

    [SerializeField] Button WASDButton;
    [SerializeField] Button ZQSDButton;

    [SerializeField] List<Button> buttons;

    [SerializeField] TMP_Text startText;
    [SerializeField] Color textColorAppear;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    public void Play()
    {
        //SoundManagers.PlaySound(SoundManagers.simpleClick, Camera.main.transform.position);

        GameObject go = GameObject.Instantiate(spawnBallPrefab, spawnBallLocation.position, Quaternion.identity);
        go.transform.localScale = new Vector3(3, 3, 1) * 1.9723f;
        StartCoroutine(PlayAction());
        foreach (Button b in buttons) b.enabled = false;

    }

    IEnumerator PlayAction()
    {
        yield return new WaitForSeconds(3f);
        blackoutCurtain.DOColor(Color.black, 2f).OnComplete(() => 
        {
            startText.DOColor(textColorAppear, 1f).OnComplete(() => { StartCoroutine(GoToGame()); });
        });
    }

    IEnumerator GoToGame()
    {
        yield return new WaitForSeconds(2f);
        Color invis = textColorAppear;
        invis.a = 0;
        startText.DOColor(invis, 1f);
        yield return new WaitForSeconds(1f);
        SceneManager.LoadScene(1);
    }

    public void Quit()
    {
        //SoundManagers.PlaySound(SoundManagers.simpleClick, Camera.main.transform.position);

        Application.Quit();
    }

    public void Options()
    {
        //SoundManagers.PlaySound(SoundManagers.simpleClick, Camera.main.transform.position);

        optionMenu.gameObject.SetActive(true);
        baseMenu.gameObject.SetActive(false);
    }

    public void QuitOptions()
    {
        //SoundManagers.PlaySound(SoundManagers.simpleClick, Camera.main.transform.position);

        optionMenu.gameObject.SetActive(false);
        baseMenu.gameObject.SetActive(true);
    }

    public void SelectZQSD()
    {
        //SoundManagers.PlaySound(SoundManagers.simpleClick, Camera.main.transform.position);

        SetCommandScheme(false);
        ZQSDButton.GetComponent<Image>().color = Color.white;
        WASDButton.GetComponent<Image>().color = Color.grey;
    }

    public void SelectWASD()
    {
        //SoundManagers.PlaySound(SoundManagers.simpleClick, Camera.main.transform.position);

        SetCommandScheme(true);
        ZQSDButton.GetComponent<Image>().color = Color.grey;
        WASDButton.GetComponent<Image>().color = Color.white;
    }

    void SetCommandScheme(bool useWASD)
    {
        if(useWASD)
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

    // Update is called once per frame
    void Update()
    {
        
    }
}
