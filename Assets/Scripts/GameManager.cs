using UnityEngine;

public class GameManager : MonoBehaviour
{
    private void Start()
    {
        HideCursor();
    }

    private void HideCursor()
    {
        Cursor.visible = false;
    }
}
