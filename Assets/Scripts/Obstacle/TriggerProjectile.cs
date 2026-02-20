using UnityEngine;

namespace DodgeObstacle.Obstacle
{
    public class TriggerProjectile : MonoBehaviour
    {
        [SerializeField] private GameObject[] projectiles;

        private void OnTriggerEnter(Collider other)
        {
            foreach (GameObject projectile in projectiles)
            {
                projectile.SetActive(true);
            }
        }
    }
}
