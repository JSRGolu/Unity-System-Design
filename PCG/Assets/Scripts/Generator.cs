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

    [Header("Water Settings")]
    [Range(0, 1)]
    public float waterLevel;
    public GameObject waterPrefab;
    #endregion

    #region Private Variables
    private float[,] noiseMap;
    private System.Random pseudoRandom;
    private GameObject waterInstance;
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

        if (waterPrefab != null)
        {
            GameObject obj = GameObject.Find("Water");
            if (obj != null)
                Destroy(obj);

            if (waterInstance != null)
                DestroyImmediate(waterInstance);

            Terrain terrain = display.terrainRender;
            Vector3 terrainSize = terrain.terrainData.size;

            // Position water at the center of the terrain's XZ plane and at water level height
            Vector3 waterPosition = terrain.transform.position + new Vector3(terrainSize.x / 2, waterLevel * mapDepth, terrainSize.z / 2);

            waterInstance = Instantiate(waterPrefab, waterPosition, Quaternion.identity, terrain.transform);

            // Scale the water to match terrain size (Plane is 10 units by default)
            waterInstance.transform.localScale = new Vector3(terrainSize.x / 10, 1, terrainSize.z / 10);
        }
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
