using UnityEngine;

// Только оформление: медленно вращает объёмную модель (дочерний объект)
public class Spin3D : MonoBehaviour
{
    public Vector3 speed = new Vector3(20f, 45f, 0f);

    void Update()
    {
        transform.Rotate(speed * Time.deltaTime, Space.Self);
    }
}
