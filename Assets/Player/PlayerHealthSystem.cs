using UnityEngine;

public class PlayerHealthSystem : MonoBehaviour,IDamageable
{
    [SerializeField] public float maxHealth;
    [SerializeField] private Sprite[] _playerHpSprites;
    [SerializeField] private SpriteRenderer _spriteRenderer;
    [SerializeField] private Animator _animator;
    private float _currentHealth;
    public float CurrentHealth => _currentHealth;
    public Allegiance Allegiance
    {
        get { return Allegiance.Player; }
    }
    void Start()
    {
        _currentHealth = maxHealth;
    }
    public void TakeDamage(float damage)
    {
        _currentHealth -= damage;
        if (_currentHealth <= 0f)
            Die();
        if (_currentHealth >= 0 && _currentHealth <= maxHealth)
        {
            _spriteRenderer.sprite = _playerHpSprites[(int)_currentHealth];
        }
        _animator.SetTrigger("GotDamage");
    }
    public void Die()
    {
        Debug.Log("Получен урон и зп меньше 0");
        GameManager.Instance.TriggerGameOver();
    }
}
