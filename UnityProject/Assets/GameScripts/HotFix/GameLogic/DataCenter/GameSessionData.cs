using System.Collections.Generic;
using Fantasy;

namespace GameLogic
{
    /// <summary>
    /// 当前登录会话数据（Auth / Gate / 角色 / 地图）。
    /// </summary>
    public static class GameSessionData
    {
        public static string Token = string.Empty;
        public static long AccountId;
        public static string GateAddress = "127.0.0.1";
        public static int GatePort = 20051;
        public static readonly List<CharacterInfoData> Characters = new();
        public static CharacterInfoData? SelectedCharacter;
        public static MapObjectData? SelfObject;
        public static G2C_MapInfo? CurrentMap;
        public static readonly Dictionary<uint, MapObjectData> SceneObjects = new();

        public static void Clear()
        {
            Token = string.Empty;
            AccountId = 0;
            Characters.Clear();
            SelectedCharacter = null;
            SelfObject = null;
            CurrentMap = null;
            SceneObjects.Clear();
        }
    }
}
