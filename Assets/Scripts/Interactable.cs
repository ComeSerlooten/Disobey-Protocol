using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Interactable : MonoBehaviour
{
    [SerializeField] List<SpriteRenderer> outlinables = new List<SpriteRenderer>();
    public List<Material> outlineMats = new List<Material>();
    public float delayBeforeUse = .5f;
    public bool canBeInteracted = true;

    [SerializeField] List<CableDisplay> cables = new List<CableDisplay>();
    protected bool hasCables;

    // Start is called before the first frame update
    protected void Start()
    {
        foreach(SpriteRenderer sr in outlinables)
        {
            outlineMats.Add(sr.material);
        }


        hasCables = (cables.Count > 0);
    }

    public void DoCables(bool state)
    {
        if (hasCables)
        {
            foreach (CableDisplay cd in cables)
            {
                cd.SetTurnedOn(state);
            }
        }
    }

    public virtual void Use()
    { StartCoroutine(DelayBetweenUse(delayBeforeUse)); }

    public virtual void Glow(bool state)
    {
        if(state)
        {
            //Debug.Log(outlineMats.Count);
            foreach(Material m in outlineMats)
            {
                m.SetFloat("_OutlineEnabled", 1);
            }
        }
        else
        {
            foreach (Material m in outlineMats)
            {
                m.SetFloat("_OutlineEnabled", 0);
            }
        }
    }

    public IEnumerator DelayBetweenUse(float delay)
    {
        canBeInteracted = false;
        yield return new WaitForSeconds(delay);
        canBeInteracted = true;
    }

    private void OnDestroy()
    {
        foreach(Material m in outlineMats)
        {
            Destroy(m);
        }
    }

    public void SetInteractability(bool state)
    {
        canBeInteracted = state;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
