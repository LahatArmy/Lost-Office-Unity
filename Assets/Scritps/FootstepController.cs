using UnityEngine;
using StarterAssets;

[RequireComponent(typeof(AudioSource))]
public class FootstepController : MonoBehaviour
{
    public FirstPersonController controller;

    public float movementThreshold = 0.1f;

    private AudioSource footstepAudio;

    void Start()
    {
        footstepAudio = GetComponent<AudioSource>();
        footstepAudio.loop = true;
    }

    void Update()
    {
        CheckMovement();
    }

    void CheckMovement()
    {
        float speed = new Vector3(controller.GetComponent<CharacterController>().velocity.x, 0, controller.GetComponent<CharacterController>().velocity.z).magnitude;

        if (speed > movementThreshold && controller.Grounded)
        {
            if (!footstepAudio.isPlaying)
            {
                footstepAudio.Play();
            }
        }
        else
        {
            if (footstepAudio.isPlaying)
            {
                footstepAudio.Stop();
            }
        }
    }
}