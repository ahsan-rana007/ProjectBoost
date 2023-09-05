using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AutoMovement : MonoBehaviour
{
    Vector3 initialPosition;
    [SerializeField]Vector3 finalPosition;
    [SerializeField] [Range(0,1)] float movementFactor;
    float period = 2f;

    void Start()
    {
        initialPosition = transform.position;
    }

    void Update()
    {
        const float radCircle = Mathf.PI *2;
        float cycles = Time.time/period;

        float rawSineWave = Mathf.Sin(cycles*radCircle);

        movementFactor = (rawSineWave +1f)/2;

        Vector3 offset = finalPosition*movementFactor;
        transform.position = initialPosition + offset;

    }
}
