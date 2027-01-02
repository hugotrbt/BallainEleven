using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class BallFlight : MonoBehaviour
{
    public Vector3 Acceleration { get; set; }

    private Rigidbody body;

    void Awake()
    {
        body = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        body.AddForce(Acceleration, ForceMode.Acceleration);
    }
}