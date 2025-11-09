using UnityEngine;

public class ParallaxEffect : MonoBehaviour
{
    [SerializeField] private float _parallaxSpeed = 5f;
    [SerializeField] private float _higherPositionY = 15f;
    [SerializeField] private float _lowerPositionY = -7f;
    void Update()
    {
        transform.Translate(Vector2.down * _parallaxSpeed * Time.deltaTime);
        if (transform.position.y <= _lowerPositionY)
            transform.position = new Vector3(transform.position.x, _higherPositionY, transform.position.z); 
    }
}
