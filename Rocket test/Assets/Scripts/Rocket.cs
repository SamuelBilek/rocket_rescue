using System;
using UnityEngine;

[RequireComponent(typeof(Rigidbody)), RequireComponent(typeof(FuelTank))]
public class Rocket : MonoBehaviour
{
    [SerializeField]
    private GameObject _inTactModel;
    [SerializeField]
    private GameObject _destroyedModel;
    public int HitPoints { get; private set; } = 100;
    [SerializeField] private int _damageFactor = 10;
    [SerializeField] private float _moveForwardSpeed = 1f;
    [SerializeField] private float _moveBackwardSpeed = 0.1f;
    [SerializeField] private float _moveCalmingSpeed = 1f;
    [SerializeField] private float _rotationSpeed = 180f;
    [SerializeField] private float _rotationCalmingSpeed = 1f;
    [SerializeField] private float _gasConsumptionRate = 1f;
    [SerializeField] private AudioClip _engineSound;

    private TextureChanger _backFlameTextureChanger;
    private TextureChanger _leftFlameTextureChanger;
    private TextureChanger _rightFlameTextureChanger;

    [SerializeField]
    private AudioClip _savingSound;
    private AudioSource _savingAudioSource;

    [SerializeField]
    private AudioClip _savedSound;
    private AudioSource _savedAudioSource;

    [SerializeField]
    private AudioClip _noFuelSound;
    private AudioSource _noFuelAudioSource;

    [SerializeField]
    private AudioClip _collisionSound;
    private AudioSource _collisionAudioSource;

    [SerializeField]
    private AudioClip _destroyedSound;
    private AudioSource _destroyedAudioSource;
    [SerializeField]
    private AudioClip _brakeSound;
    private AudioSource _brakeAudioSource;
    [SerializeField]
    private AudioClip _lowHitPointsSound;
    private AudioSource _lowHitPointsAudioSource;
    
    private Rigidbody _rb;
    private FuelTank _fuelTank;
    private float _thrustInput;
    private float _rotationInput;
    private float _calmDown;
    private bool _usingGas;
    private bool _isCrashed;
    private bool _noFuel;
    private AudioSource _engineAudioSource;



    void Awake()
    {
        _isCrashed = false;
    }

    void Start()
    {
        _rb = GetComponent<Rigidbody>();
        _fuelTank = GetComponent<FuelTank>();
        _engineAudioSource = gameObject.AddComponent<AudioSource>();
        _savingAudioSource = gameObject.AddComponent<AudioSource>();
        _savedAudioSource = gameObject.AddComponent<AudioSource>();
        _noFuelAudioSource = gameObject.AddComponent<AudioSource>();
        _collisionAudioSource = gameObject.AddComponent<AudioSource>();
        _destroyedAudioSource = gameObject.AddComponent<AudioSource>();
        _brakeAudioSource = gameObject.AddComponent<AudioSource>();
        _lowHitPointsAudioSource = gameObject.AddComponent<AudioSource>();

        TextureChanger[] textureChangers = GetComponentsInChildren<TextureChanger>();
        foreach (TextureChanger textureChanger in textureChangers)
        {
            if (textureChanger.gameObject.name == "BackFlame")
            {
                _backFlameTextureChanger = textureChanger;
                _backFlameTextureChanger.Hide();
            }
            if (textureChanger.gameObject.name == "LeftFlame")
            {
                _leftFlameTextureChanger = textureChanger;
                _leftFlameTextureChanger.Hide();
            }
            if (textureChanger.gameObject.name == "RightFlame")
            {
                _rightFlameTextureChanger = textureChanger;
                _rightFlameTextureChanger.Hide();
            }
        }
    }

