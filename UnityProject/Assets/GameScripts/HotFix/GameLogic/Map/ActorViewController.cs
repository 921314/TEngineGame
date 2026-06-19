using System;
using System.Collections.Generic;

namespace GameLogic
{
    public sealed class ActorViewState
    {
        public uint ObjectId;
        public byte State;
        public long LastChangeTime;
    }

    /// <summary>
    /// Actor 表现状态机骨架（走/跑/攻/受击/死亡）。
    /// </summary>
    public sealed class ActorViewController : DataCenterModule<ActorViewController>
    {
        private readonly Dictionary<uint, ActorViewState> m_states = new();

        public void SetState(uint objectId, byte state)
        {
            m_states[objectId] = new ActorViewState
            {
                ObjectId = objectId,
                State = state,
                LastChangeTime = DateTime.UtcNow.Ticks,
            };
        }

        public byte GetState(uint objectId)
            => m_states.TryGetValue(objectId, out var state) ? state.State : (byte)0;

        public override void OnRoleLogout()
        {
            m_states.Clear();
        }
    }
}
