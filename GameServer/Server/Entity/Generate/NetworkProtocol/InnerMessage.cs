using LightProto;
using MemoryPack;
using System;
using System.Collections.Generic;
using MongoDB.Bson.Serialization.Attributes;
using Fantasy;
using Fantasy.Pool;
using Fantasy.Network.Interface;
using Fantasy.Serialize;

// ReSharper disable InconsistentNaming
// ReSharper disable CollectionNeverUpdated.Global
// ReSharper disable RedundantTypeArgumentsOfMethod
// ReSharper disable PartialTypeWithSinglePart
// ReSharper disable UnusedAutoPropertyAccessor.Global
// ReSharper disable PreferConcreteValueOverDefault
// ReSharper disable RedundantNameQualifier
// ReSharper disable MemberCanBePrivate.Global
// ReSharper disable CheckNamespace
// ReSharper disable FieldCanBeMadeReadOnly.Global
// ReSharper disable RedundantUsingDirective
// ReSharper disable ConditionIsAlwaysTrueOrFalseAccordingToNullableAPIContract
#pragma warning disable CS8625 // Cannot convert null literal to non-nullable reference type.
#pragma warning disable CS8618
namespace Fantasy
{
    /// <summary>
    /// Gate 通知 Map 玩家进入
    /// </summary>
    [Serializable]
    [ProtoContract]
    public partial class G2M_PlayerEnter : AMessage, IRoamingMessage
    {
        public static G2M_PlayerEnter Create(bool autoReturn = true)
        {
            var g2M_PlayerEnter = MessageObjectPool<G2M_PlayerEnter>.Rent();
            g2M_PlayerEnter.AutoReturn = autoReturn;
            
            if (!autoReturn)
            {
                g2M_PlayerEnter.SetIsPool(false);
            }
            
            return g2M_PlayerEnter;
        }
        
        public void Return()
        {
            if (!AutoReturn)
            {
                SetIsPool(true);
                AutoReturn = true;
            }
            else if (!IsPool())
            {
                return;
            }
            Dispose();
        }

        public void Dispose()
        {
            if (!IsPool()) return; 
            AccountId = default;
            CharacterId = default;
            CharacterName = default;
            CharClass = default;
            Gender = default;
            Level = default;
            MapId = default;
            PosX = default;
            PosY = default;
            Direction = default;
            Hp = default;
            MaxHp = default;
            Mp = default;
            MaxMp = default;
            MessageObjectPool<G2M_PlayerEnter>.Return(this);
        }
        public uint OpCode() { return InnerOpcode.G2M_PlayerEnter; } 
        [ProtoIgnore]
        public int RouteType => Fantasy.RoamingType.MapRoamingType;
        [ProtoMember(1)]
        public long AccountId { get; set; }
        [ProtoMember(2)]
        public long CharacterId { get; set; }
        [ProtoMember(3)]
        public string CharacterName { get; set; }
        [ProtoMember(4)]
        public uint CharClass { get; set; }
        [ProtoMember(5)]
        public uint Gender { get; set; }
        [ProtoMember(6)]
        public uint Level { get; set; }
        [ProtoMember(7)]
        public uint MapId { get; set; }
        [ProtoMember(8)]
        public int PosX { get; set; }
        [ProtoMember(9)]
        public int PosY { get; set; }
        [ProtoMember(10)]
        public uint Direction { get; set; }
        [ProtoMember(11)]
        public uint Hp { get; set; }
        [ProtoMember(12)]
        public uint MaxHp { get; set; }
        [ProtoMember(13)]
        public uint Mp { get; set; }
        [ProtoMember(14)]
        public uint MaxMp { get; set; }
    }
    /// <summary>
    /// Map 通知 Gate 踢出玩家
    /// </summary>
    [Serializable]
    [ProtoContract]
    public partial class M2G_KickPlayer : AMessage, IRoamingMessage
    {
        public static M2G_KickPlayer Create(bool autoReturn = true)
        {
            var m2G_KickPlayer = MessageObjectPool<M2G_KickPlayer>.Rent();
            m2G_KickPlayer.AutoReturn = autoReturn;
            
            if (!autoReturn)
            {
                m2G_KickPlayer.SetIsPool(false);
            }
            
            return m2G_KickPlayer;
        }
        
        public void Return()
        {
            if (!AutoReturn)
            {
                SetIsPool(true);
                AutoReturn = true;
            }
            else if (!IsPool())
            {
                return;
            }
            Dispose();
        }

