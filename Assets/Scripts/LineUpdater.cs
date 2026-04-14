using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[ExecuteInEditMode]
public class LineUpdater : MonoBehaviour
{
    [SerializeField] List<Transform> positions = new List<Transform>();
    [SerializeField] LineRenderer line;

    public bool active;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(active)
        {
            for(int i = 0; i<positions.Count; i++)
            {
                line.SetPosition(i, positions[i].position);
            }
        }
    }
}
