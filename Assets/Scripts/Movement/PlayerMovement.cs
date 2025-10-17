using System.Collections;
using System.Collections.Generic;
using RPG.Core;
using UnityEngine;
using UnityEngine.AI;
using RPG.Combat;
namespace RPG.Movement
{



    public class Mover : MonoBehaviour, IAction
    {
        private readonly int hashMove = Animator.StringToHash("Move");



        private enum PlayerState
        {
            Idle, Move, Target, Attack, Die
        }
        private PlayerState state = PlayerState.Idle;
        private Animator animator;
        private NavMeshAgent agent;
        ActionScheduler action;

        public float moveSpeed = 5f;

        Ray ray;
        RaycastHit hit;

        private float clickTime = 0.5f;

        Fighter fighter;




        void Start()
        {
            fighter = GetComponent<Fighter>();
            animator = GetComponent<Animator>();
            agent = GetComponent<NavMeshAgent>();
            action = GetComponent<ActionScheduler>();
        }

        void Update()
        {

            UpdateAnimator();
        }

        public void StartMoveAction(Vector3 destination)
        {
            action.StartAction(this);
            MoveTo(destination, moveSpeed);
        }

        public void MoveTo(Vector3 destination, float speed)
        {
            // 이동 명령을 내립니다. NavMeshAgent가 목적지까지의 이동을 자동으로 처리합니다.
            agent.speed = speed;
            agent.destination = destination;
            agent.isStopped = false;
        }
        public void Stop()
        {
            agent.isStopped = true;
        }
        #region 이건 기본기
        //private void Attack()
        //{
        //    if (Input.GetButtonDown("Fire2"))
        //    {

        //        if (Physics.Raycast(ray, out hit, 100f, 1 << 7))
        //        {
        //            agent.speed = 5f;
        //            agent.destination = hit.point;
        //            agent.isStopped = false;
        //            state = PlayerState.Target;
        //        }
        //    }
        //    else if (state == PlayerState.Target)
        //    {
        //        if (agent.remainingDistance <= 2f)
        //        {

        //            agent.speed = 0f;
        //            agent.isStopped = false;

        //            Vector3 lookRo = (hit.point - transform.position).normalized;
        //            lookRo.y = 0;

        //            if (lookRo != Vector3.zero)
        //            {
        //                Quaternion targetRo = Quaternion.LookRotation(lookRo);
        //                transform.rotation = Quaternion.Slerp(transform.rotation, targetRo, 1f);
        //            }


        //            state = PlayerState.Attack;
        //        }
        //    }

        //    if (state == PlayerState.Attack)
        //    {
        //        animator.SetTrigger(hashAttack);
        //    }
        //    else
        //    {
        //        animator.ResetTrigger(hashAttack);
        //    }
        //}

        //private void Move()
        //{
        //    clickTime += Time.deltaTime;

        //    if (Input.GetButtonDown("Fire1"))
        //    {
        //        agent.speed = (clickTime > 0.5) ? 2f : 5f;

        //        clickTime = 0f;

        //        if (Physics.Raycast(ray, out hit, 100f, 1 << 6))
        //        {
        //            agent.destination = hit.point;
        //            agent.isStopped = false;
        //            state = PlayerState.Move;

        //        }

        //    }
        //    else
        //    {
        //        if (agent.remainingDistance < 0.5f)
        //        {
        //            agent.speed = 0f;
        //            agent.isStopped = false;
        //        }
        //    }

        //}

        //private void RaySetting()
        //{
        //    ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        //    Debug.DrawRay(ray.origin, ray.direction * 100f, Color.red);
        //}
        #endregion
        void UpdateAnimator()
        {
            Vector3 velocity = agent.velocity;
            Vector3 localVelocity = transform.InverseTransformDirection(velocity);
            float speed = localVelocity.z;
            animator.SetFloat(hashMove, speed);
        }

        public void Cancel()
        {
            fighter.Cancel();
        }
    }
}