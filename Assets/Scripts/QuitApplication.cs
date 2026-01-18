using UnityEngine;
using UnityEngine.InputSystem;

/*
BU SCRIPT NE YAPIYOR?
---------------------
Bu kod, oyunu ESC tuşuna basınca kapatır.
- Eğer ESC tuşuna basılırsa:
    - Konsola "Quiting" yazar
    - Oyunu kapatır
*/

public class QuitApplication : MonoBehaviour
{
    void Update()
    {
        // Her frame ESC tuşuna basılı mı diye kontrol ediyoruz
        if (Keyboard.current.escapeKey.isPressed)
        {
            Debug.Log("Quiting"); // Konsola yazdır
            Application.Quit();   // Oyunu kapat
        }
    }
}
