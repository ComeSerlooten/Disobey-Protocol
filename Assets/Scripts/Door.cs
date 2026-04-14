using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class Door : MonoBehaviour
{
    public bool isOpen = false;
    public bool startOpen = false;

    public float openingDuration = .5f;

    [SerializeField] Transform door;
    [SerializeField] Transform openedPos;
    [SerializeField] Transform closedPos;
    Rigidbody2D rb;

    // Start is called before the first frame update
    void Start()
    {
        rb = door.GetComponent<Rigidbody2D>();
        openedPos.GetComponent<SpriteRenderer>().enabled = false;
        closedPos.GetComponent<SpriteRenderer>().enabled = false;
    }

    public void Open()
    {
        rb.DOKill(true);
        rb.DOMove(openedPos.position, openingDuration).OnComplete(() => { isOpen = true; });
    }

    public void Close()
    {
        rb.DOKill(true);
        rb.DOMove(closedPos.position, openingDuration).OnComplete(() => { isOpen = false; });
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
