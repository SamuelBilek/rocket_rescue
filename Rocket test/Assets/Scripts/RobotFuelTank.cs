using System;
using UnityEngine;

public class RobotFuelTank : FuelTank
{
    [SerializeField]
    private AudioClip _transferSound;
    private AudioSource _transferAudioSource;
    protected override void Start()
    {
        base.Start();
        _transferAudioSource = gameObject.AddComponent<AudioSource>();
    }
    protected override void OnTriggerEnter(Collider other)
    {
        base.OnTriggerEnter(other);
        if (other.gameObject.GetComponent<Rocket>())
        {
            if (IsEmpty())
            {
                Debug.Log("Tank is empty, cannot transfer fuel.");
                return;
            }
            if (other.gameObject.GetComponent<FuelTank>().IsFull())
            {
                Debug.Log("Rocket tank is full, cannot transfer fuel.");
                return;
            }
            FuelTank otherTank = other.gameObject.GetComponent<FuelTank>();
            float fuelNeeded = Math.Min(otherTank.MaxFuelAmount - otherTank.FuelAmount, FuelAmount);
            TransferFuel(otherTank, fuelNeeded);
            SoundManager.Instance.PlaySFX(_transferSound, _transferAudioSource);
        }
    }
}
