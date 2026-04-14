using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class TreadMill : MonoBehaviour
{
    [Serializable] public enum Rotation
    {
        Left,
        Right
    }

    //[SerializeField] AreaEffector2D effector;
    [SerializeField] LineRenderer line;
    [SerializeField] List<GameObject> turningSprites;
    [Space]
    public bool doTurning = false;
    [Range(-5f, 5f)] public float speed = 1f;
    [SerializeField] Rotation direction;

    float xOffset = 0;
    Material lineMat;

    public bool activeSound = true;

    // Start is called before the first frame update
    void Start()
    {
        lineMat = line.material;
        StartCoroutine(SoundMaker());
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (doTurning) collision.transform.position += Vector3.right * Time.deltaTime * speed;
    }

    // Update is called once per frame
    void Update()
    {
        if(Time.timeScale > 0)
        {
            if (speed > 0) direction = Rotation.Right;
            else direction = Rotation.Left;

            if (doTurning)
            {
                //effector.forceAngle = (direction == Rotation.Right)? 0 : 180;
                //effector.forceMagnitude = speed;

                xOffset += (Time.deltaTime * speed);
                if (xOffset > 1) xOffset = 0;
                if (xOffset < 0) xOffset = 1;

                lineMat.mainTextureOffset = new Vector2(xOffset, 0);
                foreach (GameObject go in turningSprites)
                {
                    go.transform.Rotate(0, 0, -speed);
                }
            }
            else
            {
                //effector.forceMagnitude = 0;
            }
        }
    }


    IEnumerator SoundMaker()
    {
        yield return new WaitForSeconds(UnityEngine.Random.Range(0, 2f));

        while (activeSound)
        {
            yield return new WaitForSeconds(.6f);
            if(doTurning) SoundManagers.PlaySound(SoundManagers.treadmill, transform.position);
        }
    }

    private void OnDestroy()
    {
        Destroy(lineMat);
    }

    public void SetActiveMode(bool state)
    {
        doTurning = state;
    }

    public void ReverseDirection()
    {
        speed = -speed;
    }

    public void GoLeft() { SetDirection(Rotation.Left); }
    public void GoRight() { SetDirection(Rotation.Right); }

    void SetDirection(Rotation direction)
    {
        speed = Mathf.Abs(speed) * ((direction == Rotation.Left) ? 1 : -1);
    }

    public void AddSpeed(float value)
    {
        if (direction == Rotation.Right) speed += value;
        else speed -= value;
    }
}
