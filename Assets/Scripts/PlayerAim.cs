using UnityEngine;

public class PlayerAim : MonoBehaviour
{
    [SerializeField] private GameObject aim;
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
        FollowAim();
    }

    private void ReadInputMouse()
    {
        mousePosition = Input.mousePosition;
        if(!mainCamera.pixelRect.Contains(mousePosition)) 
            return;
        mousePosition.z = Mathf.Abs(mainCamera.transform.position.z);
        worldMousePosition = mainCamera.ScreenToWorldPoint(mousePosition);
        direction = worldMousePosition - (Vector2)transform.position;
        angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0f, 0f, angle);
    }

    private void FollowAim()
    {
        aim.transform.position = worldMousePosition;
    }
}
