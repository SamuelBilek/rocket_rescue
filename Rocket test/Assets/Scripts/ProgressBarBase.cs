using TMPro;
using UnityEngine;

public class ProgressBarBase : MonoBehaviour
{
    public float MaxValue { get; set; } = 100f;
    public float CurrentValue { get; set; } = 0f;
    public float MinValue { get; set; } = 0f;
    [SerializeField] private RectTransform _backgroundImage;
    [SerializeField] private RectTransform _foregroundImage;
    public TextMeshProUGUI Text;
    void Start()
    {
        UpdateStretch();
    }

    // Update is called once per frame
    void Update()
    {
        UpdateStretch();
    }

    private void UpdateStretch()
    {
        if (CurrentValue > MaxValue)
        {
            _foregroundImage.localScale = new Vector3(1, _foregroundImage.localScale.y, _foregroundImage.localScale.z);
        }
        else if (CurrentValue < MinValue)
        {
            _foregroundImage.localScale = new Vector3(0, _foregroundImage.localScale.y, _foregroundImage.localScale.z);
        }
        else
        {
            _foregroundImage.localScale = new Vector3(CurrentValue / (MaxValue - MinValue), _foregroundImage.localScale.y, _foregroundImage.localScale.z);
        }
    }
}
