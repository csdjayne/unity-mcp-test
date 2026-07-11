using UnityEngine;

public class GoalTrigger : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        PlatformerPlayer player = other.GetComponent<PlatformerPlayer>();
        if (player != null)
        {
            player.ReachGoal();
        }
    }
}
