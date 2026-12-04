using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

// one row of the look per scene, picked by build index. Row 0 is the menu (Lecture 11)
[System.Serializable]
public struct LevelLook
{
    public Color sun;
    public float intensity;
    public Color ambient;
    public Color fog;
    public float fogDensity;
}

public class LevelLighting : MonoBehaviour
{
    [SerializeField] Light sun;
    [SerializeField] LevelLook[] looks = new LevelLook[6];

    void Awake()
    {
        int index = Mathf.Clamp(SceneManager.GetActiveScene().buildIndex, 0, looks.Length - 1);
        LevelLook look = looks[index];

        // Flat first: with the source on Skybox the ambient colour is ignored
        RenderSettings.ambientMode = AmbientMode.Flat;
        RenderSettings.ambientLight = look.ambient;
        RenderSettings.fog = look.fogDensity > 0f;
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogColor = look.fog;
        RenderSettings.fogDensity = look.fogDensity;

        if (sun == null) return;
        sun.color = look.sun;
        sun.intensity = look.intensity;
    }
}
