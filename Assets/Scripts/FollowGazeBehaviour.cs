/**
 * Copyright (C) 2025 Eyeware Tech SA
 *
 * All rights reserved
 */
using System.Linq;
using Eyeware.BeamEyeTracker.Unity;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Eyeware.BeamEyeTracker.Unity
{
    /// <summary>
    /// Moves the object to the position of the gaze on the screen.
    /// </summary>
    public class FollowGazeBehaviour : BeamEyeTrackerMonoBehaviour
    {
        private void Start()
        {
            
        }
        void Update()
        {
            if (betInputDevice == null)
            {
                return;
            }

            //Debug.Log(betInputDevice);

            Vector2 gazeOnViewport = betInputDevice.viewportGazePosition.ReadValue();

            Camera camera = Camera.main;
            if (camera == null)
            {
                return;
            }
            //Debug.Log(camera);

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

            /*
            // Convert screen (pixel) coordinates to world space
            Vector3 screenPosition = new Vector3(
                gazeOnViewport.x * Screen.width,
                gazeOnViewport.y * Screen.height,
                camera.nearClipPlane
            );
            Vector3 worldPosition = camera.ScreenToWorldPoint(screenPosition);
             Debug.Log(worldPosition);
            */

            Vector2 screenPosition = new Vector2(
                gazeOnViewport.x * Screen.width,
                gazeOnViewport.y * Screen.height                
            );

            

            Vector2 worldPosition = camera.WorldToScreenPoint( screenPosition );

            if (worldPosition != null)
            {
                //Debug.Log(worldPosition);
            }
            else
            {
                //Debug.Log("AAA");
            }


            // Use the converted worldPosition, but keep the original z position of the targetObject
            //Vector3 newPosition = new Vector3(worldPosition.x, worldPosition.y, worldPosition.z);
            Vector2 newPosition = new Vector2(worldPosition.x, worldPosition.y);
            gameObject.transform.position = newPosition;

        }
    }
}
