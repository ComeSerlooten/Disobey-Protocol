using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using TMPro;

public class TextShower : MonoBehaviour
{
    [SerializeField] SpriteRenderer indicator;
    [SerializeField] TMP_Text text;

    [SerializeField] bool singleUse = false;
    bool used = false;

    Color onColor;
    Color offColor;

    // Start is called before the first frame update
    void Awake()
    {
        indicator.enabled = false;
        
        onColor = text.color;
        onColor.a = 1;

        offColor = text.color;
        offColor.a = 0;

        text.color = offColor;
    }

    public void PlayerIn()
    {
        if(!(used && singleUse))
        {
            text.DOKill();
            text.DOColor(onColor, .5f);
            SoundManagers.PlaySound(SoundManagers.textAppear, transform.position);
        }
        used = true;
    }

    public void PlayerOut()
    {
        text.DOKill();
        text.DOColor(offColor, 1f);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
