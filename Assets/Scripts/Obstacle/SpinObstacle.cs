using UnityEngine;

namespace DodgeObstacle.Obstacle
{
    public class SpinObstacle : MonoBehaviour
    {
        [SerializeField] private float degreesPerSecond = 50f;

        [SerializeField] [Range(0, 1)] private float xAxisRotation;
        [SerializeField] [Range(0, 1)] private float yAxisRotation;
        [SerializeField] [Range(0, 1)] private float zAxisRotation;

        private Quaternion deltaRotation;

        private Rigidbody rigidBody;
        private Vector3 totalAxisRotation;

        private void Start()
        {
            rigidBody = GetComponent<Rigidbody>();
        }

        private void Update()
        {
            totalAxisRotation = new Vector3(xAxisRotation, yAxisRotation, zAxisRotation);
        }

        private void FixedUpdate()
        {
            Spin();
        }

        private void Spin()
        {
            deltaRotation = Quaternion.Euler(totalAxisRotation * (degreesPerSecond * Time.fixedDeltaTime));
            rigidBody.MoveRotation(rigidBody.rotation * deltaRotation);
        }
    }
}
