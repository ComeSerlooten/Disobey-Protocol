using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Cinemachine;
using UnityEngine.Events;

public class CameraPointOfInterest : MonoBehaviour
{
    [SerializeField] CinemachineVirtualCamera cineCam;
    [SerializeField] CharacterMovement character;
    [SerializeField] float timeBeforeFunction;
    [SerializeField] float timeAfterFunction;
    bool doingCall = false;

    public UnityEvent OnTriggerFunction;

    // Start is called before the first frame update
    void Start()
    {
        if(!cineCam) cineCam = (CinemachineVirtualCamera)Camera.main.GetComponent<CinemachineBrain>().ActiveVirtualCamera;
        if(!character) character = CharacterMovement.instance;
    }

    public void CallBackAndForth(bool triggerEvent = false)
    {
        StartCoroutine(BackAndForth(triggerEvent));
    }
    
    public void CallToPoint(bool triggerEvent = false)
    {
        StartCoroutine(ToPoint(triggerEvent));
    }
    
    public void CallBackFromPoint()
    {
        StartCoroutine(BackFromPoint());
    }
    
    IEnumerator BackAndForth(bool triggerEvent = false)
    {
        if(doingCall) yield break;
        doingCall = true;
                
        character.enabled = false;
        cineCam.Follow = this.transform;
        yield return new WaitForSeconds(timeBeforeFunction);
        if(triggerEvent) OnTriggerFunction.Invoke();
        
        yield return new WaitForSeconds(timeAfterFunction);
        cineCam.Follow = character.transform;
        character.enabled = true;
            
        doingCall = false;
        yield break;
    }
    
    
    IEnumerator ToPoint(bool triggerEvent = false)
    {
        if(doingCall) yield break;
        doingCall = true;
                
        //character.enabled = false;
        cineCam.Follow = this.transform;
        yield return new WaitForSeconds(timeBeforeFunction);
        if(triggerEvent) OnTriggerFunction.Invoke();
        //character.enabled = true;
        doingCall = false;
        yield break;
    }
    
    IEnumerator BackFromPoint()
    {
        if(doingCall) yield break;
        doingCall = true;
        //character.enabled = false;
        
        //yield return new WaitForSeconds(timeAfterFunction);
        cineCam.Follow = character.transform;
        //character.enabled = true;
            
        doingCall = false;
        yield break;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
