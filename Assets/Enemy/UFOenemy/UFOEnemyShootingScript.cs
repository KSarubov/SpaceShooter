using UnityEngine;

public class UFOEnemyShootingScript : MonoBehaviour
{
    [SerializeField] private GameObject _projectilePrefab;
    [SerializeField] private Transform _firePoint;
    [SerializeField] public float fireRate;
    private float _nextFireRate = 0f;
    public Allegiance Allegiance
    {
        get { return Allegiance.Enemy; }
    }
    void Update()
    {
        _nextFireRate += Time.deltaTime;
        if (_nextFireRate >= fireRate)
        {
            _nextFireRate = 0f;
            Shoot();
        }
    }
    void Shoot()
    {
        Instantiate(_projectilePrefab, _firePoint.position, _firePoint.rotation);
    }
}
