using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DoorManager : MonoBehaviour
{
    public OcclusionPortal occlusion;
    public string targetTag = "Player";
    public Animator animator;
    public string animName;
    public float animFloat = 0;
    public float speedFloat;
    public float speedMilk;
    private bool animBool;
    static float t;
    public float minimum = 0F;
    public float maximum =  1.0F;
    public bool enterRoom;

    // Start is called before the first frame update
    void Start()
    {
        enterRoom = false;
    }

    // Update is called once per frame
    void Update()
    {
        if(enterRoom)
        {
            animator.SetFloat(animName,animFloat);
            speedFloat = speedMilk;
            animFloat = Mathf.Lerp(minimum, maximum, t);
            t += speedFloat * Time.deltaTime;
            if (t >= 1.1f)
            {
                t = 1.0f;
            }
        }
        else
        {
            animator.SetFloat(animName,animFloat);
            speedFloat = speedMilk;
            animFloat = Mathf.Lerp(minimum, maximum, t);
            t -= speedFloat * Time.deltaTime;
            if (t < 0f)
            {
                t = 0f;
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(targetTag))
        {
            occlusion.open = true;
            enterRoom = true;
            
        }
    }

    private void OnTriggerExit(Collider other) 
    {
        if (other.CompareTag(targetTag))
        {
            enterRoom = false;
        }
    }

    public void OpenDoor()
    {
        occlusion.open = true;
        enterRoom = true;
        StartCoroutine(CloseDoor());
    }

    IEnumerator CloseDoor()
    {
        yield return new WaitForSeconds(15.0f);
        enterRoom = false;
    }

    public void PortalOff()
    {
        occlusion.open = false;
        enterRoom = false;
    }
}
