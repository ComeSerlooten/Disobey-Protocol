using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DetectGround : MonoBehaviour
{
    public bool isOnGround = false;
    public bool doCheck = true;
    bool isChecking = false;
    [SerializeField] [Range(0.05f, 1f)] float checkInterval = .1f;
    [SerializeField] float range = .5f;
    [SerializeField] LayerMask layersToCheck;
    [SerializeField] bool showDebug = true;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    IEnumerator CheckRay()
    {
        isChecking = true;
        while (doCheck)
        {
            
            RaycastHit2D[] hits = Physics2D.RaycastAll(transform.position, Vector2.down, range, layersToCheck);
            if(showDebug) Debug.DrawRay(transform.position, Vector3.down * range, Color.green, .1f);

            isOnGround = (hits.Length > 0);
            

            yield return new WaitForSeconds(checkInterval);
        }
        isChecking = false;
        yield break;
    }

    // Update is called once per frame
    void Update()
    {
        if (doCheck && !isChecking) StartCoroutine(CheckRay());

        if (!doCheck && isChecking)
        {
            StopCoroutine(CheckRay());
            isChecking = false;
        }
    }
}
