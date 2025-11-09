using UnityEngine;

public class Projectile : MonoBehaviour
{
    [SerializeField] public float speed = 10f;
    [SerializeField] private Allegiance _projectileAllegiance;
    [SerializeField] private Vector2 _projectileDirection;
    [SerializeField] private float _timeToLive;
    [SerializeField] private Collider2D _collider2D;
    [SerializeField] private float _damage;
    void Start()
    {
        Destroy(gameObject, _timeToLive);
    }
    void Update()
    {
        transform.Translate(_projectileDirection * speed * Time.deltaTime);
    }
    void OnCollisionEnter2D(Collision2D otherCollision)
    {
        //Debug.Log(otherCollision.gameObject.name);
        IDamageable idamageable = otherCollision.gameObject.GetComponent<IDamageable>();
        if (idamageable == null) return;
        if (idamageable.Allegiance != _projectileAllegiance)
        {
            idamageable.TakeDamage(_damage);
            Destroy(gameObject);
        }
    }
}
