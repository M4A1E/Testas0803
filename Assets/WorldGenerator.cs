using UnityEngine;
using Unity.Mathematics;

public class ChunkGenerator : MonoBehaviour
{
    public int chunkSizeX = 16;
    public int chunkSizeY = 32;
    public int chunkSizeZ = 16;
    public float terrainScale = 0.05f;
    public float climateScale = 0.02f;
    public int baseHeight = 15;
    public int heightAmplitude = 10;
    public int waterLevel = 2;
    public int seed = 1234;

    public GameObject Desert;
    public GameObject Forest;
    public GameObject Grass;
    public GameObject Savanna;
    public GameObject Snow;
    public GameObject Steppe;
    public GameObject Taiga;
    public GameObject tRainForest;
    public GameObject Tundra;
    public GameObject Water;

    Transform chunkParent;

    void Start()
    {
        GenerateChunk();
    }

    void GenerateChunk()
    {
        chunkParent = new GameObject("Chunk").transform;
        chunkParent.parent = transform;

        float2 offset = new float2(seed, seed);

        for (int x = 0; x < chunkSizeX; x++)
        {
            for (int z = 0; z < chunkSizeZ; z++)
            {
                float nx = (x + offset.x) * terrainScale;
                float nz = (z + offset.y) * terrainScale;

                float n = (noise.snoise(new float2(nx, nz)) + 1f) / 2f;
                int height = baseHeight + Mathf.RoundToInt(n * heightAmplitude);
                height = Mathf.Clamp(height, 0, chunkSizeY - 1);
                
                float latitude = Mathf.Abs((float)z / chunkSizeZ - 0.5f) * 2f;
                latitude = 1f - latitude;

                float tempNoise =
                    (noise.snoise(new float2(nx * 0.5f, nz * 0.5f)) + 1f) / 2f;

                float temperature = latitude * 0.7f + tempNoise * 0.3f;

                float humidity =
                    (noise.snoise(new float2(nx * 0.7f + 200, nz * 0.7f + 200)) + 1f) / 2f;

                GameObject biome = GetBiome(temperature, humidity, height);

                for (int y = 0; y <= height; y++)
                {
                    Instantiate(biome, new Vector3(x, y, z), Quaternion.identity, chunkParent);
                }

                if (height < waterLevel)
                {
                    for (int y = height + 1; y <= waterLevel; y++)
                    {
                        Instantiate(Water, new Vector3(x, y, z), Quaternion.identity, chunkParent);
                    }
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
        return tRainForest;
    }
}