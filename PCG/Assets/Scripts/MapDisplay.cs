using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class MapDisplay : MonoBehaviour
{
    public Terrain terrainRender;
    public TerrainLayer[] terrainLayers;
    public float[] textureThresholds;
    public TreePrototype[] treePrototypes;

    private void Start()
    {
        if (terrainRender != null && treePrototypes != null)
        {
            terrainRender.terrainData.treePrototypes = treePrototypes;
        }
    }

    public void SetHeightmap(float[,] noiseMap, float depth)
    {
        int width = noiseMap.GetLength(0);
        int height = noiseMap.GetLength(1);

        terrainRender.terrainData.heightmapResolution = width + 1;
        terrainRender.terrainData.size = new Vector3(width, depth, height);
        terrainRender.terrainData.SetHeights(0, 0, noiseMap);
    }

    public void SetTrees(List<TreeInstance> trees)
    {
        if (terrainRender != null)
        {
            terrainRender.terrainData.treeInstances = trees.ToArray();
        }
    }

}
