using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Interactor : MonoBehaviour
{
    CharacterMovement mover;
    [SerializeField] [Range(.5f, 2f)] float range;
    [SerializeField] [Range(-2f, 2f)] float forwardOffset;
    [SerializeField] LayerMask layersToCheck;

    [SerializeField] bool doDetect = true;
    bool isDetecting = false;
    [Space]
    public Interactable currentSelection;
    [Space]
    public bool canInteract = true;


    // Start is called before the first frame update
    void Start()
    {
        mover = GetComponent<CharacterMovement>();

    }

    IEnumerator SearchInteractable()
    {
        isDetecting = true;
        while (doDetect)
        {
            if(!mover.inBall)
            {
                RaycastHit2D[] hits = Physics2D.CircleCastAll(transform.position + transform.right * forwardOffset, range, transform.right, 0, layersToCheck);

                Interactable closest = null;
                float closestDist = range * 4;
                bool foundInteractable = false;

                foreach (RaycastHit2D hit in hits)
                {
                    if (hit.transform.GetComponent<Interactable>())
                    {
                        if (hit.transform.GetComponent<Interactable>().enabled && hit.transform.GetComponent<Interactable>().canBeInteracted)
                        {
                            float distToHit = ((Vector2)(hit.point) - (Vector2)(transform.position + transform.forward * forwardOffset)).magnitude;
                            if (distToHit < closestDist)
                            {
                                closestDist = distToHit;
                                closest = hit.transform.GetComponent<Interactable>();
                                foundInteractable = true;
                            }
                        }
                    }
                }

                if (foundInteractable)
                {
                    if (currentSelection != closest)
                    {
                        if (currentSelection != null) currentSelection.Glow(false);
                        currentSelection = closest; ;
                        currentSelection.Glow(true);
                    }
                }
                else
                {
                    if (currentSelection != null)
                    {
                        currentSelection.Glow(false);
                    }
                    currentSelection = null;
                }

            }
            else
            {
                if (currentSelection != null)
                {
                    currentSelection.Glow(false);
                }
                currentSelection = null;
            }
            yield return new WaitForSeconds(.1f);

        }
        isDetecting = false;
    }

    // Update is called once per frame
    void Update()
    {

        if (doDetect && !isDetecting) StartCoroutine(SearchInteractable());
        else if (!doDetect && isDetecting) { StopCoroutine(SearchInteractable()); isDetecting = false; }

        if(canInteract && !mover.inBall)
        {
            if(currentSelection != null && Input.GetKeyDown(ControlValues.interact))
            {
                currentSelection.Use();
            }
        }

    }
}
