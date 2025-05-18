using System.Collections.Generic;
using UnityEngine;

public class Generator : MonoBehaviour
{
    #region Serialized Variables
    [Header("Map Dimensions")]
    public int mapWidth;
    public int mapHeight;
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

    [Header("CheckPoints")]
    public GameObject pointPrefab;
    #endregion

    #region Private Variables
    private float[,] noiseMap;
    private int[,] forestMap;
    private System.Random pseudoRandom;
    #endregion

    private void Start()
    {
        GenerateMap();
    }

    public void GenerateMap()
    {
        // Start the random number generator
        StartRandomSeed();

        // Generate the base noise map
        noiseMap = Noise.GenerateNoiseMap(mapWidth, mapHeight, pseudoRandom.Next(), noiseScale, octaves, persistance, lacunarity, offset);

        //Process Map
        ForestGenerator forest = GetComponent<ForestGenerator>();
        forestMap = forest.ProcessMap(noiseMap, pseudoRandom.Next());

        // Display the modified terrain
        MapDisplay display = GetComponent<MapDisplay>();
        display.SetHeightmap(noiseMap, mapDepth);
        List<TreeInstance> trees = GenerateTreeInstances();
        display.SetTrees(trees);
    }

    private List<TreeInstance> GenerateTreeInstances()
    {
        List<TreeInstance> trees = new List<TreeInstance>();
        for (int x = 0; x < mapWidth; x++)
        {
            for (int y = 0; y < mapHeight; y++)
            {
                if (forestMap[x, y] == 1)
                {
                    TreeInstance tree = new TreeInstance
                    {
                        position = new Vector3((float)x / mapWidth, 0, (float)y / mapHeight),
                        prototypeIndex = 0, // Use index 0 for the first tree prototype
                        widthScale = 1,
                        heightScale = 1,
                        color = Color.white,
                        lightmapColor = Color.white
                    };
                    trees.Add(tree);
                }
            }
        }
        return trees;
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
