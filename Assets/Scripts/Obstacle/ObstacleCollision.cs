using UnityEngine;

namespace DodgeObstacle.Obstacle
{
    public class ObstacleCollision : MonoBehaviour
    {
        private MeshRenderer meshRenderer;
        private LayerMask playerLayer;

        private void Start()
        {
            meshRenderer = GetComponent<MeshRenderer>();
            playerLayer = LayerMask.NameToLayer("Player");
        }

        private void OnCollisionEnter(Collision other)
        {
            if (other.gameObject.layer != playerLayer) return;
            gameObject.tag = "Hitted";
            meshRenderer.material.color = Color.rebeccaPurple;
        }
    }
}
