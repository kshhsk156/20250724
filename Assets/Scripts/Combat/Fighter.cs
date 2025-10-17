using RPG.Core;
using RPG.Movement;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace RPG.Combat
{
    public class Fighter : MonoBehaviour, IAction
    {
        [SerializeField] float weaponRange = 2f; // 2정도에서 멈추어서 공격
        [SerializeField] float timeBetweenAttacks = 1f; // 공격사이의 시간 간격
        [SerializeField] float timeSinceLastAttack;
        [SerializeField] float rotationSpeed = 10f; //회전 속도
        [SerializeField] float weaponDamage = 5f; //무기 데미지
        //Transform target;
        Health target; //공격 대상
        Mover mover; 
        Animator animator;
        ActionScheduler actionScheduler;

        private readonly int hashStopAttack = Animator.StringToHash("stopAttack");
        private readonly int hashAttack = Animator.StringToHash("Attack");

        public void Start()
        {
            animator = GetComponent<Animator>();
            mover = GetComponent<Mover>();
            actionScheduler = GetComponent<ActionScheduler>(); 
        }
        public void Update()
        {
            timeSinceLastAttack += Time.deltaTime; //매 프레임마다 시간 경과 업데이트
            if (target == null) return;
            if (target.IsDead()) return;
            if (!GetInRange())
            {
                mover.MoveTo(target.transform.position, 10);
            }
            else
            {
                mover.Stop();
                AttackBehaviour();
            }

        }
        //Animation Event
        public void Hit()
        {
            if (target == null) return;
            target.TakeDamage(weaponDamage);

        }
        private void AttackBehaviour()
        { 
            //공격 범위 안에 있다면 항상 타겟을 바라보도록 수정
            transform.LookAt(target.transform);
            //부드러운 회전을 원하면 아래 코드를 사용
            transform.rotation = Quaternion.Slerp(transform.rotation,
                Quaternion.LookRotation(target.transform.position - transform.position), Time.deltaTime * rotationSpeed);

            if(timeSinceLastAttack > timeBetweenAttacks)
            {
                Debug.Log("sgagsa");
                //공격애니메이션을 실행하고 시간을 초기화합니다.
                //데미지를 주는 코드는 여기서 삭제합니다.
                TriggerAttack();
                timeSinceLastAttack = 0;
                //animator.SetTrigger(hashAttack);
                //공격 대상에서 헬스 컴포넌트를 찾습니다.

                if (target == null) return;
                #region 애니메이션 이벤트로 데미지 주는 것이 아닌 로직
                //    Health healthComponent = target.GetComponent<Health>();

                //    if ((healthComponent != null))
                //    {
                //        healthComponent.TakeDamage(weaponDamage);
                //    }
                #endregion
            }

        }
        private void TriggerAttack()
        {
            animator.ResetTrigger(hashStopAttack);
            animator.SetTrigger(hashAttack);
        }
        bool GetInRange()
        {
            return Vector3.Distance(transform.position, target.transform.position) < weaponRange;
        }
        public void Attack(GameObject combatTarget)
        {
            print("Attacking");
            actionScheduler.StartAction(this);
            target = combatTarget.GetComponent<Health>();
        }

        public void StopAttack()
        {
            //공격을 멈추고 기본 자세로 돌아가기 위해 애니메이션 트리거 설정
            GetComponent<Animator>().ResetTrigger(hashAttack);
            GetComponent<Animator>().SetTrigger(hashStopAttack);
        }
        public bool CanAttack(GameObject combatTarget)
        {
            if(combatTarget == null) return false; //컴뱃타겟이 null이면 공격할 수 없음
            Health targetToTest = combatTarget.GetComponent<Health>();
            return targetToTest != null && !targetToTest.IsDead();
        }

        public void Cancel()
        {
            Debug.Log("취소");
            target = null; //공격 행동을 취소
            StopAttack();

        }
    }
}