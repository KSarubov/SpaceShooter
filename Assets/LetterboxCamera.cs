using UnityEngine;

public class LetterboxCamera : MonoBehaviour
{
    public float targetAspect = 0.5625f; // 1080/1920 =  0.5625
    private Camera cam;

    void Awake()
    {
        cam = GetComponent<Camera>();
        if (cam == null)
        {
            Debug.LogError("LetterboxCamera script needs to be attached to a Camera.");
            enabled = false;
            return;
        }

        cam.orthographic = true;

        float currentAspect = (float)Screen.width / Screen.height;

        if (currentAspect < targetAspect)
        {
            float ratio = targetAspect / currentAspect;
            float viewportHeight = 1 / ratio;
            float barHeight = (1 - viewportHeight) / 2;
            cam.rect = new Rect(0, barHeight, 1, viewportHeight);
        }
        else
        {
            cam.rect = new Rect(0, 0, 1, 1);
        }

    }
    void Update()
    {
        cam.orthographic = true;

        float currentAspect = (float)Screen.width / Screen.height;

        if (currentAspect < targetAspect)
        {
            float ratio = targetAspect / currentAspect;
            float viewportHeight = 1 / ratio;
            float barHeight = (1 - viewportHeight) / 2;
            cam.rect = new Rect(0, barHeight, 1, viewportHeight);
        }
        else
        {
            cam.rect = new Rect(0, 0, 1, 1);
        }
    }
}
