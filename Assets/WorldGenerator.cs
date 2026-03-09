using UnityEngine;
using Unity.Mathematics;

public class ChunkGenerator : MonoBehaviour
{
    public int chunkSizeX = 64;
    public int chunkSizeY = 32;
    public int chunkSizeZ = 64;
    public float terrainScale = 0.05f;
    public float climateScale = 0.02f;
    public int baseHeight = 15;
    public int heightAmplitude = 10;
    public int waterLevel = 14;
    public int seed = 1234;

    public GameObject Desert;
    public GameObject Forest;
    public GameObject Grass;
    public GameObject Savanna;
    public GameObject Snow;
    public GameObject Steppe;
    public GameObject Taiga;
    public GameObject TropicalRainForest;
    public GameObject Tundra;
    public GameObject Water;

    private float[,] landmassMap;
    private float[,] temperatureMap;
    private float[,] humidityMap;

    Transform chunkParent;

    void Start()
    {
        GenerateNoiseMaps();
        GenerateChunk();
    }

    void GenerateNoiseMaps()
    {
        landmassMap = new float[chunkSizeX, chunkSizeZ];
        temperatureMap = new float[chunkSizeX, chunkSizeZ];
        humidityMap = new float[chunkSizeX, chunkSizeZ];

        float2 offset = new float2(seed, seed);

        for (int x = 0; x < chunkSizeX; x++)
        {
            for (int z = 0; z < chunkSizeZ; z++)
            {
                float nx = (x + offset.x) * terrainScale;
                float nz = (z + offset.y) * terrainScale;

                landmassMap[x, z] = (noise.snoise(new float2(nx, nz)) + 1f) / 2f;

                float cx = (x + offset.x) * climateScale;
                float cz = (z + offset.y) * climateScale;

                float latitude = 1f - Mathf.Abs((float)z / chunkSizeZ - 0.5f) * 2f;
                float tempNoise = (noise.snoise(new float2(cx * 0.5f, cz * 0.5f)) + 1f) / 2f;
                temperatureMap[x, z] = latitude * 0.7f + tempNoise * 0.3f;

                humidityMap[x, z] = (noise.snoise(new float2(cx + 200f, cz + 200f)) + 1f) / 2f;
            }
        }
    }

    void GenerateChunk()
    {
        chunkParent = new GameObject("Chunk").transform;
        chunkParent.parent = transform;

        for (int x = 0; x < chunkSizeX; x++)
        {
            for (int z = 0; z < chunkSizeZ; z++)
            {
                int height = baseHeight + Mathf.RoundToInt(landmassMap[x, z] * heightAmplitude);
                height = Mathf.Clamp(height, 0, chunkSizeY - 1);

                bool isWater = height <= waterLevel;

                if (isWater)
                {
                    for (int y = 0; y <= waterLevel; y++)
                        Instantiate(Water, new Vector3(x, y, z), Quaternion.identity, chunkParent);
                }
                else
                {
                    float temp = temperatureMap[x, z];
                    float hum = humidityMap[x, z];
                    GameObject biome = GetBiome(temp, hum, height);

                    for (int y = 0; y <= height; y++)
                        Instantiate(biome, new Vector3(x, y, z), Quaternion.identity, chunkParent);
                }
            }
        }
    }

    GameObject GetBiome(float temp, float hum, int height)
    {
        if (height > baseHeight + heightAmplitude * 0.8f)
            return Snow;

        if (temp < 0.33f)
        {
            if (hum < 0.4f) return Tundra;
            return Taiga;
        }

        if (temp < 0.66f)
        {
            if (hum < 0.33f) return Steppe;
            if (hum < 0.66f) return Grass;
            return Forest;
        }

        if (hum < 0.33f) return Desert;
        if (hum < 0.66f) return Savanna;
        return TropicalRainForest;
    }
}