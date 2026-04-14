using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BallStateForcer : MonoBehaviour
{
    public bool forcedBall = false;
    public bool active = true;
    CharacterMovement player = null;
    [Space]
    public bool hideColorOnPlay = true;

    // Start is called before the first frame update
    void Start()
    {
        GetComponent<SpriteRenderer>().enabled = !hideColorOnPlay;        
    }

    private void OnTriggerStay2D(Collider2D collision)
    {

        if (active && collision.GetComponent<CharacterMovement>())
        {
            player = collision.GetComponent<CharacterMovement>();
            if (forcedBall)
            {
                player.forceBall = true;
            }
            else
            {
                player.preventBall = true;
            }
        }
        
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if(collision.GetComponent<CharacterMovement>())
        {
            if (forcedBall)
            {
                player.forceBall = false;
            }
            else
            {
                player.preventBall = false;
            }
            player = null;
        }
        
    }

    // Update is called once per frame
    void Update()
    {
        if(player != null && !active)
        {
            if (forcedBall)
            {
                player.forceBall = false;
            }
            else
            {
                player.preventBall = false;
            }
            player = null;
        }
    }
}
