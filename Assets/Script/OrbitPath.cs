
using UnityEngine;

public class OrbitPath : MonoBehaviour
{
    [Header("Orbit Appearance")]
    public int segments = 180;

    // Thin lines
    public float lineWidth = 0.008f;

    // Subtle blue-grey colour with low transparency
    public Color orbitColor =
        new Color(0.45f, 0.58f, 0.75f, 0.22f);

    private string[] planetNames =
    {
        "Mercury", "Venus", "Earth", "Mars",
        "Jupiter", "Saturn", "Uranus", "Neptune"
    };

    void Start()
    {
        CreateOrbitPaths();
    }

    void CreateOrbitPaths()
    {
        Transform sun = transform.Find("Sun");

        if (sun == null)
        {
            Debug.LogError("Sun not found under SolarSystemRoot.");
            return;
        }

        foreach (string planetName in planetNames)
        {
            Transform planet = transform.Find(planetName);

            if (planet == null)
            {
                Debug.LogWarning(planetName + " not found.");
                continue;
            }

            Vector3 offset =
                planet.localPosition - sun.localPosition;

            float radius =
                new Vector2(offset.x, offset.z).magnitude;

            if (radius <= 0.001f)
                continue;

            CreateCircle(
                planetName + " Orbit",
                sun.localPosition,
                radius
            );
        }
    }

    void CreateCircle(
        string orbitName,
        Vector3 center,
        float radius)
    {
        GameObject orbit = new GameObject(orbitName);

        orbit.transform.SetParent(transform, false);

        LineRenderer line =
            orbit.AddComponent<LineRenderer>();

        line.useWorldSpace = false;
        line.loop = true;
        line.positionCount = segments;

        line.startWidth = lineWidth;
        line.endWidth = lineWidth;

        line.numCapVertices = 2;
        line.numCornerVertices = 2;

        line.shadowCastingMode =
            UnityEngine.Rendering.ShadowCastingMode.Off;

        line.receiveShadows = false;

        Material material =
            new Material(Shader.Find("Sprites/Default"));

        material.color = orbitColor;

        line.material = material;
        line.startColor = orbitColor;
        line.endColor = orbitColor;

        for (int i = 0; i < segments; i++)
        {
            float angle =
                2f * Mathf.PI * i / segments;

            Vector3 point = new Vector3(
                Mathf.Cos(angle) * radius,
                0.002f,
                Mathf.Sin(angle) * radius
            );

            line.SetPosition(i, center + point);
        }
    }
}
