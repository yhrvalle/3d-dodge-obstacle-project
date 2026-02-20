using UnityEngine;

namespace DodgeObstacle.Obstacle
{
    public class TargetingObstacle : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private float speed;

        private Vector3 desiredDirection;
        private Rigidbody rigidBody;

        private void Awake()
        {
            gameObject.SetActive(false);
        }

        private void Start()
        {
            rigidBody = GetComponent<Rigidbody>();
            desiredDirection = target.position - transform.position;
        }

        private void FixedUpdate()
        {
            FollowTarget();
        }

        private void OnCollisionEnter(Collision other)
        {
            Destroy(gameObject);
        }

        private void FollowTarget()
        {
            rigidBody.AddForce(desiredDirection.normalized * (speed * Time.fixedDeltaTime), ForceMode.Impulse);
        }
    }
}
