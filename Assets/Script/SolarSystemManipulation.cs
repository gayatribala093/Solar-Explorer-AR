
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.EventSystems;

public class SolarSystemManipulation : MonoBehaviour
{
    [Header("Rotation")]
    public float rotationSpeed = 0.2f;

    [Header("Zoom")]
    public float minZoomMultiplier = 0.5f;
    public float maxZoomMultiplier = 3f;

    private Vector3 initialScale;
    private float previousPinchDistance;

    private bool rotationStartedOverUI;
    private int previousTouchCount;

    void Start()
    {
        initialScale = transform.localScale;
    }

    void Update()
    {
        if (Touchscreen.current == null)
            return;

        var touches = Touchscreen.current.touches;

        int activeTouches = 0;
        TouchControl firstTouch = null;
        TouchControl secondTouch = null;

        foreach (TouchControl touch in touches)
        {
            if (touch.press.isPressed)
            {
                activeTouches++;

                if (firstTouch == null)
                    firstTouch = touch;
                else if (secondTouch == null)
                    secondTouch = touch;
            }
        }

        // Two fingers: Pinch to zoom
        if (activeTouches >= 2)
        {
            rotationStartedOverUI = false;

            Vector2 pos1 = firstTouch.position.ReadValue();
            Vector2 pos2 = secondTouch.position.ReadValue();

            float currentDistance =
                Vector2.Distance(pos1, pos2);

            if (previousTouchCount < 2)
            {
                previousPinchDistance = currentDistance;
                previousTouchCount = activeTouches;
                return;
            }

            if (previousPinchDistance > 0f)
            {
                float zoomFactor =
                    currentDistance / previousPinchDistance;

                Vector3 newScale =
                    transform.localScale * zoomFactor;

                float minScale =
                    initialScale.x * minZoomMultiplier;

                float maxScale =
                    initialScale.x * maxZoomMultiplier;

                float clampedScale = Mathf.Clamp(
                    newScale.x,
                    minScale,
                    maxScale
                );

                transform.localScale =
                    Vector3.one * clampedScale;
            }

            previousPinchDistance = currentDistance;
            previousTouchCount = activeTouches;
            return;
        }

        previousPinchDistance = 0f;

        // One finger: Drag to rotate
        if (activeTouches == 1 && firstTouch != null)
        {
            if (previousTouchCount != 1)
            {
                int pointerId =
                    firstTouch.touchId.ReadValue();

                rotationStartedOverUI =
                    EventSystem.current != null &&
                    EventSystem.current.IsPointerOverGameObject(
                        pointerId
                    );

                previousTouchCount = 1;
                return;
            }

            if (!rotationStartedOverUI)
            {
                Vector2 delta =
                    firstTouch.delta.ReadValue();

                transform.Rotate(
                    Vector3.up,
                    -delta.x * rotationSpeed,
                    Space.World
                );
            }
        }
        else
        {
            rotationStartedOverUI = false;
            previousTouchCount = 0;
        }
    }
}
