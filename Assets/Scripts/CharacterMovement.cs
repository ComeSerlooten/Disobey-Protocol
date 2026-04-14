using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using DG.Tweening;

public class CharacterMovement : MonoBehaviour
{
    public static CharacterMovement instance;
    [SerializeField] SpriteRenderer sprite;
    [SerializeField] CharaAnimatorInterface animInterface;
    [SerializeField] Rigidbody2D rb;
    [SerializeField] DetectGround groundCheck;
    [SerializeField] DetectGround topCheck;
    [Space]
    [SerializeField] Collider2D boxCollider;
    [SerializeField] Collider2D circleCollider;

    [Serializable] enum Facing
    {
        Left,
        Right
    }

    [Space]
    [Range(.1f, 5f)] public float speed;
    [Range(.1f, 5f)] public float jumpForce;
    public bool onGround = false;
    public bool isJumping = false;
    public bool inBall = false;
    bool goToBall = false;
    bool tipChecking = false;

    [SerializeField] Facing direction = Facing.Right;
    public bool forceBall = false;
    public bool preventBall = false;

    void Awake()
    {
        instance = this;
    }

    // Start is called before the first frame update
    void Start()
    {
        if (sprite == null) sprite = GetComponent<SpriteRenderer>();
        if (animInterface == null) animInterface = GetComponent<CharaAnimatorInterface>();
        if (rb == null) rb = GetComponent<Rigidbody2D>();

        goToBall = true;
        animInterface.ball = goToBall;
        inBall = true;
    }

    public void PlayStep()
    {
        SoundManagers.PlaySound(SoundManagers.robotStep1, transform.position + Vector3.right * 3);
        //SoundManagers.PlaySound(SoundManagers.robotStep2, transform.position + Vector3.right * 3);
    }

    public void PlayLand()
    {
        SoundManagers.PlaySound(SoundManagers.metalHit2, transform.position + Vector3.right * 3);
    }

    // Update is called once per frame
    void Update()
    {
        if(Time.timeScale>0)
        {
            onGround = groundCheck.isOnGround;
            animInterface.onGround = onGround;
            bool walking = false;

            //if (onGround) rb.velocity *= .5f;

            if (Input.GetKey(ControlValues.left))
            {
                rb.angularVelocity *= .5f;
                walking = true;
                if (direction == Facing.Right && !inBall)
                {
                    //if (inBall) sprite.flipX = true;
                    Vector3 euleurRot = transform.rotation.eulerAngles;
                    euleurRot.y = 180;
                    transform.rotation = Quaternion.Euler(euleurRot);
                }
                direction = Facing.Left;


                if (inBall) transform.Rotate(0, 0, Time.deltaTime * 400f, Space.World);
                if (Vector3.Dot(transform.up, Vector3.up) > .6f || inBall) transform.position += Vector3.left * Time.deltaTime * speed;
            }

            if (Input.GetKey(ControlValues.right))
            {
                rb.angularVelocity *= .5f;
                walking = true;
                if (direction == Facing.Left && !inBall)
                {
                    //if (inBall) sprite.flipX = false;
                    Vector3 euleurRot = transform.rotation.eulerAngles;
                    euleurRot.y = 0;
                    transform.rotation = Quaternion.Euler(euleurRot);
                }

                direction = Facing.Right;


                if (inBall) transform.Rotate(0, 0, Time.deltaTime * -400f, Space.World);
                if (Vector3.Dot(transform.up, Vector3.up) > .6f || inBall) transform.position += Vector3.right * Time.deltaTime * speed;
            }
            animInterface.walk = walking;

            if ((Input.GetKeyDown(ControlValues.up) || Input.GetKeyDown(KeyCode.Space)) && onGround && !isJumping && !(Vector3.Dot(transform.up, Vector3.up) < .6f && !inBall))
            {
                if (!inBall)
                {
                    animInterface.jump = true;
                }
                else DoJump();
            }

            if ((Input.GetKeyDown(ControlValues.down)) && !forceBall && !preventBall)
            {
                if ((inBall && !topCheck.isOnGround) || !inBall)
                {
                    goToBall = !goToBall;
                    animInterface.ball = goToBall;
                    if (inBall)
                    {
                        transform.DORotate(new Vector3(0, (direction == Facing.Right) ? 0 : 180, 0), .25f);
                        inBall = false;
                    }

                    if (inBall) SoundManagers.PlaySound(SoundManagers.outBall, transform.position + Vector3.right * 4);
                    else SoundManagers.PlaySound(SoundManagers.toBall, transform.position + Vector3.right * 4);
                }
            }

            if (animInterface.isIdle) TryIdleBreak();

            if (!inBall && onGround && Vector3.Dot(transform.up, Vector3.up) < .6 && !tipChecking)
            {
                StartCoroutine(CheckIfTipped());
            }

            if (forceBall && !inBall)
            {
                goToBall = true;
                animInterface.ball = goToBall;
                inBall = true;
            }

            if (preventBall && inBall)
            {
                animInterface.ball = false;
                transform.DORotate(new Vector3(0, (direction == Facing.Right) ? 0 : 180, 0), .25f);
                inBall = false;
            }
        }
        
        
        //else animInterface.jump = false;
    }

    void TryIdleBreak()
    {
        int randChance = UnityEngine.Random.Range(1, 2000);
        if (randChance == 1) animInterface.idleBreak = true;
    }

    IEnumerator CheckIfTipped()
    {
        tipChecking = true;
        int count = 0;
        
        while (!inBall && onGround && Vector3.Dot(transform.up, Vector3.up) < .6 && count < 4)
        {
            count++;
            yield return new WaitForSeconds(.25f);
        }
        if (count >= 4) StartCoroutine(RotateToUp());

        //Debug.Log(count);
        tipChecking = false;
    }

    IEnumerator RotateToUp()
    {
        animInterface.ball = true;
        while (!inBall)
        {
            yield return new WaitForSeconds(.1f);
        }
        animInterface.ball = false;
        transform.DORotate(new Vector3(0, (direction == Facing.Right) ? 0 : 180, 0), .25f);
        SoundManagers.PlaySound(SoundManagers.outBall, transform.position + Vector3.right * 4);
        inBall = false;
    }

    public void DoJump()
    {

        StartCoroutine(JumpDelay());
        rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
        if((Input.GetKey(ControlValues.right) || Input.GetKey(ControlValues.left)) && !inBall) rb.AddForce(transform.right * (jumpForce/5), ForceMode2D.Impulse);

        animInterface.jump = false;
    }

    IEnumerator JumpDelay()
    {
        isJumping = true;
        yield return new WaitForSeconds(.25f);
        isJumping = false;
    }

    public void IntoBall()
    {
        inBall = true;
        boxCollider.enabled = false;
        circleCollider.enabled = true;
    }

    public void OutBall()
    {
        sprite.flipX = false;
        boxCollider.enabled = true;
        circleCollider.enabled = false;
    }

    public void HasLanded()
    {
        isJumping = false;
    }
}
