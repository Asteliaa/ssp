using UnityEngine;

// Дополнительное задание: фигуры бегают друг за другом по диагоналям
public class DiagonalRun : MonoBehaviour
{
    public float moveSpeed = 4f;      // скорость движения
    public float rotateSpeed = 180f;  // скорость вращения (градусов в секунду)

    // Маршрут: диагональ вверх, сторона вниз, диагональ вверх, сторона вниз
    private Vector2[] points =
    {
        new Vector2(6, 3),
        new Vector2(6, -3),
        new Vector2(-6, 3),
        new Vector2(-6, -3)
    };
    private int next = 0;             // номер точки, к которой бежим

    void Update()
    {
        transform.position = Vector2.MoveTowards(transform.position, points[next], moveSpeed * Time.deltaTime);
        transform.Rotate(0, 0, rotateSpeed * Time.deltaTime);

        // Дошли до точки - берем следующую по кругу
        if (Vector2.Distance(transform.position, points[next]) < 0.01f)
        {
            next = (next + 1) % points.Length;
        }
    }
}
