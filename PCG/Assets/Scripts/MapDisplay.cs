using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class MapDisplay : MonoBehaviour
{
    public Terrain terrainRender;
    public TerrainType[] regions;
    public float regionBlendStrength;
    [Range(0.1f, 100f)]
    public float layerTiling = 10f;

    public void SetHeightmap(float[,] noiseMap, float depth)
    {
        int width = noiseMap.GetLength(0);
        int height = noiseMap.GetLength(1);

        terrainRender.terrainData.heightmapResolution = width + 1;
        terrainRender.terrainData.size = new Vector3(width, depth, height);
        terrainRender.terrainData.SetHeights(0, 0, noiseMap);
    }

    public void SetTexture(float[,] noiseMap)
    {
        if (regions == null || regions.Length == 0)
        {
            Debug.LogError("No regions defined for terrain texture.");
            return;
        }

        // Clone and sort regions by height to ensure correct order
        TerrainType[] sortedRegions = (TerrainType[])regions.Clone();
        System.Array.Sort(sortedRegions, (a, b) => a.height.CompareTo(b.height));

        // Collect terrain layers from sorted regions
        List<TerrainLayer> terrainLayers = new List<TerrainLayer>();
        foreach (var region in sortedRegions)
        {
            if (region.layer == null)
            {
                Debug.LogError($"Terrain layer in region '{region.name}' is not assigned.");
                return;
            }
            // Apply tiling to the layer
            region.layer.tileSize = new Vector2(layerTiling, layerTiling);
            terrainLayers.Add(region.layer);
        }

        // Assign layers to terrain data
        terrainRender.terrainData.terrainLayers = terrainLayers.ToArray();

        int width = noiseMap.GetLength(0);
        int height = noiseMap.GetLength(1);

        // Configure alpha map resolution to match noiseMap dimensions
        terrainRender.terrainData.alphamapResolution = width;

        // Initialize splatmap data array
        int alphamapWidth = terrainRender.terrainData.alphamapWidth;
        int alphamapHeight = terrainRender.terrainData.alphamapHeight;
        float[,,] splatmapData = new float[alphamapWidth, alphamapHeight, terrainLayers.Count];

        // Populate splatmap data
        for (int y = 0; y < alphamapHeight; y++)
        {
            for (int x = 0; x < alphamapWidth; x++)
            {
                int noiseX = Mathf.Clamp(x, 0, width - 1);
                int noiseY = Mathf.Clamp(y, 0, height - 1);
                float currentHeight = noiseMap[noiseX, noiseY];

                // Find adjacent regions for blending
                int lowerIndex = -1;
                for (int i = 0; i < sortedRegions.Length; i++)
                {
                    if (sortedRegions[i].height <= currentHeight) lowerIndex = i;
                    else break;
                }

                int upperIndex;
                float blendFactor = 0f;

                // Handle edge cases
                if (lowerIndex == -1)
                {
                    lowerIndex = upperIndex = 0;
                }
                else if (lowerIndex == sortedRegions.Length - 1)
                {
                    upperIndex = lowerIndex;
                }
                else
                {
                    upperIndex = lowerIndex + 1;
                    float lowerHeight = sortedRegions[lowerIndex].height;
                    float upperHeight = sortedRegions[upperIndex].height;
                    float heightDiff = upperHeight - lowerHeight;

                    if (heightDiff > 0)
                    {
                        blendFactor = Mathf.Clamp01((currentHeight - lowerHeight) / heightDiff);
                        
                        // Apply blend strength
                        float safeBlendStrength = Mathf.Max(regionBlendStrength, 0.001f);
                        blendFactor = Mathf.Pow(blendFactor, 1f / safeBlendStrength);
                    }
                }

                // Assign blended weights
                for (int layer = 0; layer < terrainLayers.Count; layer++)
                {
                    splatmapData[x, y, layer] = 0;
                }

                if (lowerIndex == upperIndex)
                {
                    splatmapData[x, y, lowerIndex] = 1f;
                }
                else
                {
                    splatmapData[x, y, lowerIndex] = 1 - blendFactor;
                    splatmapData[x, y, upperIndex] = blendFactor;
                }
            }
        }

        terrainRender.terrainData.SetAlphamaps(0, 0, splatmapData);
    }

}

[System.Serializable]
public struct TerrainType
{
    public string name;
    [Range(0,1)]
    public float height;
    public TerrainLayer layer;
}

