using System.Collections.Generic;
using UnityEngine;

public class Generator : MonoBehaviour
{
    #region Serialized Variables
    [Header("Map Dimensions")]
    public int chunkDimension;
    public int mapDepth;

    [Header("Noise Settings")]
    public float noiseScale;
    public int octaves;
    [Range(0, 1)]
    public float persistance;
    public float lacunarity;
    public Vector2 offset;

    [Header("Genrator Control")]
    public string seed;
    public bool useRandomSeed;
    public bool autoUpdate;

    [Header("Terrain Texture")]
    #endregion

    #region Private Variables
    private float[,] noiseMap;
    private System.Random pseudoRandom;
    #endregion

    public void GenerateMap()
    {
        // Start the random number generator
        StartRandomSeed();

        // Generate the base noise map
        noiseMap = Noise.GenerateNoiseMap(chunkDimension, pseudoRandom.Next(), noiseScale, octaves, persistance, lacunarity, offset);

        // Display the modified terrain
        MapDisplay display = GetComponent<MapDisplay>();
        display.SetHeightmap(noiseMap, mapDepth);
        display.SetTexture(noiseMap);
    }

    private void StartRandomSeed()
    {
        if (useRandomSeed)
        {
            seed = Time.time.ToString();
        }

        pseudoRandom = new System.Random(seed.GetHashCode());
    }

}
