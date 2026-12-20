
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;
using System.Collections.Generic;

public class ARPlacementManager : MonoBehaviour
{
    public GameObject solarSystemPrefab;

    private ARRaycastManager raycastManager;
    private GameObject placedSolarSystem;

    private static List<ARRaycastHit> hits = new List<ARRaycastHit>();

    void Start()
    {
        raycastManager = FindObjectOfType<ARRaycastManager>();
    }

    void Update()
    {
        if (placedSolarSystem != null)
            return;

        if (Touchscreen.current == null ||
            !Touchscreen.current.primaryTouch.press.wasPressedThisFrame)
            return;

        Vector2 touchPosition =
            Touchscreen.current.primaryTouch.position.ReadValue();

        if (EventSystem.current != null &&
            EventSystem.current.IsPointerOverGameObject(
                Touchscreen.current.primaryTouch.touchId.ReadValue()))
            return;

        if (raycastManager.Raycast(
            touchPosition,
            hits,
            TrackableType.PlaneWithinPolygon))
        {
            Pose hitPose = hits[0].pose;

            placedSolarSystem = Instantiate(
                solarSystemPrefab,
                hitPose.position,
                hitPose.rotation
            );
        }
    }

    public void ResetPlacement()
    {
        if (placedSolarSystem != null)
        {
            Destroy(placedSolarSystem);
            placedSolarSystem = null;
        }
    }
}
