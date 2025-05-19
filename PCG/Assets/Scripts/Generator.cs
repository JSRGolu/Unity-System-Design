using System.Collections.Generic;
using UnityEngine;

public class Generator : MonoBehaviour
{
    #region Serialized Variables
    [Header("Map Dimensions")]
    public int chunkDimension = 128;
    public int mapDepth = 10;

    [Header("Noise Settings")]
    public float noiseScale = 50;
    public int octaves = 4;
    [Range(0, 1)]
    public float persistance = .14f;
    public float lacunarity = 4.2f;
    public Vector2 offset = new Vector2(1000f, 1000f);

    [Header("Genrator Control")]
    public string seed = "lokesh";
    public bool useRandomSeed = false;
    public bool autoUpdate = true;

    [Header("Water Settings")]
    [Range(0, 1)]
    public float waterLevel = .35f;
    public GameObject waterPrefab;
    #endregion

    #region Private Variables
    private float[,] noiseMap;
    private System.Random pseudoRandom;
    private GameObject waterInstance;
    #endregion

    public void GenerateMap()
    {
        //MapSettings
        MapSettingsData();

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

    private void MapSettingsData()
    {
        
    }
}