        public void Dispose()
        {
            if (!IsPool()) return; 
            CharacterId = default;
            Reason = default;
            MessageObjectPool<M2G_KickPlayer>.Return(this);
        }
        public uint OpCode() { return InnerOpcode.M2G_KickPlayer; } 
        [ProtoIgnore]
        public int RouteType => Fantasy.RoamingType.MapRoamingType;
        [ProtoMember(1)]
        public long CharacterId { get; set; }
        [ProtoMember(2)]
        public string Reason { get; set; }
    }
    /// <summary>
    /// Map 同步玩家位置到 Gate（附近聊天）
    /// </summary>
    [Serializable]
    [ProtoContract]
    public partial class M2G_UpdatePlayerState : AMessage, IAddressMessage
    {
        public static M2G_UpdatePlayerState Create(bool autoReturn = true)
        {
            var m2G_UpdatePlayerState = MessageObjectPool<M2G_UpdatePlayerState>.Rent();
            m2G_UpdatePlayerState.AutoReturn = autoReturn;
            
            if (!autoReturn)
            {
                m2G_UpdatePlayerState.SetIsPool(false);
            }
            
            return m2G_UpdatePlayerState;
        }
        
        public void Return()
        {
            if (!AutoReturn)
            {
                SetIsPool(true);
                AutoReturn = true;
            }
            else if (!IsPool())
            {
                return;
            }
            Dispose();
        }

        public void Dispose()
        {
            if (!IsPool()) return; 
            CharacterId = default;
            MapId = default;
            PosX = default;
            PosY = default;
            Level = default;
            GroupId = default;
            GuildId = default;
            MessageObjectPool<M2G_UpdatePlayerState>.Return(this);
        }
        public uint OpCode() { return InnerOpcode.M2G_UpdatePlayerState; } 
        [ProtoMember(1)]
        public long CharacterId { get; set; }
        [ProtoMember(2)]
        public uint MapId { get; set; }
        [ProtoMember(3)]
        public int PosX { get; set; }
        [ProtoMember(4)]
        public int PosY { get; set; }
        [ProtoMember(5)]
        public uint Level { get; set; }
        [ProtoMember(6)]
        public uint GroupId { get; set; }
        [ProtoMember(7)]
        public long GuildId { get; set; }
    }
    /// <summary>
    /// Map 同步组队状态到 Gate
    /// </summary>
    [Serializable]
    [ProtoContract]
    public partial class M2G_SyncGroupState : AMessage, IAddressMessage
    {
        public static M2G_SyncGroupState Create(bool autoReturn = true)
        {
            var m2G_SyncGroupState = MessageObjectPool<M2G_SyncGroupState>.Rent();
            m2G_SyncGroupState.AutoReturn = autoReturn;
            
            if (!autoReturn)
            {
                m2G_SyncGroupState.SetIsPool(false);
            }
            
            return m2G_SyncGroupState;
        }
        
        public void Return()
        {
            if (!AutoReturn)
            {
                SetIsPool(true);
                AutoReturn = true;
            }
            else if (!IsPool())
            {
                return;
            }
            Dispose();
        }

        public void Dispose()
        {
            if (!IsPool()) return; 
            GroupId = default;
            LeaderCharacterId = default;
            MemberCharacterIds.Clear();
            MessageObjectPool<M2G_SyncGroupState>.Return(this);
        }
        public uint OpCode() { return InnerOpcode.M2G_SyncGroupState; } 
        [ProtoMember(1)]
        public uint GroupId { get; set; }
        [ProtoMember(2)]
        public long LeaderCharacterId { get; set; }
        [ProtoMember(3)]
        public List<long> MemberCharacterIds { get; set; } = new List<long>();
    }
    /// <summary>
    /// Map 同步行会状态到 Gate
    /// </summary>
    [Serializable]
    [ProtoContract]
    public partial class M2G_SyncGuildState : AMessage, IAddressMessage
    {
        public static M2G_SyncGuildState Create(bool autoReturn = true)
        {
            var m2G_SyncGuildState = MessageObjectPool<M2G_SyncGuildState>.Rent();
            m2G_SyncGuildState.AutoReturn = autoReturn;
            
            if (!autoReturn)
            {
                m2G_SyncGuildState.SetIsPool(false);
            }
            
            return m2G_SyncGuildState;
        }
        
        public void Return()
        {
            if (!AutoReturn)
            {
                SetIsPool(true);
                AutoReturn = true;
            }
            else if (!IsPool())
            {
                return;
            }
            Dispose();
        }

