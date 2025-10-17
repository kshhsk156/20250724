using RPG.Combat;
using RPG.Core;
using RPG.Movement;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


namespace RPG.Controller
{
    public class PlayerController : MonoBehaviour
    {
        private Camera mainCamera;
        [SerializeField] private LayerMask movementMask;
        [SerializeField] private LayerMask enemyMask;

        
        void Awake()
        {
            mainCamera = Camera.main;
        }

        void Update()
        {
            if (InteractWithCombat()) return;
            if (InteractWithMove()) return;
        }

        bool InteractWithMove()
        {
            RaycastHit hit;
            bool hasHit = Physics.Raycast(GetMouseRay(), out hit, Mathf.Infinity, movementMask | enemyMask);

            if (hasHit)
            {
                if (Input.GetMouseButtonDown(0))
                {
                    //GetComponent<PlayerMovement>().MoveTo(hit.point);
                    GetComponent<Mover>().StartMoveAction(hit.point);
                    return true;
                }
            }
            return false;
        }

        bool InteractWithCombat()
        {
            RaycastHit[] hits = Physics.RaycastAll(GetMouseRay());

            foreach (RaycastHit hit in hits) 
            {
                CombatTarget target = hit.transform.GetComponent<CombatTarget>();

                if (target == null) continue;
                if (!GetComponent<Fighter>().CanAttack(target.gameObject)) continue;
                if (Input.GetMouseButtonDown(0)) 
                {
                    GetComponent<Fighter>().Attack(target.gameObject);
                }
                return true;
            }
            return false;
        }

        Ray GetMouseRay()
        {
            return mainCamera.ScreenPointToRay(Input.mousePosition);
        }
    }
}