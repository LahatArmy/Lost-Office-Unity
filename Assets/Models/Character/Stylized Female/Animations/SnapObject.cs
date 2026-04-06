using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SnapObject : MonoBehaviour
{
    // Start is called before the first frame update
public GameObject MovedOBJ ;
public GameObject Target ;

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
     MovedOBJ.transform.position = new Vector3(Target.transform.position.x,Target.transform.position.y,Target.transform.position.z) ;
    }
}
