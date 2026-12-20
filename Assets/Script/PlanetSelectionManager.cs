
using UnityEngine;
using TMPro;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class PlanetSelectionManager : MonoBehaviour
{
    public Camera mainCamera;
    public GameObject infoPanel;

    public TMP_Text planetNameText;
    public TMP_Text planetTaglineText;
    public TMP_Text planetDescriptionText;
    public TMP_Text distanceText;
    public TMP_Text diameterText;
    public TMP_Text orbitalPeriodText;
    public TMP_Text moonsText;

    private Vector2 touchStartPosition;
    private bool touchStartedOverUI;
    private bool multiTouchOccurred;

    private Vector2 mouseStartPosition;
    private bool mouseStartedOverUI;

    void Start()
    {
        infoPanel.SetActive(false);
    }

    void Update()
    {
        HandleTouchInput();
        HandleMouseInput();
    }

    void HandleTouchInput()
    {
        if (Touchscreen.current == null)
            return;

        var touches = Touchscreen.current.touches;

        int activeTouches = 0;

        foreach (var touch in touches)
        {
            if (touch.press.isPressed)
                activeTouches++;
        }

        if (activeTouches >= 2)
            multiTouchOccurred = true;

        var primaryTouch = Touchscreen.current.primaryTouch;

        if (primaryTouch.press.wasPressedThisFrame)
        {
            touchStartPosition =
                primaryTouch.position.ReadValue();

            int pointerId = primaryTouch.touchId.ReadValue();

            touchStartedOverUI =
                EventSystem.current != null &&
                EventSystem.current.IsPointerOverGameObject(pointerId);
        }

        if (primaryTouch.press.wasReleasedThisFrame)
        {
            Vector2 endPosition =
                primaryTouch.position.ReadValue();

            float movement =
                Vector2.Distance(touchStartPosition, endPosition);

            if (!touchStartedOverUI &&
                !multiTouchOccurred &&
                movement < 25f)
            {
                SelectPlanet(endPosition);
            }

            multiTouchOccurred = false;
            touchStartedOverUI = false;
        }
    }

    void HandleMouseInput()
    {
        if (Mouse.current == null ||
            Touchscreen.current != null)
            return;

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            mouseStartPosition =
                Mouse.current.position.ReadValue();

            mouseStartedOverUI =
                EventSystem.current != null &&
                EventSystem.current.IsPointerOverGameObject();
        }

        if (Mouse.current.leftButton.wasReleasedThisFrame)
        {
            Vector2 endPosition =
                Mouse.current.position.ReadValue();

            float movement =
                Vector2.Distance(mouseStartPosition, endPosition);

            if (!mouseStartedOverUI && movement < 25f)
                SelectPlanet(endPosition);
        }
    }

    void SelectPlanet(Vector2 position)
    {
        if (mainCamera == null)
            return;

        Ray ray = mainCamera.ScreenPointToRay(position);

        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            PlanetInfoData planet =
                hit.collider.GetComponentInParent<PlanetInfoData>();

            if (planet != null)
            {
                ShowPlanetInfo(planet);
                return;
            }
        }

        HidePlanetInfo();
    }

    public void HidePlanetInfo()
    {
        infoPanel.SetActive(false);
    }

    void ShowPlanetInfo(PlanetInfoData planet)
    {
        infoPanel.SetActive(true);

        planetNameText.text = planet.planetName;
        planetTaglineText.text = planet.tagline;
        planetDescriptionText.text = planet.planetDescription;

        distanceText.text =
            "Distance from Sun: " + planet.distanceFromSun;

        diameterText.text =
            "Diameter: " + planet.diameter;

        orbitalPeriodText.text =
            "Orbital Period: " + planet.orbitalPeriod;

        moonsText.text =
            "Natural Moons: " + planet.moons;
    }
}
