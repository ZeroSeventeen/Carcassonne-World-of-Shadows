using UnityEngine;

public class CameraMover : MonoBehaviour
{
    private float moveTime = 0.5f; // Время перемещения в секундах

    private bool isMoving = false;
    private Vector3 startPos;
    private Vector3 targetPos;
    private float elapsedTime;

    public void MoveCameraToTarget(Vector3 targetPosition)
    {
        startPos = transform.position;

        // Цель: позиция объекта, но с тем же Z, что и у камеры
        targetPos = new Vector3(targetPosition.x, targetPosition.y, transform.position.z);

        elapsedTime = 0f;
        isMoving = true;

        Debug.Log($"Moving to ({targetPos.x}; {targetPos.y}; {targetPos.z}) from ({startPos.x}; {startPos.y}; {startPos.z})");
    }

    private void Update()
    {
        if (!isMoving)
            return;

        elapsedTime += Time.deltaTime;
        float t = Mathf.Clamp01(elapsedTime / moveTime);

        // Плавное перемещение
        transform.position = Vector3.Lerp(startPos, targetPos, t);

        if (t >= 1f)
        {
            isMoving = false;
        }
    }
}
