using UnityEngine;

namespace DodgeObstacle.Player
{
    public class BumpScorer : MonoBehaviour
    {
        private int bumpCounter;
        private LayerMask obstacleLayer;

        private void Awake()
        {
            obstacleLayer = LayerMask.NameToLayer("Obstacle");
        }

        private void OnCollisionEnter(Collision other)
        {
            if (other.gameObject.layer != obstacleLayer || other.gameObject.CompareTag("Hitted")) return;

            bumpCounter++;
            Debug.Log("Bumped: " + bumpCounter + " times.");
        }
    }
}
