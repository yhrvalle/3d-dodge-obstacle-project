using UnityEngine;
using UnityEngine.InputSystem;

namespace DodgeObstacle.Player
{
    public class PlayerController : MonoBehaviour
    {
        [SerializeField] private float moveSpeed = 10f;
        private Vector3 desiredVelocity;
        private Vector2 moveInput;

        // Components
        private Rigidbody playerRigidbody;
        private Vector3 velocity;

        private void Start()
        {
            playerRigidbody = GetComponent<Rigidbody>();
        }

        private void Update()
        {
            desiredVelocity = new Vector3(moveInput.x, 0f, moveInput.y) * moveSpeed;
        }

        private void FixedUpdate()
        {
            velocity = playerRigidbody.linearVelocity;
            Run();
        }

        public void Move(InputAction.CallbackContext context)
        {
            moveInput = context.ReadValue<Vector2>();
        }

        private void Run()
        {
            velocity = desiredVelocity;
            playerRigidbody.linearVelocity = velocity;
        }
    }
}
