using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TurnOffPortal : MonoBehaviour
{
    public OcclusionPortal occlusion;
    public string targetTag = "Player";
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(targetTag))
        {
            occlusion.open = false;
            
        }
    }
}
