using UnityEngine;
using UnityEngine.EventSystems;

namespace GameLogic
{
    /// <summary>
    /// 触控摇杆输入（三端适配占位）。
    /// </summary>
    public sealed class TouchInputController : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        private Vector2 m_startPos;
        private bool m_active;

        public void OnPointerDown(PointerEventData eventData)
        {
            m_startPos = eventData.position;
            m_active = true;
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (!m_active || GameClient.Instance.Status != GameClientStatus.StatusInGame)
            {
                return;
            }

            var delta = eventData.position - m_startPos;
            if (delta.magnitude < 40f)
            {
                return;
            }

            byte direction = delta.x switch
            {
                > 30f when delta.y > 30f => 3,
                > 30f when delta.y < -30f => 1,
                > 30f => 2,
                < -30f when delta.y > 30f => 5,
                < -30f when delta.y < -30f => 7,
                < -30f => 6,
                _ => delta.y > 0 ? (byte)4 : (byte)0,
            };

            MapNetMgr.Instance.SendWalk(direction);
            m_startPos = eventData.position;
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            m_active = false;
        }
    }
}
