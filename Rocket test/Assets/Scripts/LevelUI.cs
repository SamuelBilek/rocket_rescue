using UnityEngine;

public class LevelUI : MonoBehaviour
{
    [SerializeField]
    private Rocket _rocket;
    [SerializeField]
    private ProgressBarBase _rocketFuelBar;
    [SerializeField]
    private ProgressBarBase _rocketHitPointsBar;
    [SerializeField]
    private Robot _robot;
    [SerializeField]
    private ProgressBarBase _robotFuelBar;
    [SerializeField]
    private ProgressBarBase _robotEnergyBar;
    [SerializeField]
    private ProgressBarBase _savedAstronautsBar;
    private FuelTank _rocketFuelTank;
    private FuelTank _robotFuelTank;

    void Start()
    {
        
        _rocketFuelTank = _rocket.GetComponentInChildren<FuelTank>();
        _rocketFuelBar.MaxValue = _rocketFuelTank.MaxFuelAmount;
        _rocketFuelBar.MinValue = 0;
        _rocketFuelBar.CurrentValue = _rocketFuelTank.FuelAmount;

        _rocketHitPointsBar.MaxValue = _rocket.HitPoints;
        _rocketHitPointsBar.MinValue = 0;
        _rocketHitPointsBar.CurrentValue = _rocket.HitPoints;

        _robotFuelTank = _robot.GetComponentInChildren<FuelTank>();
        _robotFuelBar.MaxValue = _robotFuelTank.MaxFuelAmount;
        _robotFuelBar.MinValue = 0;
        _robotFuelBar.CurrentValue = _robotFuelTank.FuelAmount;

        _robotEnergyBar.MaxValue = _robot.Energy;
        _robotEnergyBar.MinValue = 0;
        _robotEnergyBar.CurrentValue = _robot.Energy;

        _savedAstronautsBar.MaxValue = GameManager.Instance.MaxSavedCount;
        _savedAstronautsBar.MinValue = 0;
        _savedAstronautsBar.CurrentValue = GameManager.Instance.CurrentSavedCount;
    }

    // Update is called once per frame
    void Update()
    {
        _rocketFuelBar.CurrentValue = _rocketFuelTank.FuelAmount;
        _rocketFuelBar.Text.text = "Fuel: " + _rocketFuelTank.FuelAmount.ToString("0") + " / " + _rocketFuelTank.MaxFuelAmount.ToString("0");

        float rocketHitPointsPercent = _rocket.HitPoints / _rocketHitPointsBar.MaxValue * 100f;
        _rocketHitPointsBar.CurrentValue = _rocket.HitPoints;
        _rocketHitPointsBar.Text.text = "HP: " + rocketHitPointsPercent.ToString("0") + " %";
        
        _robotFuelBar.CurrentValue = _robotFuelTank.FuelAmount;
        _robotFuelBar.Text.text = "Storage: " + _robotFuelTank.FuelAmount.ToString("0") + " / " + _rocketFuelTank.MaxFuelAmount.ToString("0");

        float robotEnergyPercent = _robot.Energy / _robot.MaxEnergy * 100f;
        _robotEnergyBar.CurrentValue = _robot.Energy;
        _robotEnergyBar.Text.text = "Energy: " + robotEnergyPercent.ToString("0") + " %";

        _savedAstronautsBar.CurrentValue = GameManager.Instance.CurrentSavedCount;
        _savedAstronautsBar.Text.text = "Saved: " + GameManager.Instance.CurrentSavedCount.ToString("0") + " / " + GameManager.Instance.MaxSavedCount.ToString("0");
    }
}
