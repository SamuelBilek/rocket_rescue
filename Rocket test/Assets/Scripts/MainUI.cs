using UnityEngine;
using UnityEngine.UIElements;

public class MainUI : MonoBehaviour
{
    [SerializeField]
    private Rocket _rocket;
    private int _maxSaveableObjects = 0;
    private int _currentSaveableObjects = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Rocket rocket = FindFirstObjectByType<Rocket>();
        VisualElement root = GetComponent<UIDocument>().rootVisualElement;
        root.Q<ProgressBar>("FuelBar").highValue = rocket.GetComponent<FuelTank>().MaxFuelAmount;

        // get all saveable persons in the scene
        SaveablePerson[] saveablePersons = FindObjectsByType<SaveablePerson>(FindObjectsSortMode.None);
        _maxSaveableObjects = saveablePersons.Length;
        root.Q<ProgressBar>("SavableRemainingBar").highValue = _maxSaveableObjects;
    }

    // Update is called once per frame
    void Update()
    {
        VisualElement root = GetComponent<UIDocument>().rootVisualElement;
        FuelTank fuelTank = _rocket.GetComponent<FuelTank>();
        root.Q<ProgressBar>("FuelBar").value = fuelTank.FuelAmount;
        root.Q<ProgressBar>("FuelBar").title = "Fuel: " + fuelTank.FuelAmount.ToString("0.00") + " / " + fuelTank.MaxFuelAmount.ToString("0.00");

        // get all saveable persons in the scene
        SaveablePerson[] saveablePersons = FindObjectsByType<SaveablePerson>(FindObjectsSortMode.None);
        _currentSaveableObjects = saveablePersons.Length;

        root.Q<ProgressBar>("SavableRemainingBar").value = _currentSaveableObjects;
        if (_currentSaveableObjects == 0)
        {
            root.Q<ProgressBar>("SavableRemainingBar").title = "All astronauts saved";
        }
        else
        {
            root.Q<ProgressBar>("SavableRemainingBar").title = "Astronauts remaining: " + _currentSaveableObjects;
        }

    }
}
