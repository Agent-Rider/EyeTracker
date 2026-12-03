using System.Linq;
using Eyeware.BeamEyeTracker.Unity;
using UnityEngine;
using UnityEngine.InputSystem;

public class Circle : BeamEyeTrackerMonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Vector2 gazeOnViewport = betInputDevice.viewportGazePosition.ReadValue();

        Camera camera = Camera.main;
        if (camera == null)
        {
            return;
        }

        // Clamp gaze position to viewport bounds (0-1)
        gazeOnViewport.x = Mathf.Clamp01(gazeOnViewport.x);
        gazeOnViewport.y = Mathf.Clamp01(gazeOnViewport.y);

        if (gazeOnViewport != null)
        {
            Debug.Log(gazeOnViewport);
        }
        else
        {
            Debug.Log("AAAAA");
        }
        Vector2 screenPosition = new Vector2(
                gazeOnViewport.x,// * Screen.width,
                gazeOnViewport.y //* Screen.height
            );



        Vector2 worldPosition = camera.WorldToScreenPoint(screenPosition);

        // Use the converted worldPosition, but keep the original z position of the targetObject
        Vector2 newPosition = new Vector2(worldPosition.x, worldPosition.y);
        gameObject.transform.position = newPosition;
    }
}
