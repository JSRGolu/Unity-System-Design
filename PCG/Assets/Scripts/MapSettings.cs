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
    public Toggle useRandomSeed;

    void Start()
    {
        setSliderValue();
    }

    public void setSliderValue()
    {
        mapDepth.value = generator.mapDepth;
        noiseScale.value = generator.noiseScale;
        octaves.value = generator.octaves;
        persistance.value = generator.persistance;
        lacunarity.value = generator.lacunarity;
        offsetX.value = generator.offset.x;
        offsetY.value = generator.offset.y;
        waterLevel.value = generator.waterLevel;
        seed.text = generator.seed;
        useRandomSeed.isOn = generator.useRandomSeed;
    }

    public void getSliderValue()
    {

    }
}
