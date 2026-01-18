using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

/*
BU SCRIPT NE YAPIYOR?
---------------------
Bu kod, uzay gemisinin çarpmalarını kontrol eder:

- Dost nesneler, yakıt veya bitiş çizgisi ile çarpışmayı algılar
- Kazanma veya çarpma durumunda animasyon ve sesleri oynatır
- Level geçişini veya yeniden yüklemeyi yönetir
- Debug tuşları ile level atlama veya çarpışmaları açıp kapama
*/

public class CollisionHandler : MonoBehaviour
{
    [SerializeField] float levelLoadDelay = 2f; // Level geçişi veya yeniden yükleme gecikmesi
    [SerializeField] AudioClip _successSFX; // Başarı sesi
    [SerializeField] AudioClip _crashSFX;   // Çarpma sesi

    [SerializeField] ParticleSystem _successParticles; // Başarı partikülleri
    [SerializeField] ParticleSystem _crashParticles;   // Çarpma partikülleri

    AudioSource _audioSource;

    private bool isControllable = true; // Oyuncu kontrol edebilir mi?
    private bool isCollidable = true;   // Çarpışmalar aktif mi?

    void Start()
    {
        _audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        RespondToDebugKeys(); // Debug tuşlarına bak
    }

    private void RespondToDebugKeys()
    {
        if (Keyboard.current.lKey.wasPressedThisFrame)
        {
            LoadNextLevel(); // L tuşuna basılırsa level atla
        }
        else if (Keyboard.current.cKey.wasPressedThisFrame)
        {
            isCollidable = !isCollidable; // C tuşuna basılırsa çarpışmaları aç/kapa
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (!isControllable || !isCollidable) { return; }

        switch (collision.gameObject.tag)
        {
            case "Friendly":
                Debug.Log("Friendly"); // Dost nesneye çarptı
                break;
            case "Fuel":
                Debug.Log("fuel"); // Yakıt toplandı
                break;
            case "Finish":
                StartSuccessSequence(); // Bitirme çizgisine çarptı
                break;
            default:
                StartCrashSequence();   // Diğer her şeye çarptı
                break;
        }
    }

    private void StartSuccessSequence()
    {
        isControllable = false; // Oyuncu artık hareket edemez
        _audioSource.Stop();
        _audioSource.PlayOneShot(_successSFX); // Başarı sesi çal
        _successParticles.Play();               // Partikülleri oynat
        GetComponent<Movement>().enabled = false; // Hareketi kapat
        Invoke("LoadNextLevel", levelLoadDelay);  // Bir süre sonra sonraki level
    }

    private void StartCrashSequence()
    {
        isControllable = false;
        _audioSource.Stop();
        _audioSource.PlayOneShot(_crashSFX);    // Çarpma sesi çal
        _crashParticles.Play();                  // Partikülleri oynat
        GetComponent<Movement>().enabled = false; // Hareketi kapat
        Invoke("ReloadLevel", levelLoadDelay);    // Leveli yeniden yükle
    }

    private void LoadNextLevel()
    {
        int currentScene = SceneManager.GetActiveScene().buildIndex;
        int nextScene = currentScene + 1;
        if (nextScene == SceneManager.sceneCountInBuildSettings)
        {
            nextScene = 0; // Son levelden sonra başa dön
        }
        SceneManager.LoadScene(nextScene);
    }

    private void ReloadLevel()
    {
        int currentScene = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(currentScene); // Aynı leveli tekrar başlat
    }
}
