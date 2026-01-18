using System;
using UnityEngine;
using UnityEngine.InputSystem;

/*
BU SCRIPT NE YAPIYOR?
---------------------
Bu kod bir uzay gemisinin hareketini kontrol eder:

- Yukarı basınca ileri doğru gider (thrust)
- Sol-sağ input ile döner (rotation)
- Motor partikülleri ve sesleri oynatır
*/

public class Movement : MonoBehaviour
{
    [Header("Inputs")]
    [SerializeField] InputAction thrust;    // Yukarı hareket inputu
    [SerializeField] InputAction rotation;  // Sol/Sağ dönüş inputu

    [SerializeField] ParticleSystem _mainEngineParticles; // Ana motor partikülleri
    [SerializeField] ParticleSystem _leftThrustParticles; // Sol yan motor partikülleri
    [SerializeField] ParticleSystem _rightThrustParticles; // Sağ yan motor partikülleri

    [Header("Settings")]
    [SerializeField] private float _thrustStrength = 100f; // İleri hız
    [SerializeField] private float _rotationStrength = 100f; // Dönüş hızı
    [SerializeField] private AudioClip _mainEngineSFX; // Motor sesi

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
        ProccesThrust();     // Yukarı basınca hareket et
        ProccesRotatiton();  // Sol-sağ input ile dön
    }

    // Dönüşleri kontrol eder
    private void ProccesRotatiton()
    {
        float rotationInput = rotation.ReadValue<float>();

        if (rotationInput < 0)
        {
            RotateRight(); // Sağ dönüş
        }
        else if (rotationInput > 0)
        {
            RotateLeft();  // Sol dönüş
        }
        else
        {
            StopRotating(); // Dönmüyorsa partikülleri durdur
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
        _rigidBody.freezeRotation = true; // Fizik motorunu geçici kapat
        transform.Rotate(Vector3.forward * rotationThisFrame * Time.fixedDeltaTime); // Dön
        _rigidBody.freezeRotation = false; // Tekrar aç
    }

    // İleri hareket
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
