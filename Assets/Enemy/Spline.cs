using UnityEngine;

[System.Serializable]
public class Spline
{
    public Vector2[] points;
    public float Length { get; private set; }
    public void OnValidate()
    {
        RecalculateLength();
    }
    public Vector2 GetPoint(float t)
    {
        float scaledT = t * (points.Length - 1);
        int i = Mathf.FloorToInt(scaledT);
        float localT = scaledT - i;
        return Vector2.Lerp(points[i], points[i + 1], localT);
    }
    public Vector2 GetTangent(float t)
    {
        float scaledT = t * (points.Length - 1);
        int i = Mathf.FloorToInt(scaledT);
        return (points[i + 1] - points[i]).normalized;
    }
    private void RecalculateLength()
    {
        Length = 0;
        for (int i = 0; i < points.Length - 1; i++)
            Length += Vector2.Distance(points[i], points[i + 1]);
    }
}
