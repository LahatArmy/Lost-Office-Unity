using UnityEngine;

public class CameraHorror : MonoBehaviour
{

    public float breathAmount = 0.01f;
    public float breathSpeed = 1.5f;

    Vector3 startPos;

    void Start()
    {
        startPos = transform.localPosition;
    }

    void Update()
    {

        float offset = Mathf.Sin(Time.time * breathSpeed) * breathAmount;
        transform.localPosition = startPos + new Vector3(0, offset, 0);
    }
}
