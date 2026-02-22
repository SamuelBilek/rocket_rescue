using UnityEngine;
using UnityEngine.UI;

public class SavedProgress : MonoBehaviour
{
    [SerializeField]
    private bool _isBeingSaved = false;
    public bool IsBeingSaved
    {
        get { return _isBeingSaved; }
    }
    [SerializeField]
    private bool _isSaved = false;
    public bool IsSaved
    {
        get { return _isSaved; }
    }
    // <summary>
    // Time when the object started being saved
    // </summary>
    [SerializeField]
    private float _timeStartedSaving = 0f;
    private float _timeToSaveSeconds = 2f;

    private Vector3 _originalScale = new Vector3(0.02f, 0.08f, 0.02f);

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // hide the object
        gameObject.transform.localScale = new Vector3(0, 0, 0);

    }

    // Update is called once per frame
    void Update()
    {
        if (_isBeingSaved)
        {
            // check if the object is being saved for 2 seconds
            if (Time.time - _timeStartedSaving > _timeToSaveSeconds)
            {
                // save the object
                Debug.Log("Object saved");
                _isBeingSaved = false;
                _isSaved = true;
                ToggleHidden();
            }
            else
            {
                Slider savedProgressSlider = gameObject.GetComponentInChildren<Slider>();
                savedProgressSlider.value = (Time.time - _timeStartedSaving) / _timeToSaveSeconds;

                // show saving progress
                Debug.Log("Saving object: " + (Time.time - _timeStartedSaving) + " seconds");

            }
        }

    }

    public void StartSave()
    {
        _isBeingSaved = true;
        _timeStartedSaving = Time.time;
        ToggleHidden();

    }

    public void StopSave()
    {
        if (_isBeingSaved)
        {
            Debug.Log("Saving stopped");
            _isBeingSaved = false;
            _timeStartedSaving = 0f;
            ToggleHidden();
        }
    }
    
    private void ToggleHidden()
    {
        if (gameObject.transform.localScale == new Vector3(0, 0, 0))
        {
            gameObject.transform.localScale = _originalScale;
        }
        else
        {
            gameObject.transform.localScale = new Vector3(0, 0, 0);
        }
    }
}