    void Update()
    {
        if (_noFuel && !_fuelTank.IsEmpty())
        {
            _noFuel = false;
        }
        else if (!_noFuel && _fuelTank.IsEmpty())
        {
            _noFuel = true;
            SoundManager.Instance.PlaySFX(_noFuelSound, _noFuelAudioSource);
        }
        // Get input for thrust and rotation
        _thrustInput = Input.GetAxis("Vertical");
        _rotationInput = Input.GetAxis("Horizontal");
        _calmDown = Input.GetAxis("Jump");
        _usingGas = (_thrustInput != 0 || _rotationInput != 0 || _calmDown != 0) && !_fuelTank.IsEmpty();
        if (_calmDown != 0 && _rb.linearVelocity == Vector3.zero && _rb.angularVelocity == Vector3.zero)
        {
            _usingGas = false;
        }
        if (_usingGas && (_thrustInput > 0 || _rotationInput != 0))
        {
            _engineAudioSource.volume = 1f;
            SoundManager.Instance.PlayContinuousSound(_engineSound, _engineAudioSource);
        }
        else
        {
            SoundManager.Instance.FadeOutContinuousSound(_engineAudioSource, 0.2f);
        }

        if (_usingGas && (_calmDown != 0 || _thrustInput < 0))
        {
            _brakeAudioSource.volume = 1f;
            SoundManager.Instance.PlayContinuousSound(_brakeSound, _brakeAudioSource);
        }
        else
        {
            SoundManager.Instance.FadeOutContinuousSound(_brakeAudioSource, 0.2f);
        }

        if (_usingGas && _thrustInput > 0)
        {
            _backFlameTextureChanger.Show();
        }
        else
        {
            _backFlameTextureChanger.Hide();
        }
        
        if (_usingGas && _rotationInput != 0)
        {
            if (_rotationInput < 0)
            {
                _leftFlameTextureChanger.Show();
                _rightFlameTextureChanger.Hide();
            }
            else
            {
                _leftFlameTextureChanger.Hide();
                _rightFlameTextureChanger.Show();
            }
        }
        else
        {
            _leftFlameTextureChanger.Hide();
            _rightFlameTextureChanger.Hide();
        }
       
    }

    void FixedUpdate()
    {
        if (_noFuel)
        {
            return;
        }
        if (_usingGas)
        {
            _fuelTank.DrainFuel(_gasConsumptionRate * Time.fixedDeltaTime);
        }
        if (_isCrashed)
        {
            return;
        }
        // Apply rotation torque
        if (_rotationInput != 0)
        {
            _rb.AddTorque(transform.up * _rotationInput * _rotationSpeed, ForceMode.Force);
        }

        if (_thrustInput > 0)
        {
            _rb.AddForce(transform.forward.normalized * _moveForwardSpeed * _thrustInput, ForceMode.Force);
        }
        else if (_thrustInput < 0)
        {
            _rb.AddForce(transform.forward.normalized * _moveBackwardSpeed * _thrustInput, ForceMode.Force);
        }   

        if (_calmDown > 0)
        {
            _rb.linearVelocity = Vector3.Lerp(_rb.linearVelocity, Vector3.zero, Time.fixedDeltaTime * _moveCalmingSpeed);
            _rb.angularVelocity = Vector3.Lerp(_rb.angularVelocity, Vector3.zero, Time.fixedDeltaTime * _rotationCalmingSpeed);
        }

    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.layer == LayerMask.NameToLayer("Terrain"))
        {
            HitPoints -= (int)(_damageFactor * Math.Max(_rb.linearVelocity.magnitude, _rb.angularVelocity.magnitude));
            if (HitPoints <= 0)
            {
                HitPoints = 0;
                if (!_isCrashed)
                {
                    _isCrashed = true;
                    SoundManager.Instance.PlaySFX(_destroyedSound, _destroyedAudioSource);
                    _inTactModel.SetActive(false);
                    _destroyedModel.SetActive(true);
                }
            }
            else
            {
                SoundManager.Instance.PlaySFX(_collisionSound, _collisionAudioSource);
                if (HitPoints <= 20)
                {
                    SoundManager.Instance.PlayContinuousSound(_lowHitPointsSound, _lowHitPointsAudioSource);
                }
            }
        }
    }

    void OnTriggerEnter(Collider other)
    {
        SaveablePerson saveablePerson = other.gameObject.GetComponentInParent<SaveablePerson>();
        if (saveablePerson)
        {
            // get SavedProgress component
            SavedProgress savedProgress = saveablePerson.GetComponentInChildren<SavedProgress>();
            if (!savedProgress.IsBeingSaved)
            {
                savedProgress.StartSave();
                SoundManager.Instance.PlayContinuousSound(_savingSound, _savingAudioSource);
            }
        }
    }

    void OnTriggerStay(Collider other)
    {
        SaveablePerson saveablePerson = other.gameObject.GetComponentInParent<SaveablePerson>();
        if (saveablePerson)
        {
            // get SavedProgress component
            SavedProgress savedProgress = saveablePerson.GetComponentInChildren<SavedProgress>();
            if (savedProgress.IsSaved)
            {
                Destroy(saveablePerson.gameObject);
                SoundManager.Instance.FadeOutContinuousSound(_savingAudioSource, 0.1f);
                SoundManager.Instance.PlaySFX(_savedSound, _savedAudioSource);
            }
        }
    }

    void OnTriggerExit(Collider other)
    {
        SaveablePerson saveablePerson = other.gameObject.GetComponentInParent<SaveablePerson>();
        if (saveablePerson)
        {
            SavedProgress savedProgress = saveablePerson.GetComponentInChildren<SavedProgress>();
            savedProgress.StopSave();
            SoundManager.Instance.FadeOutContinuousSound(_savingAudioSource, 0.1f);
        }
    }
}