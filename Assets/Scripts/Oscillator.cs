using UnityEngine;

/*
BU SCRIPT NE YAPIYOR?
---------------------
Bu kod, bir nesneyi sürekli ileri geri hareket ettirir.

- Başlangıç noktasından bir hedef noktaya gider
- Sonra geri döner
- Sürekli ping pong gibi gidip gelir
*/

public class Oscillator : MonoBehaviour
{
    [SerializeField] Vector3 movementVector; // Nesnenin ne kadar ve hangi yönde hareket edeceği
    [SerializeField] float speed;            // Hareket hızı

    Vector3 startPosition; // Başlangıç noktası
    Vector3 endPosition;   // Hedef nokta
    float movementFactor;  // Ne kadar ilerlediğini gösterir (0-1 arası)

    void Start()
    {
        startPosition = transform.position;       // Başlangıç noktasını kaydet
        endPosition = startPosition + movementVector; // Hedef noktayı hesapla
    }

    void Update()
    {
        // PingPong ile 0-1 arasında gidip gelir
        movementFactor = Mathf.PingPong(Time.time * speed, 1f);

        // Başlangıç ve bitiş noktaları arasında lineer hareket
        transform.position = Vector3.Lerp(startPosition, endPosition, movementFactor);
    }
}
