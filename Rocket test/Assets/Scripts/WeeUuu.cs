using UnityEngine;

public class WeeUuu : MonoBehaviour
{

    [SerializeField] private Texture wee;
    [SerializeField] private Texture uuu;

    [SerializeField] private float timeToWeeUuu = 0.25f;
    [SerializeField] private Renderer _renderer;


    void Start()
    {
        _renderer.material.SetTexture("_BaseMap", wee);
    }

    void Update()
    {
        if (Time.time % timeToWeeUuu < timeToWeeUuu / 2)
        {
            _renderer.material.SetTexture("_BaseMap", wee);
        }
        else
        {
            _renderer.material.SetTexture("_BaseMap", uuu);
        }
    }
}
