using UnityEngine;

namespace GameLogic
{
    /// <summary>
    /// PC 键盘移动输入（WASD + 空格攻击）。
    /// </summary>
    public sealed class MapInputController : MonoBehaviour
    {
        private float m_lastMoveTime;

        private void Update()
        {
            if (GameClient.Instance.Status != GameClientStatus.StatusInGame)
            {
                return;
            }

            var now = Time.unscaledTime;
            if (now - m_lastMoveTime < 0.15f)
            {
                if (!Input.GetKeyDown(KeyCode.Space))
                {
                    return;
                }
            }

            byte direction;
            var isRun = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
            if (Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow))
            {
                direction = 0;
            }
            else if (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow))
            {
                direction = 2;
            }
            else if (Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.DownArrow))
            {
                direction = 4;
            }
            else if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow))
            {
                direction = 6;
            }
            else if (Input.GetKeyDown(KeyCode.Space))
            {
                var self = GameSessionData.SelfObject;
                MapNetMgr.Instance.SendAttack((byte)(self?.Direction ?? 0));
                return;
            }
            else
            {
                return;
            }

            m_lastMoveTime = now;
            if (isRun)
            {
                MapNetMgr.Instance.SendRun(direction);
            }
            else
            {
                MapNetMgr.Instance.SendWalk(direction);
            }
        }
    }
}
