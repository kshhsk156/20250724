using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace RPG.Combat 
{
    public class Health : MonoBehaviour
    {
        [SerializeField]
        float healthPoints = 100f;
        bool isdead = false;

        private readonly int hashDie = Animator.StringToHash("Die");
        public bool IsDead()
        {
            return isdead;
        }

        public void TakeDamage(float damage)
        {
            healthPoints = Mathf.Max(healthPoints - damage,0);

            if(healthPoints == 0)
            {
                Die();
            }
        }

        private void Die()
        {
            if(isdead) return;
            isdead = true;
            GetComponent<Animator>().SetTrigger(hashDie);

            if (gameObject.CompareTag("Enemy"))
            {
                if (GameManager.Instance != null)
                {
                    GameManager.Instance.AddKillCount();
                    Debug.Log("Total kill: " + GameManager.Instance.enemyKillCount);
                }
            }
        }
        
    }
}
