using UnityEngine;

/* If this seems like something above my level, it's because I followed a YouTube tutorial to make it.
 * I'm going to try my best to understand it though! */

// ScriptableObjects are files saved between scenes afaik. This lets me right click Assets -> Create (new instance of this script).
[CreateAssetMenu(fileName = "DayNightPreset", menuName = "Scriptable Objects/DayNightPreset")]

// This lets me change variables / properties of the script in the inspector.
[System.Serializable]

public class DayNightPreset : ScriptableObject
{
    // Color gradients for lighting.
    public Gradient AmbientColor;
    public Gradient DirectionalColor;
    public Gradient FogColor;

}
