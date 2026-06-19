using System.Runtime.CompilerServices;
using Fantasy;
using Fantasy.Async;
using Fantasy.Network;
using System.Collections.Generic;
#pragma warning disable CS8618
namespace Fantasy
{
   public static class NetworkProtocolHelper
   {
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static async FTask<A2C_CharacterListResponse> C2A_CharacterListRequest(this Session session, C2A_CharacterListRequest C2A_CharacterListRequest_request)
		{
			return (A2C_CharacterListResponse)await session.Call(C2A_CharacterListRequest_request);
		}
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static async FTask<A2C_CharacterListResponse> C2A_CharacterListRequest(this Session session)
		{
			using var C2A_CharacterListRequest_request = Fantasy.C2A_CharacterListRequest.Create();
			return (A2C_CharacterListResponse)await session.Call(C2A_CharacterListRequest_request);
		}
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static async FTask<A2C_CreateCharacterResponse> C2A_CreateCharacterRequest(this Session session, C2A_CreateCharacterRequest C2A_CreateCharacterRequest_request)
		{
			return (A2C_CreateCharacterResponse)await session.Call(C2A_CreateCharacterRequest_request);
		}
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static async FTask<A2C_CreateCharacterResponse> C2A_CreateCharacterRequest(this Session session, string name, uint charClass, uint gender)
		{
			using var C2A_CreateCharacterRequest_request = Fantasy.C2A_CreateCharacterRequest.Create();
			C2A_CreateCharacterRequest_request.Name = name;
			C2A_CreateCharacterRequest_request.CharClass = charClass;
			C2A_CreateCharacterRequest_request.Gender = gender;
			return (A2C_CreateCharacterResponse)await session.Call(C2A_CreateCharacterRequest_request);
		}
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static async FTask<A2C_DeleteCharacterResponse> C2A_DeleteCharacterRequest(this Session session, C2A_DeleteCharacterRequest C2A_DeleteCharacterRequest_request)
		{
			return (A2C_DeleteCharacterResponse)await session.Call(C2A_DeleteCharacterRequest_request);
		}
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static async FTask<A2C_DeleteCharacterResponse> C2A_DeleteCharacterRequest(this Session session, long characterId)
		{
			using var C2A_DeleteCharacterRequest_request = Fantasy.C2A_DeleteCharacterRequest.Create();
			C2A_DeleteCharacterRequest_request.CharacterId = characterId;
			return (A2C_DeleteCharacterResponse)await session.Call(C2A_DeleteCharacterRequest_request);
		}
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void G2C_MapInfo(this Session session, G2C_MapInfo G2C_MapInfo_message)
		{
			session.Send(G2C_MapInfo_message);
		}
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void G2C_MapInfo(this Session session, uint mapId, string mapName, uint width, uint height, string fileName)
		{
			using var G2C_MapInfo_message = Fantasy.G2C_MapInfo.Create();
			G2C_MapInfo_message.MapId = mapId;
			G2C_MapInfo_message.MapName = mapName;
			G2C_MapInfo_message.Width = width;
			G2C_MapInfo_message.Height = height;
			G2C_MapInfo_message.FileName = fileName;
			session.Send(G2C_MapInfo_message);
		}
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void G2C_UserInfo(this Session session, G2C_UserInfo G2C_UserInfo_message)
		{
			session.Send(G2C_UserInfo_message);
		}
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void G2C_UserInfo(this Session session, MapObjectData self)
		{
			using var G2C_UserInfo_message = Fantasy.G2C_UserInfo.Create();
			G2C_UserInfo_message.Self = self;
			session.Send(G2C_UserInfo_message);
		}
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void G2C_ObjectAppear(this Session session, G2C_ObjectAppear G2C_ObjectAppear_message)
		{
			session.Send(G2C_ObjectAppear_message);
		}
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void G2C_ObjectAppear(this Session session, MapObjectData objectData)
		{
			using var G2C_ObjectAppear_message = Fantasy.G2C_ObjectAppear.Create();
			G2C_ObjectAppear_message.ObjectData = objectData;
			session.Send(G2C_ObjectAppear_message);
		}
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void G2C_ObjectRemove(this Session session, G2C_ObjectRemove G2C_ObjectRemove_message)
		{
			session.Send(G2C_ObjectRemove_message);
		}
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void G2C_ObjectRemove(this Session session, uint objectId)
		{
			using var G2C_ObjectRemove_message = Fantasy.G2C_ObjectRemove.Create();
			G2C_ObjectRemove_message.ObjectId = objectId;
			session.Send(G2C_ObjectRemove_message);
		}
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void G2C_ObjectTurn(this Session session, G2C_ObjectTurn G2C_ObjectTurn_message)
		{
			session.Send(G2C_ObjectTurn_message);
		}
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void G2C_ObjectTurn(this Session session, uint objectId, uint direction, int posX, int posY)
		{
			using var G2C_ObjectTurn_message = Fantasy.G2C_ObjectTurn.Create();
			G2C_ObjectTurn_message.ObjectId = objectId;
			G2C_ObjectTurn_message.Direction = direction;
			G2C_ObjectTurn_message.PosX = posX;
			G2C_ObjectTurn_message.PosY = posY;
			session.Send(G2C_ObjectTurn_message);
		}
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void G2C_ObjectWalk(this Session session, G2C_ObjectWalk G2C_ObjectWalk_message)
		{
			session.Send(G2C_ObjectWalk_message);
		}
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void G2C_ObjectWalk(this Session session, uint objectId, uint direction, int posX, int posY)
		{
			using var G2C_ObjectWalk_message = Fantasy.G2C_ObjectWalk.Create();
			G2C_ObjectWalk_message.ObjectId = objectId;
			G2C_ObjectWalk_message.Direction = direction;
			G2C_ObjectWalk_message.PosX = posX;
			G2C_ObjectWalk_message.PosY = posY;
			session.Send(G2C_ObjectWalk_message);
		}
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void G2C_ObjectRun(this Session session, G2C_ObjectRun G2C_ObjectRun_message)
		{
			session.Send(G2C_ObjectRun_message);
		}
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void G2C_ObjectRun(this Session session, uint objectId, uint direction, int posX, int posY)
		{
			using var G2C_ObjectRun_message = Fantasy.G2C_ObjectRun.Create();
			G2C_ObjectRun_message.ObjectId = objectId;
			G2C_ObjectRun_message.Direction = direction;
			G2C_ObjectRun_message.PosX = posX;
			G2C_ObjectRun_message.PosY = posY;
			session.Send(G2C_ObjectRun_message);
		}
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void G2C_ObjectAttack(this Session session, G2C_ObjectAttack G2C_ObjectAttack_message)
		{
			session.Send(G2C_ObjectAttack_message);
		}
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void G2C_ObjectAttack(this Session session, uint objectId, uint direction, int posX, int posY, uint spellId)
		{
			using var G2C_ObjectAttack_message = Fantasy.G2C_ObjectAttack.Create();
			G2C_ObjectAttack_message.ObjectId = objectId;
			G2C_ObjectAttack_message.Direction = direction;
			G2C_ObjectAttack_message.PosX = posX;
			G2C_ObjectAttack_message.PosY = posY;
			G2C_ObjectAttack_message.SpellId = spellId;
			session.Send(G2C_ObjectAttack_message);
		}
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void G2C_ObjectStruck(this Session session, G2C_ObjectStruck G2C_ObjectStruck_message)
		{
			session.Send(G2C_ObjectStruck_message);
		}
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void G2C_ObjectStruck(this Session session, uint objectId, uint attackerId, uint direction, uint hp)
		{
			using var G2C_ObjectStruck_message = Fantasy.G2C_ObjectStruck.Create();
			G2C_ObjectStruck_message.ObjectId = objectId;
			G2C_ObjectStruck_message.AttackerId = attackerId;
			G2C_ObjectStruck_message.Direction = direction;
			G2C_ObjectStruck_message.Hp = hp;
			session.Send(G2C_ObjectStruck_message);
		}
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void G2C_ObjectDied(this Session session, G2C_ObjectDied G2C_ObjectDied_message)
		{
			session.Send(G2C_ObjectDied_message);
		}
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void G2C_ObjectDied(this Session session, uint objectId, uint direction, int posX, int posY)
		{
			using var G2C_ObjectDied_message = Fantasy.G2C_ObjectDied.Create();
			G2C_ObjectDied_message.ObjectId = objectId;
			G2C_ObjectDied_message.Direction = direction;
			G2C_ObjectDied_message.PosX = posX;
			G2C_ObjectDied_message.PosY = posY;
			session.Send(G2C_ObjectDied_message);
		}
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void G2C_InventoryRefresh(this Session session, G2C_InventoryRefresh G2C_InventoryRefresh_message)
		{
			session.Send(G2C_InventoryRefresh_message);
		}
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void G2C_InventoryRefresh(this Session session, List<ItemInstanceData> items)
		{
			using var G2C_InventoryRefresh_message = Fantasy.G2C_InventoryRefresh.Create();
			G2C_InventoryRefresh_message.Items = items;
			session.Send(G2C_InventoryRefresh_message);
		}
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void G2C_SkillList(this Session session, G2C_SkillList G2C_SkillList_message)
		{
			session.Send(G2C_SkillList_message);
		}
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void G2C_SkillList(this Session session, List<SkillInfoData> skills)
		{
			using var G2C_SkillList_message = Fantasy.G2C_SkillList.Create();
			G2C_SkillList_message.Skills = skills;
			session.Send(G2C_SkillList_message);
		}
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void G2C_Chat(this Session session, G2C_Chat G2C_Chat_message)
		{
			session.Send(G2C_Chat_message);
		}
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void G2C_Chat(this Session session, uint chatType, string name, string message)
		{
			using var G2C_Chat_message = Fantasy.G2C_Chat.Create();
			G2C_Chat_message.ChatType = chatType;
			G2C_Chat_message.Name = name;
			G2C_Chat_message.Message = message;
			session.Send(G2C_Chat_message);
		}
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void G2C_GroupUpdate(this Session session, G2C_GroupUpdate G2C_GroupUpdate_message)
		{
			session.Send(G2C_GroupUpdate_message);
		}
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void G2C_GroupUpdate(this Session session, uint groupId, long leaderId, List<GroupMemberData> members)
		{
			using var G2C_GroupUpdate_message = Fantasy.G2C_GroupUpdate.Create();
			G2C_GroupUpdate_message.GroupId = groupId;
			G2C_GroupUpdate_message.LeaderId = leaderId;
			G2C_GroupUpdate_message.Members = members;
			session.Send(G2C_GroupUpdate_message);
		}
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void G2C_GuildInfo(this Session session, G2C_GuildInfo G2C_GuildInfo_message)
		{
			session.Send(G2C_GuildInfo_message);
		}
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void G2C_GuildInfo(this Session session, long guildId, string guildName, string notice, List<string> members)
		{
			using var G2C_GuildInfo_message = Fantasy.G2C_GuildInfo.Create();
			G2C_GuildInfo_message.GuildId = guildId;
			G2C_GuildInfo_message.GuildName = guildName;
			G2C_GuildInfo_message.Notice = notice;
			G2C_GuildInfo_message.Members = members;
			session.Send(G2C_GuildInfo_message);
		}
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void C2M_Walk(this Session session, C2M_Walk C2M_Walk_message)
		{
			session.Send(C2M_Walk_message);
		}
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void C2M_Walk(this Session session, uint direction)
		{
			using var C2M_Walk_message = Fantasy.C2M_Walk.Create();
			C2M_Walk_message.Direction = direction;
			session.Send(C2M_Walk_message);
		}
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void C2M_Run(this Session session, C2M_Run C2M_Run_message)
		{
			session.Send(C2M_Run_message);
		}
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void C2M_Run(this Session session, uint direction)
		{
			using var C2M_Run_message = Fantasy.C2M_Run.Create();
			C2M_Run_message.Direction = direction;
			session.Send(C2M_Run_message);
		}
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void C2M_Turn(this Session session, C2M_Turn C2M_Turn_message)
		{
			session.Send(C2M_Turn_message);
		}
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void C2M_Turn(this Session session, uint direction)
		{
			using var C2M_Turn_message = Fantasy.C2M_Turn.Create();
			C2M_Turn_message.Direction = direction;
			session.Send(C2M_Turn_message);
		}
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void C2M_Attack(this Session session, C2M_Attack C2M_Attack_message)
		{
			session.Send(C2M_Attack_message);
		}
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void C2M_Attack(this Session session, uint direction, uint spellId)
		{
			using var C2M_Attack_message = Fantasy.C2M_Attack.Create();
			C2M_Attack_message.Direction = direction;
			C2M_Attack_message.SpellId = spellId;
			session.Send(C2M_Attack_message);
		}
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void C2M_PickupItem(this Session session, C2M_PickupItem C2M_PickupItem_message)
		{
			session.Send(C2M_PickupItem_message);
		}
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void C2M_PickupItem(this Session session, uint objectId)
		{
			using var C2M_PickupItem_message = Fantasy.C2M_PickupItem.Create();
			C2M_PickupItem_message.ObjectId = objectId;
			session.Send(C2M_PickupItem_message);
		}
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void C2M_UseItem(this Session session, C2M_UseItem C2M_UseItem_message)
		{
			session.Send(C2M_UseItem_message);
		}
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void C2M_UseItem(this Session session, long uniqueId)
		{
			using var C2M_UseItem_message = Fantasy.C2M_UseItem.Create();
			C2M_UseItem_message.UniqueId = uniqueId;
			session.Send(C2M_UseItem_message);
		}
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void C2M_EquipItem(this Session session, C2M_EquipItem C2M_EquipItem_message)
		{
			session.Send(C2M_EquipItem_message);
		}
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void C2M_EquipItem(this Session session, long uniqueId, uint slot)
		{
			using var C2M_EquipItem_message = Fantasy.C2M_EquipItem.Create();
			C2M_EquipItem_message.UniqueId = uniqueId;
			C2M_EquipItem_message.Slot = slot;
			session.Send(C2M_EquipItem_message);
		}
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static async FTask<M2C_GroupInviteResponse> C2M_GroupInvite(this Session session, C2M_GroupInvite C2M_GroupInvite_request)
		{
			return (M2C_GroupInviteResponse)await session.Call(C2M_GroupInvite_request);
		}
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static async FTask<M2C_GroupInviteResponse> C2M_GroupInvite(this Session session, long targetCharacterId)
		{
			using var C2M_GroupInvite_request = Fantasy.C2M_GroupInvite.Create();
			C2M_GroupInvite_request.TargetCharacterId = targetCharacterId;
			return (M2C_GroupInviteResponse)await session.Call(C2M_GroupInvite_request);
		}
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static async FTask<M2C_GuildCreateResponse> C2M_GuildCreate(this Session session, C2M_GuildCreate C2M_GuildCreate_request)
		{
			return (M2C_GuildCreateResponse)await session.Call(C2M_GuildCreate_request);
		}
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static async FTask<M2C_GuildCreateResponse> C2M_GuildCreate(this Session session, string guildName)
		{
			using var C2M_GuildCreate_request = Fantasy.C2M_GuildCreate.Create();
			C2M_GuildCreate_request.GuildName = guildName;
			return (M2C_GuildCreateResponse)await session.Call(C2M_GuildCreate_request);
		}
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void C2G_Chat(this Session session, C2G_Chat C2G_Chat_message)
		{
			session.Send(C2G_Chat_message);
		}
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void C2G_Chat(this Session session, uint chatType, string message)
		{
			using var C2G_Chat_message = Fantasy.C2G_Chat.Create();
			C2G_Chat_message.ChatType = chatType;
			C2G_Chat_message.Message = message;
			session.Send(C2G_Chat_message);
		}
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static async FTask<G2C_GroupInviteResponse> C2G_GroupInviteRequest(this Session session, C2G_GroupInviteRequest C2G_GroupInviteRequest_request)
		{
			return (G2C_GroupInviteResponse)await session.Call(C2G_GroupInviteRequest_request);
		}
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static async FTask<G2C_GroupInviteResponse> C2G_GroupInviteRequest(this Session session, long targetCharacterId)
		{
			using var C2G_GroupInviteRequest_request = Fantasy.C2G_GroupInviteRequest.Create();
			C2G_GroupInviteRequest_request.TargetCharacterId = targetCharacterId;
			return (G2C_GroupInviteResponse)await session.Call(C2G_GroupInviteRequest_request);
		}
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static async FTask<G2C_GroupLeaveResponse> C2G_GroupLeaveRequest(this Session session, C2G_GroupLeaveRequest C2G_GroupLeaveRequest_request)
		{
			return (G2C_GroupLeaveResponse)await session.Call(C2G_GroupLeaveRequest_request);
		}
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static async FTask<G2C_GroupLeaveResponse> C2G_GroupLeaveRequest(this Session session)
		{
			using var C2G_GroupLeaveRequest_request = Fantasy.C2G_GroupLeaveRequest.Create();
			return (G2C_GroupLeaveResponse)await session.Call(C2G_GroupLeaveRequest_request);
		}
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static async FTask<G2C_GuildCreateResponse> C2G_GuildCreateRequest(this Session session, C2G_GuildCreateRequest C2G_GuildCreateRequest_request)
		{
			return (G2C_GuildCreateResponse)await session.Call(C2G_GuildCreateRequest_request);
		}
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static async FTask<G2C_GuildCreateResponse> C2G_GuildCreateRequest(this Session session, string guildName)
		{
			using var C2G_GuildCreateRequest_request = Fantasy.C2G_GuildCreateRequest.Create();
			C2G_GuildCreateRequest_request.GuildName = guildName;
			return (G2C_GuildCreateResponse)await session.Call(C2G_GuildCreateRequest_request);
		}
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static async FTask<G2C_GuildJoinResponse> C2G_GuildJoinRequest(this Session session, C2G_GuildJoinRequest C2G_GuildJoinRequest_request)
		{
			return (G2C_GuildJoinResponse)await session.Call(C2G_GuildJoinRequest_request);
		}
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static async FTask<G2C_GuildJoinResponse> C2G_GuildJoinRequest(this Session session, long guildId)
		{
			using var C2G_GuildJoinRequest_request = Fantasy.C2G_GuildJoinRequest.Create();
			C2G_GuildJoinRequest_request.GuildId = guildId;
			return (G2C_GuildJoinResponse)await session.Call(C2G_GuildJoinRequest_request);
		}
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static async FTask<G2C_EnterGameResponse> C2G_EnterGameRequest(this Session session, C2G_EnterGameRequest C2G_EnterGameRequest_request)
		{
			return (G2C_EnterGameResponse)await session.Call(C2G_EnterGameRequest_request);
		}
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static async FTask<G2C_EnterGameResponse> C2G_EnterGameRequest(this Session session, string token, long characterId)
		{
			using var C2G_EnterGameRequest_request = Fantasy.C2G_EnterGameRequest.Create();
			C2G_EnterGameRequest_request.Token = token;
			C2G_EnterGameRequest_request.CharacterId = characterId;
			return (G2C_EnterGameResponse)await session.Call(C2G_EnterGameRequest_request);
		}
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void C2G_Heartbeat(this Session session, C2G_Heartbeat C2G_Heartbeat_message)
		{
			session.Send(C2G_Heartbeat_message);
		}
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void C2G_Heartbeat(this Session session, long timestamp)
		{
			using var C2G_Heartbeat_message = Fantasy.C2G_Heartbeat.Create();
			C2G_Heartbeat_message.Timestamp = timestamp;
			session.Send(C2G_Heartbeat_message);
		}
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static async FTask<A2C_RegisterResponse> C2A_RegisterRequest(this Session session, C2A_RegisterRequest C2A_RegisterRequest_request)
		{
			return (A2C_RegisterResponse)await session.Call(C2A_RegisterRequest_request);
		}
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static async FTask<A2C_RegisterResponse> C2A_RegisterRequest(this Session session, string userName, string password)
		{
			using var C2A_RegisterRequest_request = Fantasy.C2A_RegisterRequest.Create();
			C2A_RegisterRequest_request.UserName = userName;
			C2A_RegisterRequest_request.Password = password;
			return (A2C_RegisterResponse)await session.Call(C2A_RegisterRequest_request);
		}
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static async FTask<A2C_LoginResponse> C2A_LoginRequest(this Session session, C2A_LoginRequest C2A_LoginRequest_request)
		{
			return (A2C_LoginResponse)await session.Call(C2A_LoginRequest_request);
		}
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static async FTask<A2C_LoginResponse> C2A_LoginRequest(this Session session, string userName, string password, uint loginType)
		{
			using var C2A_LoginRequest_request = Fantasy.C2A_LoginRequest.Create();
			C2A_LoginRequest_request.UserName = userName;
			C2A_LoginRequest_request.Password = password;
			C2A_LoginRequest_request.LoginType = loginType;
			return (A2C_LoginResponse)await session.Call(C2A_LoginRequest_request);
		}
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void G2C_LoginMessage(this Session session, G2C_LoginMessage G2C_LoginMessage_message)
		{
			session.Send(G2C_LoginMessage_message);
		}
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void G2C_LoginMessage(this Session session, string msg, string gateAddress, uint gatePort)
		{
			using var G2C_LoginMessage_message = Fantasy.G2C_LoginMessage.Create();
			G2C_LoginMessage_message.Msg = msg;
			G2C_LoginMessage_message.GateAddress = gateAddress;
			G2C_LoginMessage_message.GatePort = gatePort;
			session.Send(G2C_LoginMessage_message);
		}

   }
}