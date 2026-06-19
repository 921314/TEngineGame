using System.Collections.Generic;
using Fantasy;
using Fantasy.Async;
using Fantasy.Network.Interface;
using TEngine;
using Log = TEngine.Log;

namespace GameLogic
{
    public sealed class CharacterNetMgr : DataCenterModule<CharacterNetMgr>
    {
        public override void OnInit()
        {
        }

        public async FTask<uint> RequestCharacterList()
        {
            var response = (A2C_CharacterListResponse)await GameClient.Instance.Call(new C2A_CharacterListRequest());
            if (response == null)
            {
                return 1;
            }

            if (response.ErrorCode != 0)
            {
                return response.ErrorCode;
            }

            GameSessionData.Characters.Clear();
            foreach (var character in response.Characters)
            {
                GameSessionData.Characters.Add(character);
            }

            GameEvent.Get<IGameFlowUI>().OnCharacterListUpdated();
            return 0;
        }

        public async FTask<uint> CreateCharacter(string name, uint classType, uint gender)
        {
            var response = (A2C_CreateCharacterResponse)await GameClient.Instance.Call(new C2A_CreateCharacterRequest
            {
                Name = name,
                CharClass = classType,
                Gender = gender,
            });
            if (response == null)
            {
                return 1;
            }

            if (response.ErrorCode != 0)
            {
                return response.ErrorCode;
            }

            if (response.Character != null)
            {
                GameSessionData.Characters.Add(response.Character);
                GameEvent.Get<IGameFlowUI>().OnCharacterListUpdated();
            }

            return 0;
        }

        public async FTask<uint> DeleteCharacter(long characterId)
        {
            var response = (A2C_DeleteCharacterResponse)await GameClient.Instance.Call(new C2A_DeleteCharacterRequest
            {
                CharacterId = characterId,
            });
            if (response == null)
            {
                return 1;
            }

            if (response.ErrorCode != 0)
            {
                return response.ErrorCode;
            }

            for (var i = GameSessionData.Characters.Count - 1; i >= 0; i--)
            {
                if (GameSessionData.Characters[i].CharacterId == characterId)
                {
                    GameSessionData.Characters.RemoveAt(i);
                }
            }

            GameEvent.Get<IGameFlowUI>().OnCharacterListUpdated();
            return 0;
        }

        public async FTask<uint> ConnectGateAndEnterGame(CharacterInfoData character)
        {
            GameSessionData.SelectedCharacter = character;
            GameClient.Instance.Disconnect();
            var connected = await GameClient.Instance.ConnectAsync(GameSessionData.GateAddress, GameSessionData.GatePort);
            if (!connected)
            {
                return 100;
            }

            GameClient.Instance.Status = GameClientStatus.StatusGate;
            GameClient.Instance.StartHeartbeat();

            var enterResponse = (G2C_EnterGameResponse)await GameClient.Instance.Call(new C2G_EnterGameRequest
            {
                Token = GameSessionData.Token,
                CharacterId = character.CharacterId,
            });
            if (enterResponse == null)
            {
                return 101;
            }

            if (enterResponse.ErrorCode != 0)
            {
                Log.Warning($"EnterGame failed: {enterResponse.ErrorCode}");
                return enterResponse.ErrorCode;
            }

            GameClient.Instance.Status = GameClientStatus.StatusInGame;
            GameClient.Instance.SetWatchReconnect(true);
            GameEvent.Get<IGameFlowUI>().OnEnterGameSuccess();
            return 0;
        }
    }
}
