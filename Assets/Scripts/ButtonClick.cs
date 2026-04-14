using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class ButtonClick : Interactable
{
    public bool activate = false;
    bool isactive = false;
    
    [SerializeField] bool triggerOnce = false;
    [SerializeField] bool hasBeenTriggered = false;

    bool offMode = false;

    [SerializeField] GameObject onButton;
    [SerializeField] GameObject offButton;

    public UnityEvent onClick;

    // Start is called before the first frame update
    new void Start()
    {
        base.Start();

        onButton.SetActive(true);
        offButton.SetActive(false);
    }

    public override void Use()
    {
        base.Use();

        if(triggerOnce && hasBeenTriggered) return;
        hasBeenTriggered = true;

        SoundManagers.PlaySound(SoundManagers.buttonClick, transform.position);

        onClick.Invoke();
    }

    // Update is called once per frame
    void Update()
    {
        if (activate && !isactive) Use();

        if(!canBeInteracted && !offMode)
        {
            offMode = true;
            onButton.SetActive(false);
            offButton.SetActive(true);

            DoCables(true);
        }
        if (canBeInteracted && offMode)
        {
            offMode = false;
            onButton.SetActive(true);
            offButton.SetActive(false);

            DoCables(false);
        }

    }
}
