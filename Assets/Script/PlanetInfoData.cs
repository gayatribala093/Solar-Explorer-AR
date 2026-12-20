using UnityEngine;

public class PlanetInfoData : MonoBehaviour
{
    public string planetName;
    public string tagline;

    [TextArea(3, 6)]
    public string planetDescription;

    public Sprite planetImage;
    public string distanceFromSun;
    public string diameter;
    public string orbitalPeriod;
    public string moons;
}