using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MapSettings : MonoBehaviour
{
    public Generator generator;

    [Header("Map Dimensions")]
    public Slider mapDepth;

    [Header("Noise Settings")]
    public Slider noiseScale;
    public Slider octaves;
    public Slider persistance;
    public Slider lacunarity;
    public Slider offsetX;
    public Slider offsetY;

    [Header("Water Settings")]
    public Slider waterLevel;

    [Header("Generator Control")]
    public TMP_InputField seed;

    void Start()
    {
        setSliderValue();
    }

    void Update()
    {
        getSliderValue();
    }

    public void setSliderValue()
    {
        mapDepth.value = Normalize(10, 0f, 50f);
        noiseScale.value = Normalize(50, 0f, 500f);
        octaves.value = Normalize(4, 1f, 10f);
        persistance.value = .14f;
        lacunarity.value = Normalize(4.2f, 1f, 10f);
        offsetX.value = Normalize(1000f, 950f, 1050f);
        offsetY.value = Normalize(1000f, 950f, 1050f);
        waterLevel.value = .35f;
        seed.text = "lokesh";
    }

    public float Normalize(float value, float lower, float higher)
    {
        return (value - lower) / (higher - lower);
    }

    public float Denormalize(float normalized, float lower, float higher)
    {
        return normalized * (higher - lower) + lower;
    }

    public void getSliderValue()
    {
        generator.mapDepth = (int)Denormalize(mapDepth.value, 0f, 50f);
        generator.noiseScale = Denormalize(noiseScale.value, 0f, 500f);
        generator.octaves = (int)Denormalize(octaves.value, 1f, 10f);
        generator.persistance = persistance.value;
        generator.lacunarity = Denormalize(lacunarity.value, 1f, 10f);
        generator.offset.x = Denormalize(offsetX.value, 950f, 1050f);
        generator.offset.y = Denormalize(offsetY.value, 950f, 1050f);
        generator.waterLevel = waterLevel.value;
        generator.seed = seed.text;
    }
}
