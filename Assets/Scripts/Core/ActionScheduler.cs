using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace RPG.Core
{
    public class ActionScheduler : MonoBehaviour
    {
        IAction currentAction;
        public void StartAction(IAction action)
        {
            if (currentAction == action) return; // 현재 액션과 동일한 액션이면 아무 작업도 하지 않음
            if (currentAction != null)
            {
                print($"Cancleling action {currentAction}"); //현재 액션이 있다면 취소 메시지 출력
                currentAction.Cancel(); // 현재 액션이 있다면 취소

            }
            currentAction = action; //새로운 액션으로 현재 액션을 설정
        }

    
        public void CancelCurrentAction()
        {
            StartAction(null);
        }
    }
}
