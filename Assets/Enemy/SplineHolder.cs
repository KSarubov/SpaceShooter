using UnityEngine;

public class SplineHolder : MonoBehaviour
{
    [SerializeField] public Spline spline;
    
    [SerializeField] public Vector2[,] matrixMovement = new Vector2[5, 4];
    private float _topBorder = 12f;
    private float _botBorder = 1f;
    private float _shagY;
    private float _shagX;
    private float _leftBorder = -2.5f;
    private float _rightBorder = 2.5f;

    void Start()
    {
        _shagY = (_topBorder - _botBorder) / 5;
        _shagX = (_rightBorder - _leftBorder) / 4;
        for (int i = 0; i < 5; i++)
        {
            for (int j = 0; j < 4; j++)
            {
                matrixMovement[i, j] = new Vector2(_leftBorder + j * _shagX, _topBorder - i * _shagY);
                
                Debug.Log(_leftBorder + j * _shagX);
                Debug.Log(_topBorder - i * _shagY);
            }
        }
    }
}
