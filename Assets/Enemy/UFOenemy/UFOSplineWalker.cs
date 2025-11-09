using UnityEngine;

public class UFOSplineWalker : MonoBehaviour
{
    public Spline spline;
    [SerializeField] public float speed = 5f;
    public bool goingForward = true;
    public float _t = 0f;
    void Start()
    {
        GameObject movementMatrix = GameObject.FindWithTag("PointMatrix");
        SplineHolder splineHolder = movementMatrix.GetComponent<SplineHolder>();
        spline.points = new Vector2[splineHolder.matrixMovement.GetLength(0)];
        for (int i = 0; i < splineHolder.matrixMovement.GetLength(0); i++)
        {
            spline.points[i] = splineHolder.matrixMovement[i, Random.Range(0, 4)];
        }
        spline.OnValidate();
    }
    public void Update()
    {
        Move();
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
}
