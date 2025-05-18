using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Net;
using UnityEngine;

public class ForestGenerator : MonoBehaviour
{
    #region Serialized Variables
    [Header("Trees Generation")]
    [Range(0, 100)]
    public int randomFillPercent;
    public int numPatches;
    public int patchRadius;
    public int smoothening;

    [Header("Pathing")]
    public float maxDeviation;
    public int segments;
    #endregion

    #region Private Variables
    private int[,] forestMap;
    private int mapWidth;
    private int mapHeight;
    private Vector2Int startPoint;
    private System.Random prng;
    private List<Vector2Int> patchCenters = new List<Vector2Int>();
    private List<Vector2Int> path = new List<Vector2Int>();
    private List<Vector2Int> waypoints = new List<Vector2Int>();
    private List<Vector2> pathPoints = new List<Vector2>();
    #endregion

    public int[,] ProcessMap(float[,]noiseMap, int seed)
    {
        // Stage 0: initialise map variables
        mapWidth = noiseMap.GetLength(0);
        mapHeight = noiseMap.GetLength(1);

        forestMap = new int[mapWidth, mapHeight];
        prng = new System.Random(seed);

        // Stage 1: populate the grid cells
        PopulateMap();

        // Stage 2: apply cellular automata rules
        for (int i = 0; i < smoothening; i++)
        {
            SmoothMap();
        }

        // Stage 3: finalise the map
        GeneratePathing();

        return forestMap;
    }

    private void PopulateMap()
    {
        ForestFill();
        startPoint = returnStartPoint();
        CreatePatches();
    }

    private void ForestFill()
    {
        for (int x = 0; x < mapWidth; x++)
        {
            for (int y = 0; y < mapHeight; y++)
            {
                if (x == 0 || x == mapWidth - 1 || y == 0 || y == mapHeight - 1)
                {
                    forestMap[x, y] = 1; // Edge cells are always trees
                }
                else
                {
                    forestMap[x, y] = (prng.Next(0, 100) < randomFillPercent) ? 1 : 0;
                }
            }
        }
    }

    public Vector2Int returnStartPoint()
    {
        Vector2Int sp = new Vector2Int(prng.Next(mapWidth), prng.Next(mapHeight));
        ClearForest(sp, 30);
        return sp;
    }

    private void CreatePatches()
    {
        for (int i = 0; i < numPatches; i++)
        {
            int x = prng.Next(2, mapWidth - 2);
            int y = prng.Next(2, mapHeight - 2);

            Vector2Int center = new Vector2Int(x, y);

            // Skip patch if too close to start or end points
            if (Vector2Int.Distance(center, startPoint) < patchRadius + 50)
            {
                i--;
                continue;
            }

            patchCenters.Add(center);

            ClearForest(center, patchRadius);
        }
        path.AddRange(patchCenters);
    }

    void ClearForest(Vector2Int pCenter, int pRadius)
    {
        for (int patchX = -pRadius; patchX <= pRadius; patchX++)
        {
            for (int patchY = -pRadius; patchY <= pRadius; patchY++)
            {
                int newX = pCenter.x + patchX;
                int newY = pCenter.y + patchY;

                if (IsInMapRange(newX, newY))
                {
                    if (patchX * patchX + patchY * patchY <= pRadius * pRadius)
                    {
                        forestMap[newX, newY] = 0;
                    }
                }
            }
        }
    }

    private void SmoothMap()
    {
        int[,] newMap = new int[mapWidth, mapHeight];

        for (int x = 0; x < mapWidth; x++)
        {
            for (int y = 0; y < mapHeight; y++)
            {
                int neighbourTreeTiles = GetSurroundingTreeCount(x, y);
                // Rules: >4 tree neighbours = tree, <3 = path, else unchanged
                if (neighbourTreeTiles > 4)
                    newMap[x, y] = 1;
                else if (neighbourTreeTiles < 3)
                    newMap[x, y] = 0;
                else
                    newMap[x, y] = forestMap[x, y];
            }
        }
        forestMap = newMap;
    }

