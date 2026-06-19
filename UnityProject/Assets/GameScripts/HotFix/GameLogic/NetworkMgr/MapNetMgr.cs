using Fantasy;
using Fantasy.Network.Interface;
using Log = TEngine.Log;

namespace GameLogic
{
    public sealed class MapNetMgr : DataCenterModule<MapNetMgr>
    {
        public override void OnInit()
        {
            var client = GameClient.Instance;
            client.RegisterMsgHandler(OuterOpcode.G2C_MapInfo, OnMapInfo);
            client.RegisterMsgHandler(OuterOpcode.G2C_UserInfo, OnUserInfo);
            client.RegisterMsgHandler(OuterOpcode.G2C_ObjectAppear, OnObjectAppear);
            client.RegisterMsgHandler(OuterOpcode.G2C_ObjectRemove, OnObjectRemove);
            client.RegisterMsgHandler(OuterOpcode.G2C_ObjectWalk, OnObjectWalk);
            client.RegisterMsgHandler(OuterOpcode.G2C_ObjectRun, OnObjectRun);
            client.RegisterMsgHandler(OuterOpcode.G2C_ObjectTurn, OnObjectTurn);
            client.RegisterMsgHandler(OuterOpcode.G2C_ObjectAttack, OnObjectAttack);
            client.RegisterMsgHandler(OuterOpcode.G2C_ObjectStruck, OnObjectStruck);
            client.RegisterMsgHandler(OuterOpcode.G2C_ObjectDied, OnObjectDied);
            client.RegisterMsgHandler(OuterOpcode.G2C_InventoryRefresh, OnInventoryRefresh);
            client.RegisterMsgHandler(OuterOpcode.G2C_Chat, OnChat);
        }

        public void SendWalk(byte direction) => SendMove(new C2M_Walk { Direction = direction });
        public void SendRun(byte direction) => SendMove(new C2M_Run { Direction = direction });
        public void SendTurn(byte direction) => SendMove(new C2M_Turn { Direction = direction });
        public void SendAttack(byte direction, uint spellId = 0)
            => SendMove(new C2M_Attack { Direction = direction, SpellId = spellId });

        private void SendMove<T>(T message) where T : IMessage
        {
            if (GameClient.Instance.Status != GameClientStatus.StatusInGame)
            {
                return;
            }

            GameClient.Instance.Send(message);
        }

        private void OnMapInfo(IMessage obj)
        {
            if (obj is not G2C_MapInfo msg)
            {
                return;
            }

            GameSessionData.CurrentMap = msg;
            MapWorldView.Instance?.BuildMap(msg);
        }

        private void OnUserInfo(IMessage obj)
        {
            if (obj is not G2C_UserInfo msg || msg.Self == null)
            {
                return;
            }

            GameSessionData.SelfObject = msg.Self;
            GameSessionData.SceneObjects[msg.Self.ObjectId] = msg.Self;
            MapWorldView.Instance?.SyncSelf(msg.Self);
        }

        private void OnObjectAppear(IMessage obj)
        {
            if (obj is not G2C_ObjectAppear msg || msg.ObjectData == null)
            {
                return;
            }

            GameSessionData.SceneObjects[msg.ObjectData.ObjectId] = msg.ObjectData;
            MapWorldView.Instance?.SpawnOrUpdate(msg.ObjectData);
        }

        private void OnObjectRemove(IMessage obj)
        {
            if (obj is not G2C_ObjectRemove msg)
            {
                return;
            }

            GameSessionData.SceneObjects.Remove(msg.ObjectId);
            MapWorldView.Instance?.RemoveObject(msg.ObjectId);
        }

        private void OnObjectWalk(IMessage obj)
        {
            if (obj is not G2C_ObjectWalk msg)
            {
                return;
            }

            MapWorldView.Instance?.MoveObject(msg.ObjectId, msg.PosX, msg.PosY, msg.Direction);
        }

        private void OnObjectRun(IMessage obj)
        {
            if (obj is not G2C_ObjectRun msg)
            {
                return;
            }

            MapWorldView.Instance?.MoveObject(msg.ObjectId, msg.PosX, msg.PosY, msg.Direction);
        }

        private void OnObjectTurn(IMessage obj)
        {
            if (obj is not G2C_ObjectTurn msg)
            {
                return;
            }

            MapWorldView.Instance?.MoveObject(msg.ObjectId, msg.PosX, msg.PosY, msg.Direction);
        }

        private void OnObjectAttack(IMessage obj)
        {
            if (obj is not G2C_ObjectAttack msg)
            {
                return;
            }

            MapWorldView.Instance?.PlayAttack(msg.ObjectId, msg.Direction);
            ActorViewController.Instance.SetState(msg.ObjectId, 2);
        }

        private void OnObjectStruck(IMessage obj)
        {
            if (obj is not G2C_ObjectStruck msg)
            {
                return;
            }

            MapWorldView.Instance?.UpdateHp(msg.ObjectId, msg.Hp);
        }

        private void OnObjectDied(IMessage obj)
        {
            if (obj is not G2C_ObjectDied msg)
            {
                return;
            }

            MapWorldView.Instance?.PlayDied(msg.ObjectId);
        }

        private void OnInventoryRefresh(IMessage obj)
        {
            if (obj is not G2C_InventoryRefresh msg)
            {
                return;
            }

            Log.Info($"背包刷新，物品数量: {msg.Items.Count}");
        }

        private void OnChat(IMessage obj)
        {
            if (obj is not G2C_Chat msg)
            {
                return;
            }

            Log.Info($"[{msg.Name}] {msg.Message}");
        }
    }
}
