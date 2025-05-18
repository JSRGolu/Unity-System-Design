using UnityEngine;

public class WaterAnimation : MonoBehaviour
{
    public float scrollSpeed = 0.1f;
    private Material waterMaterial;
    private Vector2 offset;

    void Start()
    {
        waterMaterial = GetComponent<Renderer>().material;
    }

    void Update()
    {
        offset = new Vector2(Time.time * scrollSpeed, Time.time * scrollSpeed);
        waterMaterial.mainTextureOffset = offset;
    }
}