using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HideorShowRoom : MonoBehaviour
{
    [SerializeField] List<GameObject> toHide = new List<GameObject>();
    [SerializeField] List<GameObject> toShow = new List<GameObject>();
    public bool alreadyTriggerred = false;

    private void Start()
    {
        GetComponent<SpriteRenderer>().enabled = false;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(!alreadyTriggerred)
        {
            foreach (GameObject go in toHide)
            {
                go.SetActive(false);
            }

            foreach (GameObject go in toShow)
            {
                go.SetActive(true);
            }
        }
    }
}
