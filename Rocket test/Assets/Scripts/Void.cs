using UnityEngine;

public class Void : MonoBehaviour
{
    [SerializeField] private float _moveSpeed = 0.5f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.position += transform.right * _moveSpeed * Time.deltaTime;
    }
}
