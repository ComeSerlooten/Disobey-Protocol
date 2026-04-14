using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MachineSpitter : MonoBehaviour
{
    public bool manualSpit = false;
    public bool keepSpitting = false;
    bool isSpitting = false;
    [Space]
    [SerializeField] float spitDelay = 1f;
    [SerializeField] GameObject itemToDrop;
    [SerializeField] Transform spawnLocation;
    [SerializeField] bool hasLimitedDrops = true;
    public int maxItem = 1;
    public int count = 0;
    [Space]
    [SerializeField] Animator anim;

    // Start is called before the first frame update
    void Start()
    {
        if (anim == null) anim = GetComponent<Animator>();
    }

    public void Spit()
    {
        SoundManagers.PlaySound(SoundManagers.spitter, transform.position);
        isSpitting = true;
        anim.SetTrigger("Spit");
    }

    public void DoDrop()
    {
        
        if(count>0 && !(hasLimitedDrops && count > maxItem))
        {
            if (itemToDrop)
            {
                SoundManagers.PlaySound(SoundManagers.metalHit1, transform.position);
                GameObject.Instantiate(itemToDrop, spawnLocation.position, Quaternion.Euler(0, 0, Random.Range(-45f, 45f)));
            }
        }
        count++;
    }

    public void SpitDone()
    {
        StartCoroutine(DelayBeforActive());
    }

    IEnumerator DelayBeforActive()
    {
        yield return new WaitForSeconds(spitDelay);
        if(!keepSpitting) isSpitting = false;
        else Spit();
    }

    // Update is called once per frame
    void Update()
    {
        if(manualSpit && ! isSpitting && !(hasLimitedDrops && count > maxItem))
        {
            Spit();
            manualSpit = false;
        }

        if(keepSpitting && ! isSpitting && !(hasLimitedDrops && count > maxItem))
        {
            Spit();
        }
    }
}
