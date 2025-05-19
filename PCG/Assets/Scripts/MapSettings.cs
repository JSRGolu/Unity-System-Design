using UnityEngine;

public class MapSettings : MonoBehaviour
{
    public static MapSettings Instance;

    [Header("Map Dimensions")]
    public int mapDepth;

    [Header("Noise Settings")]
    public float noiseScale;
    public int octaves;
    public float persistance;
    public float lacunarity;
    public Vector2 offset;

    [Header("Generator Control")]
    public string seed;
    public bool useRandomSeed;

    [Header("Water Settings")]
    public float waterLevel;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this.gameObject);
        }
        else
        {
            Instance = this;
            DontDestroyOnLoad(this.gameObject);
        }
    }
}
