using UnityEngine;

public class GreenBossHealthSystem : MonoBehaviour, IDamageable
{
    [SerializeField] public float maxHealth;
    [SerializeField] public GameObject kaboomEffect;
    [SerializeField] public GameObject healthBar;
    [SerializeField] private Transform _positionForKabum;
    private Vector2 defaultHelathBarPosition;
    public float _currentHealth;
    public float hpPercent;
    public Allegiance Allegiance
    {
        get { return Allegiance.Enemy; }
    }
    public float CurrentHealth => _currentHealth;
    public void TakeDamage(float damage)
    {
        _currentHealth -= damage;
        if (_currentHealth <= 0f) Die();
        hpPercent = _currentHealth / maxHealth;
        Vector2 newPosition = healthBar.transform.localPosition;
        Vector2 newScale = transform.localScale;
        newScale.y = 1;
        newScale.x = hpPercent;
        newPosition.x = defaultHelathBarPosition.x - 20.5f / 50f * (1 - hpPercent);
        healthBar.transform.localPosition = newPosition;
        healthBar.transform.localScale = newScale;
    }
    void Start()
    {
        _currentHealth = maxHealth;
        hpPercent = 1f;
        defaultHelathBarPosition = healthBar.transform.localPosition;
    }
    void Die()
    {
        Destroy(gameObject);
        GameObject bum = Instantiate(kaboomEffect, _positionForKabum.position, transform.rotation);
        WaveController.enemyKilledCounter++;
        Debug.Log(WaveController.enemyKilledCounter);
    }
}
