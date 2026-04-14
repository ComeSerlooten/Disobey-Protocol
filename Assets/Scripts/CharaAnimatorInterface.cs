using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharaAnimatorInterface : MonoBehaviour
{
    [SerializeField] public Animator anim;

    [Space]
    [Header("Set AnimatorValues")]
    public bool idle = false;
    public bool walk = false;
    public bool jump = false;
    public bool onGround = false;
    public bool idleBreak = false;
    public bool ball = false;

    [Space]
    [Header("Current State of the Animation")]
    public bool isIdle = false;
    public bool isJumping = false;
    public bool isMidAir = false;
    public bool isLanding = false;
    public bool isIdleBreak = false;
    public bool isWalking = false;
    public bool isInBall = false;
    public bool isOutBall = false;
    //public bool isAttacking = false;
    //public bool gotHit = false;
    //public bool isDead = false;
    //public bool respawn = false;

    // Start is called before the first frame update
    void Start()
    {
        if (anim == null) anim = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        anim.SetBool("Idle", idle);
        anim.SetBool("Walk", walk);
        anim.SetBool("Jump", jump);
        anim.SetBool("OnGround", onGround);
        anim.SetBool("Ball", ball);

        isIdle = anim.GetCurrentAnimatorStateInfo(0).IsTag("IDLE");
        isWalking = anim.GetCurrentAnimatorStateInfo(0).IsTag("WALK");
        isJumping = anim.GetCurrentAnimatorStateInfo(0).IsTag("JUMP");
        isMidAir = anim.GetCurrentAnimatorStateInfo(0).IsTag("MIDAIR");
        isLanding = anim.GetCurrentAnimatorStateInfo(0).IsTag("LAND");
        isIdleBreak = anim.GetCurrentAnimatorStateInfo(0).IsTag("BREAK");
        isInBall = anim.GetCurrentAnimatorStateInfo(0).IsTag("INBALL");
        isOutBall = anim.GetCurrentAnimatorStateInfo(0).IsTag("OUTBALL");

        //if (!onGround) { jump = false; walk = false; idle = false; }
        if(walk) { idle = false; jump = false; }

        if(idleBreak) 
        { 
            idleBreak = false; 
            if(Random.Range(0f,1f) < .75f) { anim.SetTrigger("Blink"); }
            else { anim.SetTrigger("LookSide"); }
        }

        /*if (Chop) { isDigging = false; isAttacking = false; *//*isChopping = false;*//* }
        if (Attack) { isDigging = false; isChopping = false; *//*isAttacking = false;*//* }
        if (Dig) { isChopping = false; isAttacking = false; *//*isDigging = false;*//* }

        if (Hurt || Dead) { gotHit = false; isDigging = false; isChopping = false; isAttacking = false; }

        if (respawn) { isDead = false; respawn = false; }*/
    }
}
