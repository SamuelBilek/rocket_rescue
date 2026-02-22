using System;
using System.Runtime.InteropServices;
using UnityEngine;


public class Gas : MonoBehaviour
{
    [SerializeField]
    private int minGas = 25;
    [SerializeField]
    private int maxGas = 75;

    public int GasAmount { get; set; }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GasAmount = UnityEngine.Random.Range(minGas, maxGas);
        float scale = (float)Math.Log(GasAmount) * 0.025f * 0.2f;
        transform.localScale = transform.localScale + new Vector3(scale, scale, scale);
        // set location random on Y axis
        float y = UnityEngine.Random.Range(-180f, 180f);
        transform.localRotation = Quaternion.Euler(0, y, 0);

    }
}
