using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace RPG.Core
{
    public interface IAction
    {
        void Cancel(); // 액션을 취소하는 메서드
                       // 이동하다가 Enemy를 클릭하면 이동을 취소하고 전투로 전환하는 기능을 구현
                       // 땅을 클릭하면 이동을 취소하고 이동으로 전환하는 기능을 구현
                       // 땅을 클릭 했는데 Enemy를 클릭하면 이동을 취소하고 전투로 전환하는 기능을 구현



    }
}