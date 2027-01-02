using UnityEngine;

public class BallSave : MonoBehaviour
{
    void OnCollisionEnter(Collision collision)
    {
        if (collision.collider.CompareTag("Glove") && AxelChallenge.Instance != null)
        {
            AxelChallenge.Instance.OnSave();
        }
    }
}