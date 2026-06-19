using UnityEngine;
using TMPro;

public class Speedometer : MonoBehaviour
{
    public Rigidbody car;
    public TextMeshProUGUI text;

    void Update()
    {
        float speed = car.linearVelocity.magnitude * 3.6f;
        text.text = ((int)speed) + " km/h";
    }
}