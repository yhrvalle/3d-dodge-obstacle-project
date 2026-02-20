using UnityEngine;

namespace DodgeObstacle.Obstacle
{
    public class DropObstacle : MonoBehaviour
    {
        [SerializeField] private float timeToWait = 2f;
        [SerializeField] private float forceMultiplier = 2f;
        private float gameTimer;
        private Vector3 impulseForce;
        private MeshRenderer meshRenderer;
        private Rigidbody rigidBody;

        private void Start()
        {
            meshRenderer = GetComponent<MeshRenderer>();
            meshRenderer.enabled = false;
            rigidBody = GetComponent<Rigidbody>();
            rigidBody.useGravity = false;
        }

        private void Update()
        {
            gameTimer = Time.time;
            if (gameTimer > timeToWait) DropTheObstacle();
        }

        private void OnCollisionEnter(Collision other)
        {
            enabled = false;
        }

        private void DropTheObstacle()
        {
            meshRenderer.enabled = true;
            rigidBody.useGravity = true;
            impulseForce = Vector3.down * forceMultiplier;
            rigidBody.AddForce(impulseForce, ForceMode.Impulse);
        }
    }
}
