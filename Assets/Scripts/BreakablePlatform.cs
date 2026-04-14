using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BreakablePlatform : MonoBehaviour
{
    [SerializeField] float minSpeed;
    [SerializeField] GameObject breakParticles;
 
    // Start is called before the first frame update
    void Start()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.GetComponent<CharacterMovement>())
        {
            Rigidbody2D inRB = collision.GetComponent<Rigidbody2D>();
            if(collision.GetComponent<CharacterMovement>().inBall && inRB.linearVelocity.magnitude > minSpeed)
            {
                Break();
            }
        }
    }

    public void Break()
    {
        SoundManagers.PlaySound(SoundManagers.platformBreak, transform.position);
        if (breakParticles) GameObject.Instantiate(breakParticles, transform.position, breakParticles.transform.rotation);
        this.gameObject.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
