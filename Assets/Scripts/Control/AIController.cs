using RPG.Combat;
using RPG.Core;
using RPG.Movement;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

namespace RPG.Controller
{
    public class AIController : MonoBehaviour
    {
        [SerializeField] float chaseDistance = 5f;
        [SerializeField] float suspicionTime = 3f;
        [SerializeField] PatrolPoint patrolPoint;
        [SerializeField] float wayPoinTolerance = 1f;
        [SerializeField] float wayPointDwellTime = 3f;

        Fighter fighter;
        Health health;
        GameObject player;
        Mover mover;

        Vector3 quardPosition;
        float timeSinceLastSawPlayer = Mathf.Infinity;
        float timeSinceArrivedAtWaypoint = Mathf.Infinity;
        int currentWaypointIndex = 0;
        //public List<Transform> nodeList = new List<Transform> ();
        //public int idx;

        void Start()
        {
            fighter = GetComponent<Fighter>();
            mover = GetComponent<Mover>();
            health = GetComponent<Health>();
            player = GameObject.FindWithTag("Player");


            //AI의 초기 위치를 경비 위치로 저장
            quardPosition = transform.position;

            #region 창민이형 코드
            //GameObject nodeObj = GameObject.Find("PatrolPoints");
            //if (nodeObj != null) 
            //{
            //    nodeObj.GetComponentsInChildren<Transform>(nodeList);
            //    nodeList.RemoveAt(0);
            //}


            //idx = Random.Range(0, nodeList.Count);
            //PatrolMove();
            #endregion
        }

        void Update()
        {
            if (health.IsDead()) return;

            if (InAttackRangeOfPlayer() && fighter.CanAttack(player))
            {
                AttackBehavior();
            }
            else if (timeSinceLastSawPlayer < suspicionTime) 
            {
                SuspicionBehavior();
            }
            else
            {
                PatrolBehavior();
            }

            UpdateTimers();



            //if (InAttackRangeOfPlayer() && fighter.CanAttack(player))
            //{
            //    print($"{gameObject.name} Should Chase");
            //    fighter.Attack(player);
            //}
            //else
            //{
            //    print($"{gameObject.name} Should Stop Chase");
            //    fighter.Cancel();
            //    Patrol();
            //    //플레이어가 멀어지면 원래 위치로 돌아감
            //}
            
            
        }


        private void UpdateTimers()
        {
            timeSinceLastSawPlayer += Time.deltaTime;
            timeSinceArrivedAtWaypoint += Time.deltaTime;
        }

        private void PatrolBehavior()
        {
            Vector3 nextPosition = quardPosition;

            if (patrolPoint != null) 
            {
                if (AtWaypoint())
                {
                    timeSinceArrivedAtWaypoint = 0;
                    CycleWaypoint();
                }
                nextPosition =GetcurrentWaypoint();
                mover.MoveTo(nextPosition, 5f);
            }

        }

        private Vector3 GetcurrentWaypoint()
        {
            return patrolPoint.GetWayPoint(currentWaypointIndex);
        }

        private void CycleWaypoint()
        {
            currentWaypointIndex = patrolPoint.GetNextIndex(currentWaypointIndex);
        }
        private bool AtWaypoint()
        {
            float distanceToWaypoint = Vector3.Distance(transform.position, GetcurrentWaypoint());
            return distanceToWaypoint < wayPoinTolerance;
        }
        private void SuspicionBehavior()
        {
            GetComponent<ActionScheduler>().CancelCurrentAction();
        }
        private void AttackBehavior()
        {
            timeSinceLastSawPlayer = 0;
            fighter.Attack(player);
        }
        private bool InAttackRangeOfPlayer() 
        {
            float distanceToPlayer = Vector3.Distance(transform.position,player.transform.position);
            return distanceToPlayer < chaseDistance;
        }
        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.blue;
            Gizmos.DrawWireSphere(transform.position, chaseDistance);
        }

        //bool InAttackRangeOfPlayer()
        //{
        //    float distanceToPlayer = Vector3.Distance(transform.position, player.transform.position);

        //    return distanceToPlayer < chaseDistance;
        //}

        //public void PatrolMove()
        //{
        //    mover.MoveTo(nodeList[idx].position, 5f);
        //}
        //public void Patrol()
        //{
        //    print("2");
        //    if (Vector3.Distance(transform.position, nodeList[idx].position) < 3f)
        //    {
        //        print("3");
        //        idx = Random.Range(0, nodeList.Count);
        //        PatrolMove();
        //    }
        //}
    }
}