using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace RPG.Controller
{
    public class PatrolPoint : MonoBehaviour
    {
        public Color lineColor = Color.white;
        public List<Transform> NodeList;

        private void OnDrawGizmos()
        {
            //    Gizmos.color = lineColor;
            //    NodeList = new List<Transform>();
            //    Transform[] PathTr = GetComponentsInChildren<Transform>();
            //    foreach (Transform tr in PathTr) 
            //    {
            //        if (tr == this.transform) continue; //자기 자신은 제외
            //        NodeList.Add(tr);
            //    }
            //    for (int i = 0; i < NodeList.Count; i++) 
            //    {
            //        Vector3 currentNode = NodeList[i].position;
            //        Vector3 prevNode = Vector3.zero;
            //        if(i > 0)
            //            prevNode = NodeList[i-1].position;
            //        else if(i == 0 && NodeList.Count > 1)
            //            prevNode = NodeList[NodeList.Count-1].position;

            //        Gizmos.DrawLine(prevNode, currentNode);
            //        Gizmos.DrawSphere(currentNode, 0.1f);
            //}
            for (int i = 0; i < transform.childCount; i++) 
            {
                Gizmos.DrawSphere(transform.GetChild(i).position, 1);
                int j = GetNextIndex(i);
                Gizmos.DrawSphere(GetWayPoint(i), 1);
                Gizmos.DrawLine(GetWayPoint(i), GetWayPoint(j));
            }
        }
        public int GetNextIndex(int i)
        {
            if(i + 1 == transform.childCount)
            {
                return 0;
            }
            return i + 1;
        }
        public Vector3 GetWayPoint(int i)
        {
            return transform.GetChild(i).position;
        }
    }
}