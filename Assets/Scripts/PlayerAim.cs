using UnityEngine;

public class PlayerAim : MonoBehaviour
{
    private Camera mainCamera;
    private Vector3 mousePosition;
    private Vector2 worldMousePosition;
    private Vector2 direction;
    private float angle;

    private void Start()
    {
        mainCamera = Camera.main;
    }

    private void Update()
    {
        ReadInputMouse();
    }

    private void ReadInputMouse()
    {
        mousePosition = Input.mousePosition;
        mousePosition.z = 10f;
        worldMousePosition = mainCamera.ScreenToWorldPoint(mousePosition);
        direction = worldMousePosition - (Vector2)transform.position;
        angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0f, 0f, angle);
    }
}
