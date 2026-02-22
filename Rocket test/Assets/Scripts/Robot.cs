using UnityEngine;

public class Robot : MonoBehaviour
{
    [SerializeField, Tooltip("Camera used to raycast from screen")]
    private Camera _cam;
    [SerializeField, Tooltip("Acceleration toward the target (units/s²)")]
    private float _acceleration = 20f;
    [SerializeField, Tooltip("Maximum speed (units/s)")]
    private float _maxSpeed = 5f;
    [SerializeField, Tooltip("How close before we start to slow down (units)")]
    private float _slowingRadius = 1f;
    [SerializeField, Tooltip("Distance over which braking & turning degrade")]
    private float _falloffDistance = 5f;
    [SerializeField, Tooltip("Exponential falloff rate (higher = sharper decay)")]
    private float _falloffRate = 0.5f;
    [SerializeField, Tooltip("Height above world origin where we project the mouse")]
    private float _planeHeight = 0f;
    [SerializeField, Tooltip("Object whose distance affects braking & turning")]
    private Transform _ship;
    [SerializeField, Tooltip("Max angular speed when close to reference (deg/s)")]
    private float _maxAngularSpeed = 180f;
    [SerializeField, Tooltip("Min angular speed when far from reference (deg/s)")]
    private float _minAngularSpeed = 20f;
    [SerializeField]
    private float _energyDrainRate = 1f;
    [SerializeField]
    private float _energy = 100f;
    public float Energy { get => _energy; }
    [SerializeField]
    private float _maxEnergy = 100f;
    public float MaxEnergy { get => _maxEnergy; }

    [SerializeField]
    private AudioClip _hoverSound;
    [SerializeField]
    private AudioClip _noEnergySound;

    private Rigidbody _rigidBody;
    private Vector3 _targetPoint;
    private Plane _groundPlane;
    private bool _noEnergy = false;

    private AudioSource _hoverAudioSource;
    private AudioSource _noEnergyAudioSource;

    void Awake()
    {
        _rigidBody = GetComponent<Rigidbody>();
        _rigidBody.interpolation = RigidbodyInterpolation.Interpolate;
        _rigidBody.useGravity = false;
        _rigidBody.constraints = RigidbodyConstraints.FreezeRotation;

        if (_cam == null)
        {
            _cam = Camera.main;
        }

        _groundPlane = new Plane(Vector3.up, Vector3.up * _planeHeight);
        _targetPoint = transform.position;
        _hoverAudioSource = gameObject.AddComponent<AudioSource>();
        _noEnergyAudioSource = gameObject.AddComponent<AudioSource>();
    }

    void Update()
    {
        _energy -= _energyDrainRate * Time.deltaTime;
        if (_energy <= 0f)
        {
            _energy = 0f;
            if (!_noEnergy)
            {
                _noEnergy = true;
                SoundManager.Instance.PlaySFX(_noEnergySound, _noEnergyAudioSource);
                SoundManager.Instance.PlaySpookyAmbiance();
            }
            return;
        }
        if (!Input.GetMouseButton(0))
        {
            return;
        }
        Ray ray = _cam.ScreenPointToRay(Input.mousePosition);
        if (_groundPlane.Raycast(ray, out float enter))
        {
            _targetPoint = ray.GetPoint(enter);
        }
    }

    void FixedUpdate()
    {
        Vector3 toTarget = _targetPoint - _rigidBody.position;
        float dist = toTarget.magnitude;

        if (dist < 0.01f)
        {
            if (_rigidBody.linearVelocity != Vector3.zero)
            {
                SoundManager.Instance.FadeOutContinuousSound(_hoverAudioSource, 0.5f);
                _rigidBody.linearVelocity = Vector3.zero;
            }
            return;
        }

        // Robot is moving let's make some noise
        SoundManager.Instance.PlayContinuousSound(_hoverSound, _hoverAudioSource);

        Vector3 dir = toTarget / dist;

        // Arrive behavior: ramp speed down inside slowing radius
        float targetSpeed = dist > _slowingRadius
            ? _maxSpeed
            : _maxSpeed * (dist / _slowingRadius);

        Vector3 desiredVel = dir * targetSpeed;
        Vector3 deltaV = desiredVel - _rigidBody.linearVelocity;

        float dt = Time.fixedDeltaTime;
        bool isDecelerating = Vector3.Dot(deltaV, _rigidBody.linearVelocity) < 0f;

        // compute exponential falloff based on normalized distance to reference
        float falloff = 1f;
        if (_ship != null)
        {
            float refDist = Vector3.Distance(_ship.position, _rigidBody.position);
            float normalized = refDist / _falloffDistance;
            falloff = Mathf.Exp(-_falloffRate * normalized);
        }

        // clamp velocity change: full accel when speeding up, scaled by falloff when braking
        float maxDelta = _acceleration * dt * (isDecelerating ? falloff : 1f);
        if (deltaV.sqrMagnitude > maxDelta * maxDelta)
        {
            deltaV = deltaV.normalized * maxDelta;
        }

        _rigidBody.linearVelocity += deltaV;

        // apply same falloff to turning
        if (_ship != null && _rigidBody.linearVelocity.sqrMagnitude > 0.001f)
        {
            float angSpeed = Mathf.Lerp(_minAngularSpeed, _maxAngularSpeed, falloff);
            Quaternion desiredRot = Quaternion.LookRotation(_rigidBody.linearVelocity.normalized);
            _rigidBody.MoveRotation(
                Quaternion.RotateTowards(
                    _rigidBody.rotation,
                    desiredRot,
                    angSpeed * dt
                )
            );
        }
    }
}
