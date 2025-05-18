using UnityEngine;
using System.Collections;
using UnityEditor;

[CustomEditor(typeof(Generator))]
public class MapGeneratorEditor : Editor
{

    public override void OnInspectorGUI()
    {
        Generator mapGen = (Generator)target;

        if (DrawDefaultInspector())
        {
            if (mapGen.autoUpdate)
            {
                mapGen.GenerateMap();
            }
        }

        if (GUILayout.Button("Generate"))
        {
            mapGen.GenerateMap();
        }
    }
}