        public void Dispose()
        {
            if (!IsPool()) return; 
            GuildId = default;
            GuildName = default;
            Notice = default;
            MemberCharacterIds.Clear();
            MessageObjectPool<M2G_SyncGuildState>.Return(this);
        }
        public uint OpCode() { return InnerOpcode.M2G_SyncGuildState; } 
        [ProtoMember(1)]
        public long GuildId { get; set; }
        [ProtoMember(2)]
        public string GuildName { get; set; }
        [ProtoMember(3)]
        public string Notice { get; set; }
        [ProtoMember(4)]
        public List<long> MemberCharacterIds { get; set; } = new List<long>();
    }
    /// <summary>
    /// Gate 通知 Map 设置玩家行会
    /// </summary>
    [Serializable]
    [ProtoContract]
    public partial class G2M_AssignGuild : AMessage, IAddressMessage
    {
        public static G2M_AssignGuild Create(bool autoReturn = true)
        {
            var g2M_AssignGuild = MessageObjectPool<G2M_AssignGuild>.Rent();
            g2M_AssignGuild.AutoReturn = autoReturn;
            
            if (!autoReturn)
            {
                g2M_AssignGuild.SetIsPool(false);
            }
            
            return g2M_AssignGuild;
        }
        
        public void Return()
        {
            if (!AutoReturn)
            {
                SetIsPool(true);
                AutoReturn = true;
            }
            else if (!IsPool())
            {
                return;
            }
            Dispose();
        }

        public void Dispose()
        {
            if (!IsPool()) return; 
            CharacterId = default;
            GuildId = default;
            GuildName = default;
            MessageObjectPool<G2M_AssignGuild>.Return(this);
        }
        public uint OpCode() { return InnerOpcode.G2M_AssignGuild; } 
        [ProtoMember(1)]
        public long CharacterId { get; set; }
        [ProtoMember(2)]
        public long GuildId { get; set; }
        [ProtoMember(3)]
        public string GuildName { get; set; }
    }
    /// <summary>
    /// Map 通知 Gate 玩家下线
    /// </summary>
    [Serializable]
    [ProtoContract]
    public partial class M2G_PlayerOffline : AMessage, IAddressMessage
    {
        public static M2G_PlayerOffline Create(bool autoReturn = true)
        {
            var m2G_PlayerOffline = MessageObjectPool<M2G_PlayerOffline>.Rent();
            m2G_PlayerOffline.AutoReturn = autoReturn;
            
            if (!autoReturn)
            {
                m2G_PlayerOffline.SetIsPool(false);
            }
            
            return m2G_PlayerOffline;
        }
        
        public void Return()
        {
            if (!AutoReturn)
            {
                SetIsPool(true);
                AutoReturn = true;
            }
            else if (!IsPool())
            {
                return;
            }
            Dispose();
        }

        public void Dispose()
        {
            if (!IsPool()) return; 
            CharacterId = default;
            MessageObjectPool<M2G_PlayerOffline>.Return(this);
        }
        public uint OpCode() { return InnerOpcode.M2G_PlayerOffline; } 
        [ProtoMember(1)]
        public long CharacterId { get; set; }
    }
    /// <summary>
    /// Gate 转发 GM 命令到 Map
    /// </summary>
    [Serializable]
    [ProtoContract]
    public partial class G2M_GmCommand : AMessage, IAddressMessage
    {
        public static G2M_GmCommand Create(bool autoReturn = true)
        {
            var g2M_GmCommand = MessageObjectPool<G2M_GmCommand>.Rent();
            g2M_GmCommand.AutoReturn = autoReturn;
            
            if (!autoReturn)
            {
                g2M_GmCommand.SetIsPool(false);
            }
            
            return g2M_GmCommand;
        }
        
        public void Return()
        {
            if (!AutoReturn)
            {
                SetIsPool(true);
                AutoReturn = true;
            }
            else if (!IsPool())
            {
                return;
            }
            Dispose();
        }

        public void Dispose()
        {
            if (!IsPool()) return; 
            CharacterId = default;
            CommandLine = default;
            MessageObjectPool<G2M_GmCommand>.Return(this);
        }
        public uint OpCode() { return InnerOpcode.G2M_GmCommand; } 
        [ProtoMember(1)]
        public long CharacterId { get; set; }
        [ProtoMember(2)]
        public string CommandLine { get; set; }
    }
}