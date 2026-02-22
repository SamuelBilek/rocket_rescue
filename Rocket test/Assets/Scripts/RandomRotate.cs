using UnityEngine;

public class RandomRotate : MonoBehaviour
{
    [SerializeField] private Rocket _rocket;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        transform.RotateAround(_rocket.transform.position, Vector3.up, Random.Range(0f, 360f));
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
