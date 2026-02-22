using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [SerializeField] private Transform _target; // The target to follow
    [SerializeField] private float _zOffset = 20f; // Y-axis offset from the target
    void Start()
    {
        transform.position = new Vector3(_target.position.x, transform.position.y, _target.position.z + _zOffset);
    }

    // Update is called once per frame
    void Update()
    {
        transform.position = new Vector3(_target.position.x, transform.position.y, _target.position.z + _zOffset);
    }
}
