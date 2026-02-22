using UnityEngine;

public class FuelTank : MonoBehaviour
{
    [SerializeField] protected float _fuelAmount = 0; // Amount of fuel in the tank
    [SerializeField] protected float _maxFuelAmount = 100; // Maximum capacity of the tank
    [SerializeField]
    private AudioClip _pickupSound;
    private AudioSource _pickupAudioSource;
    protected virtual void Start()
    {
        _pickupAudioSource = gameObject.AddComponent<AudioSource>();
    }

    public float FuelAmount
    {
        get { return _fuelAmount; }
    }

    public float MaxFuelAmount
    {
        get { return _maxFuelAmount; }
    }

    public bool IsFull()
    {
        return _fuelAmount >= _maxFuelAmount;
    }

    public bool IsEmpty()
    {
        return _fuelAmount <= 0;
    }
    
    public void IntakeFuel(float amount)
    {
        _fuelAmount += amount;
        if (_fuelAmount > _maxFuelAmount)
        {
            _fuelAmount = _maxFuelAmount; // Cap the fuel to max capacity
        }
    }

    public void DrainFuel(float amount)
    {
        _fuelAmount -= amount;
        if (_fuelAmount < 0)
        {
            _fuelAmount = 0; // Prevent negative fuel
        }
    }

    public void TransferFuel(FuelTank targetTank, float amount)
    {
        if (_fuelAmount >= amount)
        {
            DrainFuel(amount);
            targetTank.IntakeFuel(amount);
        }
    }

    public void TransferAllFuel(FuelTank targetTank)
    {
        TransferFuel(targetTank, _fuelAmount);
        Debug.Log("Transferred all fuel to " + targetTank.name + ". " + targetTank.name + " now has " + targetTank._fuelAmount + " fuel.");
    }

    protected virtual void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.GetComponentInParent<Gas>())
        {
            if (IsFull())
            {
                Debug.Log("Tank is full, cannot intake more gas.");
                return;
            }
            Gas gas = other.gameObject.GetComponentInParent<Gas>();
            Debug.Log("Gas amount: " + gas.GasAmount);
            IntakeFuel(gas.GasAmount);
            Debug.Log("Fuel level: " + _fuelAmount);
            SoundManager.Instance.PlaySFX(_pickupSound, _pickupAudioSource);
            Destroy(gas.gameObject);
        }
    }
}
