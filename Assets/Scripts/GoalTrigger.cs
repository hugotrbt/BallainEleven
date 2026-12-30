using UnityEngine;

public class GoalTrigger : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Ball") && AxelChallenge.Instance != null)
        {
            AxelChallenge.Instance.OnGoal();
        }
    }
}