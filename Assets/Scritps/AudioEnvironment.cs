using UnityEngine;

public class AudioEnvironment : MonoBehaviour
{
    public AudioSource source;
    public AudioClip[] clips;

    public float minDelay = 5f;
    public float maxDelay = 15f;

    void Start()
    {
        StartCoroutine(PlayRandom());
    }

    System.Collections.IEnumerator PlayRandom()
    {
        while (true)
        {
            yield return new WaitForSeconds(Random.Range(minDelay, maxDelay));
            source.PlayOneShot(clips[Random.Range(0, clips.Length)]);
        }
    }
}
