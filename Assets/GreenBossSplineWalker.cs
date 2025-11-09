using UnityEngine;
using System.Collections;
public class GreenBossSplineWalker : MonoBehaviour
{
    public Spline spline;
    [SerializeField] public float speed = 5f;
    [SerializeField] public float _attackCooldown;
    [SerializeField] public float _attackDelay;
    [SerializeField] private Animator _armsAnimator;
    [SerializeField] private Animator _redLineWarningController;
    [SerializeField] private Transform[] _laserAttackPosition;
    [SerializeField] private float _damage;
    public float lastAttackTime = 0;
    public bool goingForward = true;
    private bool _isMoving = true;
    public float _t = 0f;
    void Start()
    {
        GameObject movementMatrix = GameObject.FindWithTag("PointMatrix");
        SplineHolder splineHolder = movementMatrix.GetComponent<SplineHolder>();
        spline.points = new Vector2[splineHolder.matrixMovement.GetLength(0)];
        spline.points[0] = splineHolder.matrixMovement[0, Random.Range(0, 4)];
        for (int i = 1; i < splineHolder.matrixMovement.GetLength(0); i++)
        {
            spline.points[i] = splineHolder.matrixMovement[Random.Range(1, 3), Random.Range(0, 4)];
        }
        spline.OnValidate();
    }
    public void Update()
    {
        if ((Time.time - lastAttackTime) > _attackCooldown)
        {
            StartCoroutine(AttackAfterDelay(_attackDelay));
            lastAttackTime = Time.time;
            //Debug.Log("AttackFromBossShouldHaveStarted");
        }
        if (_isMoving) Move();
    }
    public void Move()
    {

        if (_t + speed * Time.deltaTime / spline.Length >= 1f && goingForward)
            goingForward = false;
        else if (_t - speed * Time.deltaTime / spline.Length <= 0f && !goingForward)
            goingForward = true;
        _t += goingForward ? speed * Time.deltaTime / spline.Length : -speed * Time.deltaTime / spline.Length;
        Vector2 newPosition = spline.GetPoint(_t);
        transform.position = newPosition;
    }
    IEnumerator AttackAfterDelay(float delay)
    {
        _isMoving = false;
        _redLineWarningController.SetTrigger("NeedWarning");
        yield return new WaitForSeconds(delay);
        _armsAnimator.SetTrigger("IsAttacking");
    }
    public void AnimationEnd()
    {
        _isMoving = true;
    }
    public void AttackFrame()
    {
        Vector2 direction = Vector2.down;
        for (int i = 0; i < _laserAttackPosition.Length; i++)
        {
            RaycastHit2D[] hits = Physics2D.RaycastAll(_laserAttackPosition[i].position, direction);
            foreach (RaycastHit2D hit in hits)
            {
                if (hit.collider != null && hit.collider.gameObject != gameObject)
                {
                    IDamageable damageable = hit.collider.GetComponent<IDamageable>();
                    if (damageable != null)
                    {
                        if (hit.collider.CompareTag("Player")) damageable.TakeDamage(1f);
                        else damageable.TakeDamage(_damage);
                    }
                }
            }
        }
    }
}
