using UnityEngine;
using UnityEngine.InputSystem;

public class GetMousePosition : MonoBehaviour
{
    void Update()
    {
        Vector2 mousePosition = Mouse.current.position.ReadValue();
        transform.position = Camera.main.ScreenToWorldPoint(mousePosition);
    }
}