using UnityEngine;

public class UFOEnemyHealth : MonoBehaviour, IDamageable
{
    [SerializeField] public float maxHealth;
    [SerializeField] public GameObject kaboomEffect;
    [SerializeField] public GameObject healthBar;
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
        newScale.x = hpPercent;
        newPosition.x = -20.5f / 50f * (1-hpPercent);
        healthBar.transform.localPosition = newPosition;
        healthBar.transform.localScale = newScale;
    }
    void Start()
    {
        _currentHealth = maxHealth;
        hpPercent = 1f;
    }
    void Die()
    {
        GameObject bum = Instantiate(kaboomEffect, transform.position, transform.rotation);
        Destroy(gameObject);
        WaveController.enemyKilledCounter++;
        Debug.Log(WaveController.enemyKilledCounter);
    }
}
