using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class Movement : MonoBehaviour
{
    [Header("Inputs")]
    [SerializeField] InputAction thrust;
    [SerializeField] InputAction rotation;

    [SerializeField] ParticleSystem _mainEngineParticles;
    [SerializeField] ParticleSystem _leftThrustParticles;
    [SerializeField] ParticleSystem _rightThrustParticles;

    [Header("Settings")]
    [SerializeField] private float _thrustStrength = 100f;
    [SerializeField] private float _rotationStrength = 100f;
    [SerializeField] private AudioClip _mainEngineSFX;

    private Rigidbody _rigidBody;
    private AudioSource _audioSource;

    void Start()
    {
        _rigidBody = GetComponent<Rigidbody>();
        _audioSource = GetComponent<AudioSource>();
    }

    private void OnEnable()
    {
        thrust.Enable();
        rotation.Enable();
    }


    void FixedUpdate()
    {
        ProccesThrust();
        ProccesRotatiton();

    }

    private void ProccesRotatiton()
    {
        float rotationInput = rotation.ReadValue<float>();

        if (rotationInput < 0)
        {
            RotateRight();
        }
        else if (rotationInput > 0)
        {
            RotateLeft();

        }
        else
        {
            StopRotating();
        }
    }

    private void StopRotating()
    {
        _leftThrustParticles.Stop();
        _rightThrustParticles.Stop();
    }

    private void RotateLeft()
    {
        ApplyRotation(-_rotationStrength);
        if (!_leftThrustParticles.isPlaying)
        {
            _rightThrustParticles.Stop();
            _leftThrustParticles.Play();
        }
    }

    private void RotateRight()
    {
        ApplyRotation(_rotationStrength);
        if (!_rightThrustParticles.isPlaying)
        {
            _leftThrustParticles.Stop();
            _rightThrustParticles.Play();
        }
    }

    private void ApplyRotation(float rotationThisFrame)
    {
        _rigidBody.freezeRotation = true;
        transform.Rotate(Vector3.forward * rotationThisFrame * Time.fixedDeltaTime);
        _rigidBody.freezeRotation = false;
    }

    private void ProccesThrust()
    {
        if (thrust.IsPressed())
        {
            StartThrusting();
        }
        else
        {
            StopThrusting();
        }
    }

    private void StopThrusting()
    {
        _audioSource.Stop();
        _mainEngineParticles.Stop();
    }

    private void StartThrusting()
    {
        _rigidBody.AddRelativeForce(Vector3.up * Time.fixedDeltaTime * _thrustStrength);

        if (!_audioSource.isPlaying)
        {
            _audioSource.PlayOneShot(_mainEngineSFX);
        }

        if (!_mainEngineParticles.isPlaying)
        {
            _mainEngineParticles.Play();

        }
    }
}
