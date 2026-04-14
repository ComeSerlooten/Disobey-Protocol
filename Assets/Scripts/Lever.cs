using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class Lever : Interactable
{
    [SerializeField] SpriteRenderer leverSprite;
    [SerializeField] bool hasLight = false;
    [SerializeField] SpriteRenderer leverLight;
    [SerializeField] Color upLightColor;
    [SerializeField] Color downLightColor;
    [Space]
    [SerializeField] bool use = false;
    public bool flipped = false;

    public bool initialFlipped = false;


    public UnityEvent onUp;
    public UnityEvent onDown;

    // Start is called before the first frame update
    new void Start()
    {
        base.Start();
        if (initialFlipped)
        {
            flipped = true;
        }
        else flipped = false;

        if (hasCables) DoCables(flipped);

        if (hasLight) leverLight.color = (flipped) ? downLightColor : upLightColor;
        else leverLight.gameObject.SetActive(false);
    }

    public override void Use()
    {
        base.Use();
        flipped = !flipped;
        leverSprite.flipX = !leverSprite.flipX;

        SoundManagers.PlaySound(SoundManagers.leverClick, transform.position);

        if (flipped)
        {
            onDown.Invoke();
            DoCables(true);
        }
        else
        {
            onUp.Invoke();
            DoCables(false);
        }

        if (hasLight) leverLight.color = (flipped) ? downLightColor : upLightColor;
    }

    // Update is called once per frame
    void Update()
    {

        if(use)
        {
            Use();
            use = false;
        }
    }
}
