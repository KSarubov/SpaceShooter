using UnityEngine;

public class Player : MonoBehaviour
{
    public JoystickController joystickController;
    public float playerSpeed;
    public float fireRate = 0.1f;
    private float _nextFireRate;
    private Rigidbody2D _rb;
    [SerializeField] private GameObject _projectilePrefab;
    [SerializeField] private Transform[] _bulletPoints;
    void Start()
    {
        _rb = GetComponent<Rigidbody2D>();
    }
    void Update()
    {
        if (joystickController.joystickVec.y != 0)
        {
            if (joystickController.joystickDist < joystickController.joystickRadius) _rb.velocity = joystickController.joystickVec * playerSpeed * joystickController.joystickDist / joystickController.joystickRadius;
            else _rb.velocity = joystickController.joystickVec * playerSpeed;
        }
        else
        {
            _rb.velocity = Vector2.zero;
        }

    }
    public void Shoot()
    {
        if (_nextFireRate <= Time.time)
        {
            Instantiate(_projectilePrefab, _bulletPoints[0].position, _bulletPoints[0].rotation);
            Instantiate(_projectilePrefab, _bulletPoints[1].position, _bulletPoints[1].rotation);
            Instantiate(_projectilePrefab, _bulletPoints[2].position, _bulletPoints[2].rotation);
            Instantiate(_projectilePrefab, _bulletPoints[3].position, _bulletPoints[3].rotation);
            _nextFireRate = Time.time + fireRate;
        }
    }
}
