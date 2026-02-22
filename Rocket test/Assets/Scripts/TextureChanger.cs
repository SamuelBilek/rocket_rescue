using UnityEngine;

public class TextureChanger : MonoBehaviour
{
    [SerializeField] private int textureSetIndex = 0;
    [SerializeField] private int maxTextureSetIndex = 4;
    [SerializeField] private Texture[] textureSet0;
    [SerializeField] private Texture[] textureSet1;
    [SerializeField] private Texture[] textureSet2;
    [SerializeField] private Texture[] textureSet3;
    [SerializeField] private Texture[] textureSet4;
    [SerializeField] private float changeInterval = 0.5f;
    [SerializeField] private float rotationDirection = -1f;
    [SerializeField] private float rotationSpeed = 10f;

    [SerializeField] private Renderer _planeRenderer;
    private int currentTextureIndex = 0;
    private float timer = 0f;

    private Texture[] GetTextureSet()
    {
        switch (textureSetIndex)
        {
            case 0:
                return textureSet0;
            case 1:
                return textureSet1;
            case 2:
                return textureSet2;
            case 3:
                return textureSet3;
            case 4:
                return textureSet4;
            default:
                Debug.LogError("Skill issue, invalid texture set index");
                return new Texture[] { };
        }
    }
    void Start()
    {
        rotationDirection = Random.Range(0, 2) == 0 ? -1 : 1;

        // random between 0 and maxTextureSetIndex
        textureSetIndex = Random.Range(0, maxTextureSetIndex + 1);
        Texture[] textures = GetTextureSet();
        if (textures.Length > 0)
        {
            _planeRenderer.material.SetTexture("_BaseMap", textures[0]);
        }

    }

    void Update()
    {
        // rotate around Y axis
        transform.Rotate(0, rotationSpeed * Time.deltaTime * rotationDirection, 0);

        Texture[] textures = GetTextureSet();
        if (textures.Length == 0) return;

        timer += Time.deltaTime;

        if (Random.Range(0, 4) == 0 && timer >= changeInterval)
        {
            timer = 0f;
            // Change to the random texture from the array
            currentTextureIndex = Random.Range(0, textures.Length);
            // currentTextureIndex = (currentTextureIndex + 1) % textures.Length;
            _planeRenderer.material.SetTexture("_BaseMap", textures[currentTextureIndex]);
        }
    }

    public void Hide()
    {
        _planeRenderer.enabled = false;
    }
    
    public void Show()
    {
        _planeRenderer.enabled = true;
    }
}