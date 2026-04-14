using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CableDisplay : MonoBehaviour
{
    [SerializeField] LineRenderer cable;
    [SerializeField] Gradient offColor;
    [SerializeField] Gradient onColor;

    public bool cableOn = false;

    // Start is called before the first frame update
    void Start()
    {
        cable.colorGradient = (cableOn)? onColor : offColor;
    }

    [ContextMenu("CableOn")]
    void TurnOn()
    {
        SetTurnedOn(true);
    }

    [ContextMenu("CableOff")]
    void TurnOff()
    {
        SetTurnedOn(false);
    }

    public void SetTurnedOn(bool state)
    {
        SoundManagers.PlaySound(SoundManagers.electricBuzz, cable.GetPosition(0));
        SoundManagers.PlaySound(SoundManagers.electricBuzz, cable.GetPosition(cable.positionCount-1));

        cable.colorGradient = (state) ? onColor : offColor;
        cableOn = state;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
