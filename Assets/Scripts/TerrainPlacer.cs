using UnityEngine;
using System.Collections.Generic;

public class TerrainPlacer : MonoBehaviour
{
    public int planeCount = 55;
    public Vector2 spacing = new Vector2(15f, 15f);
    public GameObject centerPrefab;
    public PlayerData playerData; // ScriptableObject referansý

    void Start()
    {
        PlacePlanes();
    }

    void PlacePlanes()
    {
        int terrainLayer = LayerMask.NameToLayer("Terrain");
        if (terrainLayer == -1)
        {
            Debug.LogError("Layer 'Terrain' bulunamadý.");
            return;
        }

        for (int i = 0; i < planeCount; i++)
        {
            GameObject plane = GameObject.CreatePrimitive(PrimitiveType.Plane);
            plane.transform.localScale = Vector3.one;

            int row = i / 10;
            int col = i % 10;
            Vector3 position = new Vector3(col * spacing.x, 0, row * spacing.y);
            plane.transform.position = position;

            Renderer renderer = plane.GetComponent<Renderer>();
            if (renderer != null)
            {
                Material blueMat = new Material(Shader.Find("Standard"));
                blueMat.color = Color.blue;
                renderer.material = blueMat;
            }

            plane.tag = "Terrain";
            plane.layer = terrainLayer;
            plane.name = $"TerrainPlane_{i + 1}";

            if (centerPrefab != null)
            {
                string gemName = $"Zumrut_{i}";

                // Eðer daha önce toplanmýþsa hiç oluþturma
                if (playerData.toplanan_nesne.Contains(gemName))
                    continue;

                GameObject gem = Instantiate(centerPrefab, position + Vector3.up * 0.5f, Quaternion.identity);
                gem.transform.SetParent(plane.transform);
                gem.name = gemName;

                Renderer gemRenderer = gem.GetComponentInChildren<Renderer>();
                if (gemRenderer != null)
                {
                    Color randomColor = Color.HSVToRGB(Random.value, 0.8f, 1f);
                    Material mat = new Material(Shader.Find("Standard"));
                    mat.color = randomColor;
                    gemRenderer.material = mat;
                }

                gem.tag = "toplanacak";
            }
        }
    }
}
