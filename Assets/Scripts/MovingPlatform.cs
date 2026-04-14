using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class MovingPlatform : MonoBehaviour
{
    [SerializeField] Transform platform;

    [SerializeField] List<Transform> path = new List<Transform>();
    public int index = 0;

    public bool autoStart = false;
    public bool autoBack = false;

    public bool toStart = false;
    public bool toEnd = false;

    public bool atStart = true;
    public bool atEnd = false;

    public float delayBeforeAuto = 2f;

    [SerializeField] float startSpeed = 1f;
    [SerializeField] float endSpeed = 1f;

    [SerializeField] bool doEase = true;

    // Start is called before the first frame update
    void Start()
    {
        platform.position = path[0].position;
        foreach(Transform t in path)
        {
            if (t.GetComponent<SpriteRenderer>()) t.GetComponent<SpriteRenderer>().enabled = false;
        }
    }

    [ContextMenu("Start")]
    public void GoToEnd()
    {
        platform.DOKill();
        if(atStart)
        {
            SoundManagers.PlaySound(SoundManagers.liftOn, platform.position);

            TowardsEnd();
        }
    }

    void TowardsEnd()
    {
        toEnd = true;
        atStart = false;
        atEnd = false;
        float distanceToNext = (path[index].position - path[index + 1].position).magnitude;
        platform.GetComponent<Rigidbody2D>().DOMove(path[index + 1].position, distanceToNext / startSpeed).OnComplete(() =>
        {
            index++;
            if (index >= path.Count-1)
            {
                SoundManagers.PlaySound(SoundManagers.liftOff, platform.position);

                toEnd = false;
                atEnd = true;
                if (autoBack) StartCoroutine(RestartMove(true));
            }
        }).SetEase((doEase)? Ease.OutQuad : Ease.InQuad);
    }

    IEnumerator RestartMove(bool toStart)
    {
        yield return new WaitForSeconds(delayBeforeAuto);
        if (toStart)
        {
            GoToStart();
        }
        else
        {
            GoToEnd();
        }    
    }

    [ContextMenu("End")]
    public void GoToStart()
    {
        platform.DOKill();
        if (atEnd)
        {
            SoundManagers.PlaySound(SoundManagers.liftOn, platform.position);

            TowardsStart();
        }
    }

    void TowardsStart()
    {
        toStart = true;
        atStart = false;
        atEnd = false;
        float distanceToNext = (path[index].position - path[index - 1].position).magnitude;
        platform.GetComponent<Rigidbody2D>().DOMove(path[index - 1].position, distanceToNext / endSpeed).OnComplete(() =>
        {
            index--;
            if (index <= 0)
            {
                SoundManagers.PlaySound(SoundManagers.liftOff, platform.position);

                toStart = false;
                atStart = true;
                if (autoStart) StartCoroutine(RestartMove(true));
            }
        }).SetEase((doEase) ? Ease.OutQuad : Ease.InQuint);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
