using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class Explorer
{
    public GameObject explorerObject;

    public float exploreRadius = 10f;
}

public class FogOfWar : MonoBehaviour
{
    [SerializeField] private Color fogColor = Color.black; // color of the fog
    [SerializeField] private LayerMask fogLayer;     // layer of that plane
    [SerializeField] private Explorer[] explorers; // array of explorers

    private Mesh mesh;
    private Vector3[] vertices;
    private Color[] colors;

    void Start()
    {
        // grab the mesh/filter from the plane, initialize all verts to opaque black
        mesh     = GetComponent<MeshFilter>().mesh;
        vertices = mesh.vertices;
        colors   = new Color[vertices.Length];
        for (int i = 0; i < colors.Length; i++)
            colors[i] = fogColor;

        mesh.colors = colors;
    }

    void Update()
    {
        foreach (Explorer explorer in explorers)
        {
            float radiusIntensity = 1f;
            if (explorer.explorerObject.GetComponent<Robot>())
            {
                Robot robot = explorer.explorerObject.GetComponent<Robot>();
                if (robot.Energy <= 0f)
                {
                    for (int i = 0; i < colors.Length; i++)
                        colors[i] = fogColor;
                    continue;
                }
            }
            else if (explorer.explorerObject.GetComponent<Rocket>())
            {
                FuelTank fuelTank = explorer.explorerObject.GetComponent<FuelTank>();
                radiusIntensity = fuelTank.FuelAmount / fuelTank.MaxFuelAmount;
            }
            RaycastHit hit;
            if (Physics.Raycast(explorer.explorerObject.transform.position, Vector3.up, out hit, Mathf.Infinity, fogLayer))
            {
                float radiusSquared = explorer.exploreRadius * explorer.exploreRadius * radiusIntensity;
                
                //Debug.Log("Hit: " + hit.collider.name);
                // for each vertex in the plane...
                for (int i = 0; i < vertices.Length; i++)
                {
                    // vertex in world‐space (use the plane's transform!)
                    Vector3 worldV = transform.TransformPoint(vertices[i]);
                    float distSqr  = (worldV - hit.point).sqrMagnitude;

                    if (distSqr < radiusSquared)
                    {
                        // carve out a circular hole by reducing alpha
                        float targetA = distSqr / radiusSquared;
                        colors[i].a   = Mathf.Min(colors[i].a, targetA);
                    }
                }
            }
        }
        // push the new colors back into the mesh
        mesh.colors = colors;
    }
}
