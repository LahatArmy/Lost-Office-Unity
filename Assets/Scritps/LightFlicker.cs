using UnityEngine;

public class LightFlicker : MonoBehaviour
{
    public Light targetLight;

    [Header("Flicker Settings")]
    public float minIntensity = 0.2f;
    public float maxIntensity = 1.2f;

    public float minFlickerTime = 0.05f;
    public float maxFlickerTime = 0.3f;

    public bool randomOffChance = true;
    [Range(0f, 1f)] public float offChance = 0.15f;

    float baseIntensity;

    void Start()
    {
        if (!targetLight)
            targetLight = GetComponent<Light>();

        baseIntensity = targetLight.intensity;
        StartCoroutine(FlickerRoutine());
    }

    System.Collections.IEnumerator FlickerRoutine()
    {
        while (true)
        {
            float chance = Random.value;

            if (randomOffChance && chance < offChance)
            {
                targetLight.enabled = false;
                yield return new WaitForSeconds(Random.Range(0.05f, 0.2f));
                targetLight.enabled = true;
            }

            targetLight.intensity = Random.Range(minIntensity, maxIntensity);
            yield return new WaitForSeconds(Random.Range(minFlickerTime, maxFlickerTime));
        }
    }
}
