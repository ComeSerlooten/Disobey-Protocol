using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class EndingBall : MonoBehaviour
{
    [SerializeField] Cinemachine.CinemachineVirtualCamera cineCam;
    [SerializeField] Canvas endUI;
    [SerializeField] TMP_Text endText;
    [SerializeField] Image blackoutCurtain;

    public bool changeScene = false;
    // Start is called before the first frame update
    void Start()
    {
        endText.color = new Color(1, 1, 1, 0);
        blackoutCurtain.color = Color.black;
        blackoutCurtain.DOColor(new Color(0,0,0,0), 2f);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Ender") CenterAttention();
    }

    public void CenterAttention()
    {
        cineCam.Follow = this.transform;
        StartCoroutine(EndingCurtains());
    }

    IEnumerator EndingCurtains()
    {
        yield return new WaitForSeconds(3f);
        //Debug.Log("blackout");
        blackoutCurtain.DOColor(Color.black, 2f).OnComplete(() =>
        {
            StartCoroutine(ToMenuDelay());
        });

    }

    IEnumerator ToMenuDelay()
    {
        yield return new WaitForSeconds(2f);
        endText.DOColor(Color.white, 1f);
        yield return new WaitForSeconds(4f);
        if(changeScene) SceneManager.LoadScene(0);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
