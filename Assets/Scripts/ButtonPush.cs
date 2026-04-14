using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;


public class ButtonPush : MonoBehaviour
{
    public bool isPressed = false;
    [SerializeField] bool triggerOnce = false;
    [SerializeField] bool hasBeenTriggered = false;
    bool disabled = false;

    [SerializeField] GameObject onButton;
    [SerializeField] GameObject offButton;

    public UnityEvent onPress;
    public UnityEvent onRelease;

    List<Collider2D> inTrigger = new List<Collider2D>();

    [SerializeField] List<CableDisplay> cables = new List<CableDisplay>();
    bool hasCables;

    // Start is called before the first frame update
    void Start()
    {
        onButton.SetActive(true);
        offButton.SetActive(false);

        hasCables = (cables.Count > 0);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(!disabled)
        {
            inTrigger.Add(collision);
            Press();
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if(!disabled)
        {
            inTrigger.Remove(collision);
            if (inTrigger.Count == 0) Release();
        }
    }

    void DoCables(bool state)
    {
        if(hasCables)
        {
            foreach (CableDisplay cd in cables)
            {
                cd.SetTurnedOn(state);
            }
        }
    }

    public void Press()
    {
        if(triggerOnce && hasBeenTriggered) return;
        
        SoundManagers.PlaySound(SoundManagers.buttonPress, transform.position);
        isPressed = true;
        onButton.SetActive(false);
        offButton.SetActive(true);

        onPress.Invoke();

        DoCables(true);
    }

    public void Release()
    {
        if(triggerOnce && hasBeenTriggered) return;
        hasBeenTriggered = true;
        
        SoundManagers.PlaySound(SoundManagers.buttonPress, transform.position);

        isPressed = false;

        onButton.SetActive(true);
        offButton.SetActive(false);

        onRelease.Invoke();

        DoCables(false);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
