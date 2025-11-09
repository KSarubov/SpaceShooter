public interface IDamageable
{
    float CurrentHealth { get; }
    public void TakeDamage(float damage);
    Allegiance Allegiance { get; }
}
public enum Allegiance
{
    Player,
    Enemy,
    Neutral
}
