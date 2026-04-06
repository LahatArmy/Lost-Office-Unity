using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class FpsCounter : MonoBehaviour
{
    public float updateInterval = 0.5f;
    private float _accum = 0;
    private int _frames = 0;
    private float _timeleft;
    public Text fpsLabel;

    private void Start()
    {
        _timeleft = updateInterval;
    }

    private void Update()
    {
        _timeleft -= Time.deltaTime;
        _accum += Time.timeScale / Time.deltaTime;
        ++_frames;

        if (_timeleft <= 0.0)
        {
            float fps = _accum / _frames;
            fpsLabel.text = fps.ToString("F2") + " FPS";
            if (fps < 30)
                fpsLabel.color = Color.yellow;
            else
                if (fps < 10)
                    fpsLabel.color = Color.red;
                else
                    fpsLabel.color = Color.green;
            _timeleft = updateInterval;
            _accum = 0.0f;
            _frames = 0;
        }
    }
}