    int GetSurroundingTreeCount(int gridX, int gridY)
    {
        int treeCount = 0;
        for (int neighbourX = gridX - 1; neighbourX <= gridX + 1; neighbourX++)
        {
            for (int neighbourY = gridY - 1; neighbourY <= gridY + 1; neighbourY++)
            {
                if (IsInMapRange(neighbourX, neighbourY))
                {
                    if (neighbourX != gridX || neighbourY != gridY)
                    {
                        treeCount += forestMap[neighbourX, neighbourY];
                    }
                }
                else
                {
                    treeCount++;
                }
            }
        }
        return treeCount;
    }

    private void GeneratePathing()
    {
        waypoints.AddRange(path);

        Vector2Int currentPoint = startPoint;
        List<Vector2Int> visited = new List<Vector2Int> { currentPoint };

        // Connect to nearest unvisited waypoint until all are connected
        while (waypoints.Count > 0)
        {
            Vector2Int nearest = Vector2Int.zero;
            float minDistance = float.MaxValue;
            foreach (Vector2Int waypoint in waypoints)
            {
                float distance = Vector2Int.Distance(currentPoint, waypoint);
                if (distance < minDistance)
                {
                    minDistance = distance;
                    nearest = waypoint;
                }
            }

            DrawPath(currentPoint, nearest);

            currentPoint = nearest;
            visited.Add(currentPoint);
            waypoints.Remove(nearest);
        }
    }

    private void DrawPath(Vector2Int from, Vector2Int to)
    {
        GenerateCurvedPath(from, to, segments, maxDeviation, pathPoints);

        for (int i = 0; i < pathPoints.Count - 1; i++)
        {
            Vector2 start = pathPoints[i];
            Vector2 end = pathPoints[i + 1];

            int steps = Mathf.Max(Mathf.Abs((int)(end.x - start.x)), Mathf.Abs((int)(end.y - start.y))) + 1;
            for (int step = 0; step <= steps; step++)
            {
                float t = step / (float)steps;
                int x = Mathf.RoundToInt(Mathf.Lerp(start.x, end.x, t));
                int y = Mathf.RoundToInt(Mathf.Lerp(start.y, end.y, t));

                if (IsInMapRange(x, y))
                {
                    forestMap[x, y] = 0;

                    Vector2Int[] neighbours = new Vector2Int[]
                    {
                        new Vector2Int(x + 1, y),
                        new Vector2Int(x - 1, y),
                        new Vector2Int(x, y + 1),
                        new Vector2Int(x, y - 1)
                    };

                    int neighbourIndex = prng.Next(0, neighbours.Length);
                    Vector2Int neighbour = neighbours[neighbourIndex];

                    if (IsInMapRange(neighbour.x, neighbour.y))
                        forestMap[neighbour.x, neighbour.y] = 0;
                }
            }
        }
    }

    void GenerateCurvedPath(Vector2 from, Vector2 to, int segments, float maxDeviation, List<Vector2> pathPoints)
    {
        if (segments <= 0)
        {
            if (!pathPoints.Contains(from))
            {
                pathPoints.Add(from);
            }
            pathPoints.Add(to);
            return;
        }

        Vector2 midpoint = (from + to) / 2f;

        Vector2 direction = (to - from).normalized;
        Vector2 perpendicular = new Vector2(-direction.y, direction.x);
        float deviation = (float)(prng.NextDouble() * 2 - 1) * maxDeviation;
        midpoint += perpendicular * deviation;

        midpoint.x = Mathf.Clamp(midpoint.x, 1, mapWidth - 2);
        midpoint.y = Mathf.Clamp(midpoint.y, 1, mapHeight - 2);

        GenerateCurvedPath(from, midpoint, segments - 1, maxDeviation * 0.5f, pathPoints);
        GenerateCurvedPath(midpoint, to, segments - 1, maxDeviation * 0.5f, pathPoints);
    }

    bool IsInMapRange(int x, int y)
    {
        return (x >= 0 && x < mapWidth && y >= 0 && y < mapHeight);
    }
}
