using UnityEngine;

public class BallSave : MonoBehaviour
{
    void OnCollisionEnter(Collision collision)
    {
        if (collision.collider.CompareTag("Glove") && AxelChallenge.Instance != null)
        {
            GetComponent<BallFlight>().Acceleration = Physics.gravity;   // la balle retombe
            AxelChallenge.Instance.OnSave();
        }
    }
}