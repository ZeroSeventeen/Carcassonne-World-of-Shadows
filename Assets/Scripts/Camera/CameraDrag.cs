using UnityEngine;

public class CameraDrag : MonoBehaviour
{
    public float dragSpeed = 0.05f;  // скорость скролла
    public bool invert = false;      // если true — движение мыши вправо двигает камеру влево

    public float limitX = 480f;
    public float limitY = 270f;

    private Vector3 lastMousePosition;
    private bool isDragging = false;

    void Update()
    {
        if (Input.GetMouseButtonDown(1))
        {
            isDragging = true;
            lastMousePosition = Input.mousePosition;
        }

        if (Input.GetMouseButtonUp(1))
        {
            isDragging = false;
        }

        if (isDragging)
        {
            Vector3 mouseDelta = Input.mousePosition - lastMousePosition;

            float dir = invert ? 1f : -1f;

            Vector3 move = new Vector3(
                mouseDelta.x * dragSpeed * dir,
                mouseDelta.y * dragSpeed * dir,
                0f
            );

            transform.position += move;
            var cam = GetComponent<Camera>();

            if (cam != null && cam.orthographic)
            {
                float halfHeight = cam.orthographicSize;
                float halfWidth = halfHeight * cam.aspect;

                float minX = -limitX + halfWidth;
                float maxX = limitX - halfWidth;
                float minY = -limitY + halfHeight;
                float maxY = limitY - halfHeight;

                Vector3 pos = transform.position;
                pos.x = Mathf.Clamp(pos.x, minX, maxX);
                pos.y = Mathf.Clamp(pos.y, minY, maxY);
                transform.position = pos;
            }

            lastMousePosition = Input.mousePosition;
        }
    }
}
