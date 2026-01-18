using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class CollisionHandler : MonoBehaviour
{
    [SerializeField] float levelLoadDelay = 2f;
    [SerializeField] AudioClip _successSFX;
    [SerializeField] AudioClip _crashSFX;


    [SerializeField] ParticleSystem _successParticles;
    [SerializeField] ParticleSystem _crashParticles;

    AudioSource _audioSource;

    private bool isControllable = true;
    private bool isCollidable = true;

    void Start()
    {
        _audioSource = GetComponent<AudioSource>();
    }
    void Update()
    {
        RespondToDebugKeys();
    }

    private void RespondToDebugKeys()
    {
        if (Keyboard.current.lKey.wasPressedThisFrame)
        {
            LoadNextLevel();
        }
        else if (Keyboard.current.cKey.wasPressedThisFrame)
        {
            isCollidable = !isCollidable;
        }
    }

    private void OnCollisionEnter(Collision collision)

    {
        if (!isControllable || !isCollidable) { return; }

        switch (collision.gameObject.tag)
        {
            case "Friendly":
                Debug.Log("Friendly");
                break;
            case "Fuel":
                Debug.Log("fuel");
                break;
            case "Finish":
                StartSuccessSequence();

                break;
            default:
                StartCrashSequence();

                break;
        }

    }

    private void StartSuccessSequence()
    {
        isControllable = false;
        _audioSource.Stop();
        _audioSource.PlayOneShot(_successSFX);
        _successParticles.Play();
        GetComponent<Movement>().enabled = false;
        Invoke("LoadNextLevel", levelLoadDelay);

    }

    private void StartCrashSequence()
    {
        isControllable = false;
        _audioSource.Stop();
        _audioSource.PlayOneShot(_crashSFX);
        _crashParticles.Play();
        GetComponent<Movement>().enabled = false;
        Invoke("ReloadLevel", levelLoadDelay);
    }

    private void LoadNextLevel()
    {
        int currentScene = SceneManager.GetActiveScene().buildIndex;
        int nextScene = currentScene + 1;
        if (nextScene == SceneManager.sceneCountInBuildSettings)
        {
            nextScene = 0;
        }
        SceneManager.LoadScene(nextScene);
    }

    private void ReloadLevel()
    {
        int currentScene = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(currentScene);
    }

}