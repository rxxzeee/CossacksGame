using UnityEngine;

public class RTSCamera : MonoBehaviour
{
    public float panSpeed = 20f;
    public float panBorderThickness = 10f; // Відступ для руху мишкою біля країв
    public Vector2 panLimit = new Vector2(50, 50); // Обмеження карти

    public float scrollSpeed = 20f;
    public float minY = 5f; // Макс наближення
    public float maxY = 20f; // Макс віддалення

    void Update()
    {
        Vector3 pos = transform.position;

        // Рух WASD або мишкою біля країв
        if (Input.GetKey("w") || Input.mousePosition.y >= Screen.height - panBorderThickness)
        {
            pos.z += panSpeed * Time.deltaTime;
        }
        if (Input.GetKey("s") || Input.mousePosition.y <= panBorderThickness)
        {
            pos.z -= panSpeed * Time.deltaTime;
        }
        if (Input.GetKey("d") || Input.mousePosition.x >= Screen.width - panBorderThickness)
        {
            pos.x += panSpeed * Time.deltaTime;
        }
        if (Input.GetKey("a") || Input.mousePosition.x <= panBorderThickness)
        {
            pos.x -= panSpeed * Time.deltaTime;
        }

        // Зум коліщатком
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        pos.y -= scroll * scrollSpeed * 100f * Time.deltaTime;

        // Обмеження (щоб не вилетіти за карту)
        pos.x = Mathf.Clamp(pos.x, -panLimit.x, panLimit.x);
        pos.y = Mathf.Clamp(pos.y, minY, maxY);
        pos.z = Mathf.Clamp(pos.z, -panLimit.y, panLimit.y);

        transform.position = pos;
    }
}