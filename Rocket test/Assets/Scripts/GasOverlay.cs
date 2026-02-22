using UnityEngine;

public class GasOverlay : MonoBehaviour
{
    private int rotationDirection = -1;
    private float rotationSpeed = 1f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rotationDirection = Random.Range(0, 2) == 0 ? -1 : 1;
        rotationSpeed = Random.Range(0.5f, 1.5f);
        // get parent gas object
        Gas gas = gameObject.GetComponentInParent<Gas>();
        float scale = (float)gas.GasAmount * 0.025f * 0.4f;
        transform.localScale = transform.localScale + new Vector3(scale, scale, scale);
        // set location random on Y axis
        float y = Random.Range(-180f, 180f);
        transform.localRotation = Quaternion.Euler(0, y, 0);
    }

    // Update is called once per frame
    void Update()
    {
        // rotate around Y axis
        transform.Rotate(0, 10f * Time.deltaTime * rotationDirection * rotationSpeed, 0);        
    }
}
