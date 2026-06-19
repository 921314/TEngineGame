using LightProto;
using System;
using MemoryPack;
using System.Collections.Generic;
using Fantasy;
using Fantasy.Pool;
using Fantasy.Network.Interface;
using Fantasy.Serialize;

#pragma warning disable CS8625 // Cannot convert null literal to non-nullable reference type.
#pragma warning disable CS8618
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
namespace Fantasy
{
    /// <summary>
    /// 角色摘要信息
    /// </summary>
    [Serializable]
    [ProtoContract]
    public partial class CharacterInfoData : AMessage, IDisposable
    {
        public static CharacterInfoData Create(bool autoReturn = true)
        {
            var characterInfoData = MessageObjectPool<CharacterInfoData>.Rent();
            characterInfoData.AutoReturn = autoReturn;
            
            if (!autoReturn)
            {
                characterInfoData.SetIsPool(false);
            }
            
            return characterInfoData;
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
            Name = default;
            CharClass = default;
            Gender = default;
            Level = default;
            MapId = default;
            MessageObjectPool<CharacterInfoData>.Return(this);
        }
        [ProtoMember(1)]
        public long CharacterId { get; set; }
        [ProtoMember(2)]
        public string Name { get; set; }
        [ProtoMember(3)]
        public uint CharClass { get; set; }
        [ProtoMember(4)]
        public uint Gender { get; set; }
        [ProtoMember(5)]
        public uint Level { get; set; }
        [ProtoMember(6)]
        public uint MapId { get; set; }
    }
    /// <summary>
    /// 获取角色列表
    /// </summary>
    [Serializable]
    [ProtoContract]
    public partial class C2A_CharacterListRequest : AMessage, IRequest
    {
        public static C2A_CharacterListRequest Create(bool autoReturn = true)
        {
            var c2A_CharacterListRequest = MessageObjectPool<C2A_CharacterListRequest>.Rent();
            c2A_CharacterListRequest.AutoReturn = autoReturn;
            
            if (!autoReturn)
            {
                c2A_CharacterListRequest.SetIsPool(false);
            }
            
            return c2A_CharacterListRequest;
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
            MessageObjectPool<C2A_CharacterListRequest>.Return(this);
        }
        public uint OpCode() { return OuterOpcode.C2A_CharacterListRequest; } 
        [ProtoIgnore]
        public A2C_CharacterListResponse ResponseType { get; set; }
    }
    [Serializable]
    [ProtoContract]
    public partial class A2C_CharacterListResponse : AMessage, IResponse
    {
        public static A2C_CharacterListResponse Create(bool autoReturn = true)
        {
            var a2C_CharacterListResponse = MessageObjectPool<A2C_CharacterListResponse>.Rent();
            a2C_CharacterListResponse.AutoReturn = autoReturn;
            
            if (!autoReturn)
            {
                a2C_CharacterListResponse.SetIsPool(false);
            }
            
            return a2C_CharacterListResponse;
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
            ErrorCode = 0;
            foreach (var __t in Characters) __t.Dispose();
            Characters.Clear();
            MessageObjectPool<A2C_CharacterListResponse>.Return(this);
        }
        public uint OpCode() { return OuterOpcode.A2C_CharacterListResponse; } 
        [ProtoMember(2)]
        public uint ErrorCode { get; set; }
        [ProtoMember(1)]
        public List<CharacterInfoData> Characters { get; set; } = new List<CharacterInfoData>();
    }
    /// <summary>
    /// 创建角色
    /// </summary>
    [Serializable]
    [ProtoContract]
    public partial class C2A_CreateCharacterRequest : AMessage, IRequest
    {
        public static C2A_CreateCharacterRequest Create(bool autoReturn = true)
        {
            var c2A_CreateCharacterRequest = MessageObjectPool<C2A_CreateCharacterRequest>.Rent();
            c2A_CreateCharacterRequest.AutoReturn = autoReturn;
            
            if (!autoReturn)
            {
                c2A_CreateCharacterRequest.SetIsPool(false);
            }
            
            return c2A_CreateCharacterRequest;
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
            Name = default;
            CharClass = default;
            Gender = default;
            MessageObjectPool<C2A_CreateCharacterRequest>.Return(this);
        }
        public uint OpCode() { return OuterOpcode.C2A_CreateCharacterRequest; } 
        [ProtoIgnore]
        public A2C_CreateCharacterResponse ResponseType { get; set; }
        [ProtoMember(1)]
        public string Name { get; set; }
        [ProtoMember(2)]
        public uint CharClass { get; set; }
        [ProtoMember(3)]
        public uint Gender { get; set; }
    }
    [Serializable]
    [ProtoContract]
    public partial class A2C_CreateCharacterResponse : AMessage, IResponse
    {
        public static A2C_CreateCharacterResponse Create(bool autoReturn = true)
        {
            var a2C_CreateCharacterResponse = MessageObjectPool<A2C_CreateCharacterResponse>.Rent();
            a2C_CreateCharacterResponse.AutoReturn = autoReturn;
            
            if (!autoReturn)
            {
                a2C_CreateCharacterResponse.SetIsPool(false);
            }
            
            return a2C_CreateCharacterResponse;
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
            ErrorCode = 0;
            if (Character != null)
            {
                Character.Dispose();
                Character = null;
            }
            MessageObjectPool<A2C_CreateCharacterResponse>.Return(this);
        }
        public uint OpCode() { return OuterOpcode.A2C_CreateCharacterResponse; } 
        [ProtoMember(2)]
        public uint ErrorCode { get; set; }
        [ProtoMember(1)]
        public CharacterInfoData Character { get; set; }
    }
    /// <summary>
    /// 删除角色
    /// </summary>
    [Serializable]
    [ProtoContract]
    public partial class C2A_DeleteCharacterRequest : AMessage, IRequest
    {
        public static C2A_DeleteCharacterRequest Create(bool autoReturn = true)
        {
            var c2A_DeleteCharacterRequest = MessageObjectPool<C2A_DeleteCharacterRequest>.Rent();
            c2A_DeleteCharacterRequest.AutoReturn = autoReturn;
            
            if (!autoReturn)
            {
                c2A_DeleteCharacterRequest.SetIsPool(false);
            }
            
            return c2A_DeleteCharacterRequest;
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
            MessageObjectPool<C2A_DeleteCharacterRequest>.Return(this);
        }
        public uint OpCode() { return OuterOpcode.C2A_DeleteCharacterRequest; } 
        [ProtoIgnore]
        public A2C_DeleteCharacterResponse ResponseType { get; set; }
        [ProtoMember(1)]
        public long CharacterId { get; set; }
    }
    [Serializable]
    [ProtoContract]
    public partial class A2C_DeleteCharacterResponse : AMessage, IResponse
    {
        public static A2C_DeleteCharacterResponse Create(bool autoReturn = true)
        {
            var a2C_DeleteCharacterResponse = MessageObjectPool<A2C_DeleteCharacterResponse>.Rent();
            a2C_DeleteCharacterResponse.AutoReturn = autoReturn;
            
            if (!autoReturn)
            {
                a2C_DeleteCharacterResponse.SetIsPool(false);
            }
            
            return a2C_DeleteCharacterResponse;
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
            ErrorCode = 0;
            MessageObjectPool<A2C_DeleteCharacterResponse>.Return(this);
        }
        public uint OpCode() { return OuterOpcode.A2C_DeleteCharacterResponse; } 
        [ProtoMember(1)]
        public uint ErrorCode { get; set; }
    }
    /// <summary>
    /// 地图对象摘要（AOI 同步）
    /// </summary>
    [Serializable]
    [ProtoContract]
    public partial class MapObjectData : AMessage, IDisposable
    {
        public static MapObjectData Create(bool autoReturn = true)
        {
            var mapObjectData = MessageObjectPool<MapObjectData>.Rent();
            mapObjectData.AutoReturn = autoReturn;
            
            if (!autoReturn)
            {
                mapObjectData.SetIsPool(false);
            }
            
            return mapObjectData;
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
            ObjectId = default;
            ObjectType = default;
            Name = default;
            MapId = default;
            PosX = default;
            PosY = default;
            Direction = default;
            Level = default;
            Hp = default;
            MaxHp = default;
            MonsterInfoId = default;
            CharClass = default;
            MessageObjectPool<MapObjectData>.Return(this);
        }
        [ProtoMember(1)]
        public uint ObjectId { get; set; }
        [ProtoMember(2)]
        public uint ObjectType { get; set; }
        [ProtoMember(3)]
        public string Name { get; set; }
        [ProtoMember(4)]
        public uint MapId { get; set; }
        [ProtoMember(5)]
        public int PosX { get; set; }
        [ProtoMember(6)]
        public int PosY { get; set; }
        [ProtoMember(7)]
        public uint Direction { get; set; }
        [ProtoMember(8)]
        public uint Level { get; set; }
        [ProtoMember(9)]
        public uint Hp { get; set; }
        [ProtoMember(10)]
        public uint MaxHp { get; set; }
        [ProtoMember(11)]
        public uint MonsterInfoId { get; set; }
        [ProtoMember(12)]
        public uint CharClass { get; set; }
    }
    /// <summary>
    /// 地图信息推送
    /// </summary>
    [Serializable]
    [ProtoContract]
    public partial class G2C_MapInfo : AMessage, IRoamingMessage
    {
        public static G2C_MapInfo Create(bool autoReturn = true)
        {
            var g2C_MapInfo = MessageObjectPool<G2C_MapInfo>.Rent();
            g2C_MapInfo.AutoReturn = autoReturn;
            
            if (!autoReturn)
            {
                g2C_MapInfo.SetIsPool(false);
            }
            
            return g2C_MapInfo;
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
            MapId = default;
            MapName = default;
            Width = default;
            Height = default;
            FileName = default;
            MessageObjectPool<G2C_MapInfo>.Return(this);
        }
        public uint OpCode() { return OuterOpcode.G2C_MapInfo; } 
        [ProtoIgnore]
        public int RouteType => Fantasy.RoamingType.MapRoamingType;
        [ProtoMember(1)]
        public uint MapId { get; set; }
        [ProtoMember(2)]
        public string MapName { get; set; }
        [ProtoMember(3)]
        public uint Width { get; set; }
        [ProtoMember(4)]
        public uint Height { get; set; }
        [ProtoMember(5)]
        public string FileName { get; set; }
    }
    /// <summary>
    /// 玩家自身信息推送
    /// </summary>
    [Serializable]
    [ProtoContract]
    public partial class G2C_UserInfo : AMessage, IRoamingMessage
    {
        public static G2C_UserInfo Create(bool autoReturn = true)
        {
            var g2C_UserInfo = MessageObjectPool<G2C_UserInfo>.Rent();
            g2C_UserInfo.AutoReturn = autoReturn;
            
            if (!autoReturn)
            {
                g2C_UserInfo.SetIsPool(false);
            }
            
            return g2C_UserInfo;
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
            if (Self != null)
            {
                Self.Dispose();
                Self = null;
            }
            MessageObjectPool<G2C_UserInfo>.Return(this);
        }
        public uint OpCode() { return OuterOpcode.G2C_UserInfo; } 
        [ProtoIgnore]
        public int RouteType => Fantasy.RoamingType.MapRoamingType;
        [ProtoMember(1)]
        public MapObjectData Self { get; set; }
    }
    /// <summary>
    /// 对象出现
    /// </summary>
    [Serializable]
    [ProtoContract]
    public partial class G2C_ObjectAppear : AMessage, IRoamingMessage
    {
        public static G2C_ObjectAppear Create(bool autoReturn = true)
        {
            var g2C_ObjectAppear = MessageObjectPool<G2C_ObjectAppear>.Rent();
            g2C_ObjectAppear.AutoReturn = autoReturn;
            
            if (!autoReturn)
            {
                g2C_ObjectAppear.SetIsPool(false);
            }
            
            return g2C_ObjectAppear;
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
            if (ObjectData != null)
            {
                ObjectData.Dispose();
                ObjectData = null;
            }
            MessageObjectPool<G2C_ObjectAppear>.Return(this);
        }
        public uint OpCode() { return OuterOpcode.G2C_ObjectAppear; } 
        [ProtoIgnore]
        public int RouteType => Fantasy.RoamingType.MapRoamingType;
        [ProtoMember(1)]
        public MapObjectData ObjectData { get; set; }
    }
    /// <summary>
    /// 对象消失
    /// </summary>
    [Serializable]
    [ProtoContract]
    public partial class G2C_ObjectRemove : AMessage, IRoamingMessage
    {
        public static G2C_ObjectRemove Create(bool autoReturn = true)
        {
            var g2C_ObjectRemove = MessageObjectPool<G2C_ObjectRemove>.Rent();
            g2C_ObjectRemove.AutoReturn = autoReturn;
            
            if (!autoReturn)
            {
                g2C_ObjectRemove.SetIsPool(false);
            }
            
            return g2C_ObjectRemove;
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
            ObjectId = default;
            MessageObjectPool<G2C_ObjectRemove>.Return(this);
        }
        public uint OpCode() { return OuterOpcode.G2C_ObjectRemove; } 
        [ProtoIgnore]
        public int RouteType => Fantasy.RoamingType.MapRoamingType;
        [ProtoMember(1)]
        public uint ObjectId { get; set; }
    }
    /// <summary>
    /// 对象转向
    /// </summary>
    [Serializable]
    [ProtoContract]
    public partial class G2C_ObjectTurn : AMessage, IRoamingMessage
    {
        public static G2C_ObjectTurn Create(bool autoReturn = true)
        {
            var g2C_ObjectTurn = MessageObjectPool<G2C_ObjectTurn>.Rent();
            g2C_ObjectTurn.AutoReturn = autoReturn;
            
            if (!autoReturn)
            {
                g2C_ObjectTurn.SetIsPool(false);
            }
            
            return g2C_ObjectTurn;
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
            ObjectId = default;
            Direction = default;
            PosX = default;
            PosY = default;
            MessageObjectPool<G2C_ObjectTurn>.Return(this);
        }
        public uint OpCode() { return OuterOpcode.G2C_ObjectTurn; } 
        [ProtoIgnore]
        public int RouteType => Fantasy.RoamingType.MapRoamingType;
        [ProtoMember(1)]
        public uint ObjectId { get; set; }
        [ProtoMember(2)]
        public uint Direction { get; set; }
        [ProtoMember(3)]
        public int PosX { get; set; }
        [ProtoMember(4)]
        public int PosY { get; set; }
    }
    /// <summary>
    /// 对象行走
    /// </summary>
    [Serializable]
    [ProtoContract]
    public partial class G2C_ObjectWalk : AMessage, IRoamingMessage
    {
        public static G2C_ObjectWalk Create(bool autoReturn = true)
        {
            var g2C_ObjectWalk = MessageObjectPool<G2C_ObjectWalk>.Rent();
            g2C_ObjectWalk.AutoReturn = autoReturn;
            
            if (!autoReturn)
            {
                g2C_ObjectWalk.SetIsPool(false);
            }
            
            return g2C_ObjectWalk;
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
            ObjectId = default;
            Direction = default;
            PosX = default;
            PosY = default;
            MessageObjectPool<G2C_ObjectWalk>.Return(this);
        }
        public uint OpCode() { return OuterOpcode.G2C_ObjectWalk; } 
        [ProtoIgnore]
        public int RouteType => Fantasy.RoamingType.MapRoamingType;
        [ProtoMember(1)]
        public uint ObjectId { get; set; }
        [ProtoMember(2)]
        public uint Direction { get; set; }
        [ProtoMember(3)]
        public int PosX { get; set; }
        [ProtoMember(4)]
        public int PosY { get; set; }
    }
    /// <summary>
    /// 对象奔跑
    /// </summary>
    [Serializable]
    [ProtoContract]
    public partial class G2C_ObjectRun : AMessage, IRoamingMessage
    {
        public static G2C_ObjectRun Create(bool autoReturn = true)
        {
            var g2C_ObjectRun = MessageObjectPool<G2C_ObjectRun>.Rent();
            g2C_ObjectRun.AutoReturn = autoReturn;
            
            if (!autoReturn)
            {
                g2C_ObjectRun.SetIsPool(false);
            }
            
            return g2C_ObjectRun;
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
            ObjectId = default;
            Direction = default;
            PosX = default;
            PosY = default;
            MessageObjectPool<G2C_ObjectRun>.Return(this);
        }
        public uint OpCode() { return OuterOpcode.G2C_ObjectRun; } 
        [ProtoIgnore]
        public int RouteType => Fantasy.RoamingType.MapRoamingType;
        [ProtoMember(1)]
        public uint ObjectId { get; set; }
        [ProtoMember(2)]
        public uint Direction { get; set; }
        [ProtoMember(3)]
        public int PosX { get; set; }
        [ProtoMember(4)]
        public int PosY { get; set; }
    }
    /// <summary>
    /// 对象攻击
    /// </summary>
    [Serializable]
    [ProtoContract]
    public partial class G2C_ObjectAttack : AMessage, IRoamingMessage
    {
        public static G2C_ObjectAttack Create(bool autoReturn = true)
        {
            var g2C_ObjectAttack = MessageObjectPool<G2C_ObjectAttack>.Rent();
            g2C_ObjectAttack.AutoReturn = autoReturn;
            
            if (!autoReturn)
            {
                g2C_ObjectAttack.SetIsPool(false);
            }
            
            return g2C_ObjectAttack;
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
            ObjectId = default;
            Direction = default;
            PosX = default;
            PosY = default;
            SpellId = default;
            MessageObjectPool<G2C_ObjectAttack>.Return(this);
        }
        public uint OpCode() { return OuterOpcode.G2C_ObjectAttack; } 
        [ProtoIgnore]
        public int RouteType => Fantasy.RoamingType.MapRoamingType;
        [ProtoMember(1)]
        public uint ObjectId { get; set; }
        [ProtoMember(2)]
        public uint Direction { get; set; }
        [ProtoMember(3)]
        public int PosX { get; set; }
        [ProtoMember(4)]
        public int PosY { get; set; }
        [ProtoMember(5)]
        public uint SpellId { get; set; }
    }
    /// <summary>
    /// 受击
    /// </summary>
    [Serializable]
    [ProtoContract]
    public partial class G2C_ObjectStruck : AMessage, IRoamingMessage
    {
        public static G2C_ObjectStruck Create(bool autoReturn = true)
        {
            var g2C_ObjectStruck = MessageObjectPool<G2C_ObjectStruck>.Rent();
            g2C_ObjectStruck.AutoReturn = autoReturn;
            
            if (!autoReturn)
            {
                g2C_ObjectStruck.SetIsPool(false);
            }
            
            return g2C_ObjectStruck;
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
            ObjectId = default;
            AttackerId = default;
            Direction = default;
            Hp = default;
            MessageObjectPool<G2C_ObjectStruck>.Return(this);
        }
        public uint OpCode() { return OuterOpcode.G2C_ObjectStruck; } 
        [ProtoIgnore]
        public int RouteType => Fantasy.RoamingType.MapRoamingType;
        [ProtoMember(1)]
        public uint ObjectId { get; set; }
        [ProtoMember(2)]
        public uint AttackerId { get; set; }
        [ProtoMember(3)]
        public uint Direction { get; set; }
        [ProtoMember(4)]
        public uint Hp { get; set; }
    }
    /// <summary>
    /// 对象死亡
    /// </summary>
    [Serializable]
    [ProtoContract]
    public partial class G2C_ObjectDied : AMessage, IRoamingMessage
    {
        public static G2C_ObjectDied Create(bool autoReturn = true)
        {
            var g2C_ObjectDied = MessageObjectPool<G2C_ObjectDied>.Rent();
            g2C_ObjectDied.AutoReturn = autoReturn;
            
            if (!autoReturn)
            {
                g2C_ObjectDied.SetIsPool(false);
            }
            
            return g2C_ObjectDied;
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
            ObjectId = default;
            Direction = default;
            PosX = default;
            PosY = default;
            MessageObjectPool<G2C_ObjectDied>.Return(this);
        }
        public uint OpCode() { return OuterOpcode.G2C_ObjectDied; } 
        [ProtoIgnore]
        public int RouteType => Fantasy.RoamingType.MapRoamingType;
        [ProtoMember(1)]
        public uint ObjectId { get; set; }
        [ProtoMember(2)]
        public uint Direction { get; set; }
        [ProtoMember(3)]
        public int PosX { get; set; }
        [ProtoMember(4)]
        public int PosY { get; set; }
    }
    /// <summary>
    /// 物品实例
    /// </summary>
    [Serializable]
    [ProtoContract]
    public partial class ItemInstanceData : AMessage, IDisposable
    {
        public static ItemInstanceData Create(bool autoReturn = true)
        {
            var itemInstanceData = MessageObjectPool<ItemInstanceData>.Rent();
            itemInstanceData.AutoReturn = autoReturn;
            
            if (!autoReturn)
            {
                itemInstanceData.SetIsPool(false);
            }
            
            return itemInstanceData;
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
            UniqueId = default;
            ItemInfoId = default;
            Count = default;
            Slot = default;
            Durability = default;
            MessageObjectPool<ItemInstanceData>.Return(this);
        }
        [ProtoMember(1)]
        public long UniqueId { get; set; }
        [ProtoMember(2)]
        public uint ItemInfoId { get; set; }
        [ProtoMember(3)]
        public uint Count { get; set; }
        [ProtoMember(4)]
        public uint Slot { get; set; }
        [ProtoMember(5)]
        public uint Durability { get; set; }
    }
    /// <summary>
    /// 背包刷新
    /// </summary>
    [Serializable]
    [ProtoContract]
    public partial class G2C_InventoryRefresh : AMessage, IRoamingMessage
    {
        public static G2C_InventoryRefresh Create(bool autoReturn = true)
        {
            var g2C_InventoryRefresh = MessageObjectPool<G2C_InventoryRefresh>.Rent();
            g2C_InventoryRefresh.AutoReturn = autoReturn;
            
            if (!autoReturn)
            {
                g2C_InventoryRefresh.SetIsPool(false);
            }
            
            return g2C_InventoryRefresh;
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
            foreach (var __t in Items) __t.Dispose();
            Items.Clear();
            MessageObjectPool<G2C_InventoryRefresh>.Return(this);
        }
        public uint OpCode() { return OuterOpcode.G2C_InventoryRefresh; } 
        [ProtoIgnore]
        public int RouteType => Fantasy.RoamingType.MapRoamingType;
        [ProtoMember(1)]
        public List<ItemInstanceData> Items { get; set; } = new List<ItemInstanceData>();
    }
    /// <summary>
    /// 技能信息
    /// </summary>
    [Serializable]
    [ProtoContract]
    public partial class SkillInfoData : AMessage, IDisposable
    {
        public static SkillInfoData Create(bool autoReturn = true)
        {
            var skillInfoData = MessageObjectPool<SkillInfoData>.Rent();
            skillInfoData.AutoReturn = autoReturn;
            
            if (!autoReturn)
            {
                skillInfoData.SetIsPool(false);
            }
            
            return skillInfoData;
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
            SkillId = default;
            Level = default;
            MessageObjectPool<SkillInfoData>.Return(this);
        }
        [ProtoMember(1)]
        public uint SkillId { get; set; }
        [ProtoMember(2)]
        public uint Level { get; set; }
    }
    /// <summary>
    /// 技能列表推送
    /// </summary>
    [Serializable]
    [ProtoContract]
    public partial class G2C_SkillList : AMessage, IRoamingMessage
    {
        public static G2C_SkillList Create(bool autoReturn = true)
        {
            var g2C_SkillList = MessageObjectPool<G2C_SkillList>.Rent();
            g2C_SkillList.AutoReturn = autoReturn;
            
            if (!autoReturn)
            {
                g2C_SkillList.SetIsPool(false);
            }
            
            return g2C_SkillList;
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
            foreach (var __t in Skills) __t.Dispose();
            Skills.Clear();
            MessageObjectPool<G2C_SkillList>.Return(this);
        }
        public uint OpCode() { return OuterOpcode.G2C_SkillList; } 
        [ProtoIgnore]
        public int RouteType => Fantasy.RoamingType.MapRoamingType;
        [ProtoMember(1)]
        public List<SkillInfoData> Skills { get; set; } = new List<SkillInfoData>();
    }
    /// <summary>
    /// 聊天消息
    /// </summary>
    [Serializable]
    [ProtoContract]
    public partial class G2C_Chat : AMessage, IRoamingMessage
    {
        public static G2C_Chat Create(bool autoReturn = true)
        {
            var g2C_Chat = MessageObjectPool<G2C_Chat>.Rent();
            g2C_Chat.AutoReturn = autoReturn;
            
            if (!autoReturn)
            {
                g2C_Chat.SetIsPool(false);
            }
            
            return g2C_Chat;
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
            ChatType = default;
            Name = default;
            Message = default;
            MessageObjectPool<G2C_Chat>.Return(this);
        }
        public uint OpCode() { return OuterOpcode.G2C_Chat; } 
        [ProtoIgnore]
        public int RouteType => Fantasy.RoamingType.MapRoamingType;
        [ProtoMember(1)]
        public uint ChatType { get; set; }
        [ProtoMember(2)]
        public string Name { get; set; }
        [ProtoMember(3)]
        public string Message { get; set; }
    }
    /// <summary>
    /// 组队信息
    /// </summary>
    [Serializable]
    [ProtoContract]
    public partial class GroupMemberData : AMessage, IDisposable
    {
        public static GroupMemberData Create(bool autoReturn = true)
        {
            var groupMemberData = MessageObjectPool<GroupMemberData>.Rent();
            groupMemberData.AutoReturn = autoReturn;
            
            if (!autoReturn)
            {
                groupMemberData.SetIsPool(false);
            }
            
            return groupMemberData;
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
            Name = default;
            Level = default;
            Hp = default;
            MaxHp = default;
            MessageObjectPool<GroupMemberData>.Return(this);
        }
        [ProtoMember(1)]
        public long CharacterId { get; set; }
        [ProtoMember(2)]
        public string Name { get; set; }
        [ProtoMember(3)]
        public uint Level { get; set; }
        [ProtoMember(4)]
        public uint Hp { get; set; }
        [ProtoMember(5)]
        public uint MaxHp { get; set; }
    }
    [Serializable]
    [ProtoContract]
    public partial class G2C_GroupUpdate : AMessage, IRoamingMessage
    {
        public static G2C_GroupUpdate Create(bool autoReturn = true)
        {
            var g2C_GroupUpdate = MessageObjectPool<G2C_GroupUpdate>.Rent();
            g2C_GroupUpdate.AutoReturn = autoReturn;
            
            if (!autoReturn)
            {
                g2C_GroupUpdate.SetIsPool(false);
            }
            
            return g2C_GroupUpdate;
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
            LeaderId = default;
            foreach (var __t in Members) __t.Dispose();
            Members.Clear();
            MessageObjectPool<G2C_GroupUpdate>.Return(this);
        }
        public uint OpCode() { return OuterOpcode.G2C_GroupUpdate; } 
        [ProtoIgnore]
        public int RouteType => Fantasy.RoamingType.MapRoamingType;
        [ProtoMember(1)]
        public uint GroupId { get; set; }
        [ProtoMember(2)]
        public long LeaderId { get; set; }
        [ProtoMember(3)]
        public List<GroupMemberData> Members { get; set; } = new List<GroupMemberData>();
    }
    /// <summary>
    /// 行会信息
    /// </summary>
    [Serializable]
    [ProtoContract]
    public partial class G2C_GuildInfo : AMessage, IRoamingMessage
    {
        public static G2C_GuildInfo Create(bool autoReturn = true)
        {
            var g2C_GuildInfo = MessageObjectPool<G2C_GuildInfo>.Rent();
            g2C_GuildInfo.AutoReturn = autoReturn;
            
            if (!autoReturn)
            {
                g2C_GuildInfo.SetIsPool(false);
            }
            
            return g2C_GuildInfo;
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
            Members.Clear();
            MessageObjectPool<G2C_GuildInfo>.Return(this);
        }
        public uint OpCode() { return OuterOpcode.G2C_GuildInfo; } 
        [ProtoIgnore]
        public int RouteType => Fantasy.RoamingType.MapRoamingType;
        [ProtoMember(1)]
        public long GuildId { get; set; }
        [ProtoMember(2)]
        public string GuildName { get; set; }
        [ProtoMember(3)]
        public string Notice { get; set; }
        [ProtoMember(4)]
        public List<string> Members { get; set; } = new List<string>();
    }
    [Serializable]
    [ProtoContract]
    public partial class C2M_Walk : AMessage, IRoamingMessage
    {
        public static C2M_Walk Create(bool autoReturn = true)
        {
            var c2M_Walk = MessageObjectPool<C2M_Walk>.Rent();
            c2M_Walk.AutoReturn = autoReturn;
            
            if (!autoReturn)
            {
                c2M_Walk.SetIsPool(false);
            }
            
            return c2M_Walk;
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
            Direction = default;
            MessageObjectPool<C2M_Walk>.Return(this);
        }
        public uint OpCode() { return OuterOpcode.C2M_Walk; } 
        [ProtoIgnore]
        public int RouteType => Fantasy.RoamingType.MapRoamingType;
        [ProtoMember(1)]
        public uint Direction { get; set; }
    }
    [Serializable]
    [ProtoContract]
    public partial class C2M_Run : AMessage, IRoamingMessage
    {
        public static C2M_Run Create(bool autoReturn = true)
        {
            var c2M_Run = MessageObjectPool<C2M_Run>.Rent();
            c2M_Run.AutoReturn = autoReturn;
            
            if (!autoReturn)
            {
                c2M_Run.SetIsPool(false);
            }
            
            return c2M_Run;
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
            Direction = default;
            MessageObjectPool<C2M_Run>.Return(this);
        }
        public uint OpCode() { return OuterOpcode.C2M_Run; } 
        [ProtoIgnore]
        public int RouteType => Fantasy.RoamingType.MapRoamingType;
        [ProtoMember(1)]
        public uint Direction { get; set; }
    }
    [Serializable]
    [ProtoContract]
    public partial class C2M_Turn : AMessage, IRoamingMessage
    {
        public static C2M_Turn Create(bool autoReturn = true)
        {
            var c2M_Turn = MessageObjectPool<C2M_Turn>.Rent();
            c2M_Turn.AutoReturn = autoReturn;
            
            if (!autoReturn)
            {
                c2M_Turn.SetIsPool(false);
            }
            
            return c2M_Turn;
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
            Direction = default;
            MessageObjectPool<C2M_Turn>.Return(this);
        }
        public uint OpCode() { return OuterOpcode.C2M_Turn; } 
        [ProtoIgnore]
        public int RouteType => Fantasy.RoamingType.MapRoamingType;
        [ProtoMember(1)]
        public uint Direction { get; set; }
    }
    [Serializable]
    [ProtoContract]
    public partial class C2M_Attack : AMessage, IRoamingMessage
    {
        public static C2M_Attack Create(bool autoReturn = true)
        {
            var c2M_Attack = MessageObjectPool<C2M_Attack>.Rent();
            c2M_Attack.AutoReturn = autoReturn;
            
            if (!autoReturn)
            {
                c2M_Attack.SetIsPool(false);
            }
            
            return c2M_Attack;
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
            Direction = default;
            SpellId = default;
            MessageObjectPool<C2M_Attack>.Return(this);
        }
        public uint OpCode() { return OuterOpcode.C2M_Attack; } 
        [ProtoIgnore]
        public int RouteType => Fantasy.RoamingType.MapRoamingType;
        [ProtoMember(1)]
        public uint Direction { get; set; }
        [ProtoMember(2)]
        public uint SpellId { get; set; }
    }
    [Serializable]
    [ProtoContract]
    public partial class C2M_PickupItem : AMessage, IRoamingMessage
    {
        public static C2M_PickupItem Create(bool autoReturn = true)
        {
            var c2M_PickupItem = MessageObjectPool<C2M_PickupItem>.Rent();
            c2M_PickupItem.AutoReturn = autoReturn;
            
            if (!autoReturn)
            {
                c2M_PickupItem.SetIsPool(false);
            }
            
            return c2M_PickupItem;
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
            ObjectId = default;
            MessageObjectPool<C2M_PickupItem>.Return(this);
        }
        public uint OpCode() { return OuterOpcode.C2M_PickupItem; } 
        [ProtoIgnore]
        public int RouteType => Fantasy.RoamingType.MapRoamingType;
        [ProtoMember(1)]
        public uint ObjectId { get; set; }
    }
    [Serializable]
    [ProtoContract]
    public partial class C2M_UseItem : AMessage, IRoamingMessage
    {
        public static C2M_UseItem Create(bool autoReturn = true)
        {
            var c2M_UseItem = MessageObjectPool<C2M_UseItem>.Rent();
            c2M_UseItem.AutoReturn = autoReturn;
            
            if (!autoReturn)
            {
                c2M_UseItem.SetIsPool(false);
            }
            
            return c2M_UseItem;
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
            UniqueId = default;
            MessageObjectPool<C2M_UseItem>.Return(this);
        }
        public uint OpCode() { return OuterOpcode.C2M_UseItem; } 
        [ProtoIgnore]
        public int RouteType => Fantasy.RoamingType.MapRoamingType;
        [ProtoMember(1)]
        public long UniqueId { get; set; }
    }
    [Serializable]
    [ProtoContract]
    public partial class C2M_EquipItem : AMessage, IRoamingMessage
    {
        public static C2M_EquipItem Create(bool autoReturn = true)
        {
            var c2M_EquipItem = MessageObjectPool<C2M_EquipItem>.Rent();
            c2M_EquipItem.AutoReturn = autoReturn;
            
            if (!autoReturn)
            {
                c2M_EquipItem.SetIsPool(false);
            }
            
            return c2M_EquipItem;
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
            UniqueId = default;
            Slot = default;
            MessageObjectPool<C2M_EquipItem>.Return(this);
        }
        public uint OpCode() { return OuterOpcode.C2M_EquipItem; } 
        [ProtoIgnore]
        public int RouteType => Fantasy.RoamingType.MapRoamingType;
        [ProtoMember(1)]
        public long UniqueId { get; set; }
        [ProtoMember(2)]
        public uint Slot { get; set; }
    }
    [Serializable]
    [ProtoContract]
    public partial class C2M_GroupInvite : AMessage, IRoamingRequest
    {
        public static C2M_GroupInvite Create(bool autoReturn = true)
        {
            var c2M_GroupInvite = MessageObjectPool<C2M_GroupInvite>.Rent();
            c2M_GroupInvite.AutoReturn = autoReturn;
            
            if (!autoReturn)
            {
                c2M_GroupInvite.SetIsPool(false);
            }
            
            return c2M_GroupInvite;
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
            TargetCharacterId = default;
            MessageObjectPool<C2M_GroupInvite>.Return(this);
        }
        public uint OpCode() { return OuterOpcode.C2M_GroupInvite; } 
        [ProtoIgnore]
        public M2C_GroupInviteResponse ResponseType { get; set; }
        [ProtoIgnore]
        public int RouteType => Fantasy.RoamingType.MapRoamingType;
        [ProtoMember(1)]
        public long TargetCharacterId { get; set; }
    }
    [Serializable]
    [ProtoContract]
    public partial class M2C_GroupInviteResponse : AMessage, IRoamingResponse
    {
        public static M2C_GroupInviteResponse Create(bool autoReturn = true)
        {
            var m2C_GroupInviteResponse = MessageObjectPool<M2C_GroupInviteResponse>.Rent();
            m2C_GroupInviteResponse.AutoReturn = autoReturn;
            
            if (!autoReturn)
            {
                m2C_GroupInviteResponse.SetIsPool(false);
            }
            
            return m2C_GroupInviteResponse;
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
            ErrorCode = 0;
            GroupId = default;
            MessageObjectPool<M2C_GroupInviteResponse>.Return(this);
        }
        public uint OpCode() { return OuterOpcode.M2C_GroupInviteResponse; } 
        [ProtoMember(2)]
        public uint ErrorCode { get; set; }
        [ProtoMember(1)]
        public uint GroupId { get; set; }
    }
    [Serializable]
    [ProtoContract]
    public partial class C2M_GuildCreate : AMessage, IRoamingRequest
    {
        public static C2M_GuildCreate Create(bool autoReturn = true)
        {
            var c2M_GuildCreate = MessageObjectPool<C2M_GuildCreate>.Rent();
            c2M_GuildCreate.AutoReturn = autoReturn;
            
            if (!autoReturn)
            {
                c2M_GuildCreate.SetIsPool(false);
            }
            
            return c2M_GuildCreate;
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
            GuildName = default;
            MessageObjectPool<C2M_GuildCreate>.Return(this);
        }
        public uint OpCode() { return OuterOpcode.C2M_GuildCreate; } 
        [ProtoIgnore]
        public M2C_GuildCreateResponse ResponseType { get; set; }
        [ProtoIgnore]
        public int RouteType => Fantasy.RoamingType.MapRoamingType;
        [ProtoMember(1)]
        public string GuildName { get; set; }
    }
    [Serializable]
    [ProtoContract]
    public partial class M2C_GuildCreateResponse : AMessage, IRoamingResponse
    {
        public static M2C_GuildCreateResponse Create(bool autoReturn = true)
        {
            var m2C_GuildCreateResponse = MessageObjectPool<M2C_GuildCreateResponse>.Rent();
            m2C_GuildCreateResponse.AutoReturn = autoReturn;
            
            if (!autoReturn)
            {
                m2C_GuildCreateResponse.SetIsPool(false);
            }
            
            return m2C_GuildCreateResponse;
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
            ErrorCode = 0;
            GuildId = default;
            GuildName = default;
            MessageObjectPool<M2C_GuildCreateResponse>.Return(this);
        }
        public uint OpCode() { return OuterOpcode.M2C_GuildCreateResponse; } 
        [ProtoMember(3)]
        public uint ErrorCode { get; set; }
        [ProtoMember(1)]
        public long GuildId { get; set; }
        [ProtoMember(2)]
        public string GuildName { get; set; }
    }
    [Serializable]
    [ProtoContract]
    public partial class C2G_Chat : AMessage, IMessage
    {
        public static C2G_Chat Create(bool autoReturn = true)
        {
            var c2G_Chat = MessageObjectPool<C2G_Chat>.Rent();
            c2G_Chat.AutoReturn = autoReturn;
            
            if (!autoReturn)
            {
                c2G_Chat.SetIsPool(false);
            }
            
            return c2G_Chat;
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
            ChatType = default;
            Message = default;
            MessageObjectPool<C2G_Chat>.Return(this);
        }
        public uint OpCode() { return OuterOpcode.C2G_Chat; } 
        [ProtoMember(1)]
        public uint ChatType { get; set; }
        [ProtoMember(2)]
        public string Message { get; set; }
    }
    [Serializable]
    [ProtoContract]
    public partial class C2G_GroupInviteRequest : AMessage, IRequest
    {
        public static C2G_GroupInviteRequest Create(bool autoReturn = true)
        {
            var c2G_GroupInviteRequest = MessageObjectPool<C2G_GroupInviteRequest>.Rent();
            c2G_GroupInviteRequest.AutoReturn = autoReturn;
            
            if (!autoReturn)
            {
                c2G_GroupInviteRequest.SetIsPool(false);
            }
            
            return c2G_GroupInviteRequest;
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
            TargetCharacterId = default;
            MessageObjectPool<C2G_GroupInviteRequest>.Return(this);
        }
        public uint OpCode() { return OuterOpcode.C2G_GroupInviteRequest; } 
        [ProtoIgnore]
        public G2C_GroupInviteResponse ResponseType { get; set; }
        [ProtoMember(1)]
        public long TargetCharacterId { get; set; }
    }
    [Serializable]
    [ProtoContract]
    public partial class G2C_GroupInviteResponse : AMessage, IResponse
    {
        public static G2C_GroupInviteResponse Create(bool autoReturn = true)
        {
            var g2C_GroupInviteResponse = MessageObjectPool<G2C_GroupInviteResponse>.Rent();
            g2C_GroupInviteResponse.AutoReturn = autoReturn;
            
            if (!autoReturn)
            {
                g2C_GroupInviteResponse.SetIsPool(false);
            }
            
            return g2C_GroupInviteResponse;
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
            ErrorCode = 0;
            GroupId = default;
            MessageObjectPool<G2C_GroupInviteResponse>.Return(this);
        }
        public uint OpCode() { return OuterOpcode.G2C_GroupInviteResponse; } 
        [ProtoMember(2)]
        public uint ErrorCode { get; set; }
        [ProtoMember(1)]
        public uint GroupId { get; set; }
    }
    [Serializable]
    [ProtoContract]
    public partial class C2G_GroupLeaveRequest : AMessage, IRequest
    {
        public static C2G_GroupLeaveRequest Create(bool autoReturn = true)
        {
            var c2G_GroupLeaveRequest = MessageObjectPool<C2G_GroupLeaveRequest>.Rent();
            c2G_GroupLeaveRequest.AutoReturn = autoReturn;
            
            if (!autoReturn)
            {
                c2G_GroupLeaveRequest.SetIsPool(false);
            }
            
            return c2G_GroupLeaveRequest;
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
            MessageObjectPool<C2G_GroupLeaveRequest>.Return(this);
        }
        public uint OpCode() { return OuterOpcode.C2G_GroupLeaveRequest; } 
        [ProtoIgnore]
        public G2C_GroupLeaveResponse ResponseType { get; set; }
    }
    [Serializable]
    [ProtoContract]
    public partial class G2C_GroupLeaveResponse : AMessage, IResponse
    {
        public static G2C_GroupLeaveResponse Create(bool autoReturn = true)
        {
            var g2C_GroupLeaveResponse = MessageObjectPool<G2C_GroupLeaveResponse>.Rent();
            g2C_GroupLeaveResponse.AutoReturn = autoReturn;
            
            if (!autoReturn)
            {
                g2C_GroupLeaveResponse.SetIsPool(false);
            }
            
            return g2C_GroupLeaveResponse;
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
            ErrorCode = 0;
            MessageObjectPool<G2C_GroupLeaveResponse>.Return(this);
        }
        public uint OpCode() { return OuterOpcode.G2C_GroupLeaveResponse; } 
        [ProtoMember(1)]
        public uint ErrorCode { get; set; }
    }
    [Serializable]
    [ProtoContract]
    public partial class C2G_GuildCreateRequest : AMessage, IRequest
    {
        public static C2G_GuildCreateRequest Create(bool autoReturn = true)
        {
            var c2G_GuildCreateRequest = MessageObjectPool<C2G_GuildCreateRequest>.Rent();
            c2G_GuildCreateRequest.AutoReturn = autoReturn;
            
            if (!autoReturn)
            {
                c2G_GuildCreateRequest.SetIsPool(false);
            }
            
            return c2G_GuildCreateRequest;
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
            GuildName = default;
            MessageObjectPool<C2G_GuildCreateRequest>.Return(this);
        }
        public uint OpCode() { return OuterOpcode.C2G_GuildCreateRequest; } 
        [ProtoIgnore]
        public G2C_GuildCreateResponse ResponseType { get; set; }
        [ProtoMember(1)]
        public string GuildName { get; set; }
    }
    [Serializable]
    [ProtoContract]
    public partial class G2C_GuildCreateResponse : AMessage, IResponse
    {
        public static G2C_GuildCreateResponse Create(bool autoReturn = true)
        {
            var g2C_GuildCreateResponse = MessageObjectPool<G2C_GuildCreateResponse>.Rent();
            g2C_GuildCreateResponse.AutoReturn = autoReturn;
            
            if (!autoReturn)
            {
                g2C_GuildCreateResponse.SetIsPool(false);
            }
            
            return g2C_GuildCreateResponse;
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
            ErrorCode = 0;
            GuildId = default;
            GuildName = default;
            MessageObjectPool<G2C_GuildCreateResponse>.Return(this);
        }
        public uint OpCode() { return OuterOpcode.G2C_GuildCreateResponse; } 
        [ProtoMember(3)]
        public uint ErrorCode { get; set; }
        [ProtoMember(1)]
        public long GuildId { get; set; }
        [ProtoMember(2)]
        public string GuildName { get; set; }
    }
    [Serializable]
    [ProtoContract]
    public partial class C2G_GuildJoinRequest : AMessage, IRequest
    {
        public static C2G_GuildJoinRequest Create(bool autoReturn = true)
        {
            var c2G_GuildJoinRequest = MessageObjectPool<C2G_GuildJoinRequest>.Rent();
            c2G_GuildJoinRequest.AutoReturn = autoReturn;
            
            if (!autoReturn)
            {
                c2G_GuildJoinRequest.SetIsPool(false);
            }
            
            return c2G_GuildJoinRequest;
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
            MessageObjectPool<C2G_GuildJoinRequest>.Return(this);
        }
        public uint OpCode() { return OuterOpcode.C2G_GuildJoinRequest; } 
        [ProtoIgnore]
        public G2C_GuildJoinResponse ResponseType { get; set; }
        [ProtoMember(1)]
        public long GuildId { get; set; }
    }
    [Serializable]
    [ProtoContract]
    public partial class G2C_GuildJoinResponse : AMessage, IResponse
    {
        public static G2C_GuildJoinResponse Create(bool autoReturn = true)
        {
            var g2C_GuildJoinResponse = MessageObjectPool<G2C_GuildJoinResponse>.Rent();
            g2C_GuildJoinResponse.AutoReturn = autoReturn;
            
            if (!autoReturn)
            {
                g2C_GuildJoinResponse.SetIsPool(false);
            }
            
            return g2C_GuildJoinResponse;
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
            ErrorCode = 0;
            MessageObjectPool<G2C_GuildJoinResponse>.Return(this);
        }
        public uint OpCode() { return OuterOpcode.G2C_GuildJoinResponse; } 
        [ProtoMember(1)]
        public uint ErrorCode { get; set; }
    }
    /// <summary>
    /// 进入游戏（Gate 校验 Token 并建立 Map Roaming）
    /// </summary>
    [Serializable]
    [ProtoContract]
    public partial class C2G_EnterGameRequest : AMessage, IRequest
    {
        public static C2G_EnterGameRequest Create(bool autoReturn = true)
        {
            var c2G_EnterGameRequest = MessageObjectPool<C2G_EnterGameRequest>.Rent();
            c2G_EnterGameRequest.AutoReturn = autoReturn;
            
            if (!autoReturn)
            {
                c2G_EnterGameRequest.SetIsPool(false);
            }
            
            return c2G_EnterGameRequest;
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
            Token = default;
            CharacterId = default;
            MessageObjectPool<C2G_EnterGameRequest>.Return(this);
        }
        public uint OpCode() { return OuterOpcode.C2G_EnterGameRequest; } 
        [ProtoIgnore]
        public G2C_EnterGameResponse ResponseType { get; set; }
        [ProtoMember(1)]
        public string Token { get; set; }
        [ProtoMember(2)]
        public long CharacterId { get; set; }
    }
    [Serializable]
    [ProtoContract]
    public partial class G2C_EnterGameResponse : AMessage, IResponse
    {
        public static G2C_EnterGameResponse Create(bool autoReturn = true)
        {
            var g2C_EnterGameResponse = MessageObjectPool<G2C_EnterGameResponse>.Rent();
            g2C_EnterGameResponse.AutoReturn = autoReturn;
            
            if (!autoReturn)
            {
                g2C_EnterGameResponse.SetIsPool(false);
            }
            
            return g2C_EnterGameResponse;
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
            ErrorCode = 0;
            CharacterId = default;
            CharacterName = default;
            MapId = default;
            PosX = default;
            PosY = default;
            Direction = default;
            Level = default;
            CharClass = default;
            Hp = default;
            MaxHp = default;
            Mp = default;
            MaxMp = default;
            MessageObjectPool<G2C_EnterGameResponse>.Return(this);
        }
        public uint OpCode() { return OuterOpcode.G2C_EnterGameResponse; } 
        [ProtoMember(13)]
        public uint ErrorCode { get; set; }
        [ProtoMember(1)]
        public long CharacterId { get; set; }
        [ProtoMember(2)]
        public string CharacterName { get; set; }
        [ProtoMember(3)]
        public uint MapId { get; set; }
        [ProtoMember(4)]
        public int PosX { get; set; }
        [ProtoMember(5)]
        public int PosY { get; set; }
        [ProtoMember(6)]
        public uint Direction { get; set; }
        [ProtoMember(7)]
        public uint Level { get; set; }
        [ProtoMember(8)]
        public uint CharClass { get; set; }
        [ProtoMember(9)]
        public uint Hp { get; set; }
        [ProtoMember(10)]
        public uint MaxHp { get; set; }
        [ProtoMember(11)]
        public uint Mp { get; set; }
        [ProtoMember(12)]
        public uint MaxMp { get; set; }
    }
    /// <summary>
    /// 客户端心跳
    /// </summary>
    [Serializable]
    [ProtoContract]
    public partial class C2G_Heartbeat : AMessage, IMessage
    {
        public static C2G_Heartbeat Create(bool autoReturn = true)
        {
            var c2G_Heartbeat = MessageObjectPool<C2G_Heartbeat>.Rent();
            c2G_Heartbeat.AutoReturn = autoReturn;
            
            if (!autoReturn)
            {
                c2G_Heartbeat.SetIsPool(false);
            }
            
            return c2G_Heartbeat;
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
            Timestamp = default;
            MessageObjectPool<C2G_Heartbeat>.Return(this);
        }
        public uint OpCode() { return OuterOpcode.C2G_Heartbeat; } 
        [ProtoMember(1)]
        public long Timestamp { get; set; }
    }
    [Serializable]
    [ProtoContract]
    public partial class C2A_RegisterRequest : AMessage, IRequest
    {
        public static C2A_RegisterRequest Create(bool autoReturn = true)
        {
            var c2A_RegisterRequest = MessageObjectPool<C2A_RegisterRequest>.Rent();
            c2A_RegisterRequest.AutoReturn = autoReturn;
            
            if (!autoReturn)
            {
                c2A_RegisterRequest.SetIsPool(false);
            }
            
            return c2A_RegisterRequest;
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
            UserName = default;
            Password = default;
            MessageObjectPool<C2A_RegisterRequest>.Return(this);
        }
        public uint OpCode() { return OuterOpcode.C2A_RegisterRequest; } 
        [ProtoIgnore]
        public A2C_RegisterResponse ResponseType { get; set; }
        [ProtoMember(1)]
        public string UserName { get; set; }
        [ProtoMember(2)]
        public string Password { get; set; }
    }
    [Serializable]
    [ProtoContract]
    public partial class A2C_RegisterResponse : AMessage, IResponse
    {
        public static A2C_RegisterResponse Create(bool autoReturn = true)
        {
            var a2C_RegisterResponse = MessageObjectPool<A2C_RegisterResponse>.Rent();
            a2C_RegisterResponse.AutoReturn = autoReturn;
            
            if (!autoReturn)
            {
                a2C_RegisterResponse.SetIsPool(false);
            }
            
            return a2C_RegisterResponse;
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
            ErrorCode = 0;
            MessageObjectPool<A2C_RegisterResponse>.Return(this);
        }
        public uint OpCode() { return OuterOpcode.A2C_RegisterResponse; } 
        [ProtoMember(1)]
        public uint ErrorCode { get; set; }
    }
    [Serializable]
    [ProtoContract]
    public partial class C2A_LoginRequest : AMessage, IRequest
    {
        public static C2A_LoginRequest Create(bool autoReturn = true)
        {
            var c2A_LoginRequest = MessageObjectPool<C2A_LoginRequest>.Rent();
            c2A_LoginRequest.AutoReturn = autoReturn;
            
            if (!autoReturn)
            {
                c2A_LoginRequest.SetIsPool(false);
            }
            
            return c2A_LoginRequest;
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
            UserName = default;
            Password = default;
            LoginType = default;
            MessageObjectPool<C2A_LoginRequest>.Return(this);
        }
        public uint OpCode() { return OuterOpcode.C2A_LoginRequest; } 
        [ProtoIgnore]
        public A2C_LoginResponse ResponseType { get; set; }
        [ProtoMember(1)]
        public string UserName { get; set; }
        [ProtoMember(2)]
        public string Password { get; set; }
        [ProtoMember(3)]
        public uint LoginType { get; set; }
    }
    [Serializable]
    [ProtoContract]
    public partial class A2C_LoginResponse : AMessage, IResponse
    {
        public static A2C_LoginResponse Create(bool autoReturn = true)
        {
            var a2C_LoginResponse = MessageObjectPool<A2C_LoginResponse>.Rent();
            a2C_LoginResponse.AutoReturn = autoReturn;
            
            if (!autoReturn)
            {
                a2C_LoginResponse.SetIsPool(false);
            }
            
            return a2C_LoginResponse;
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
            ErrorCode = 0;
            Token = default;
            GateAddress = default;
            GatePort = default;
            AccountId = default;
            MessageObjectPool<A2C_LoginResponse>.Return(this);
        }
        public uint OpCode() { return OuterOpcode.A2C_LoginResponse; } 
        [ProtoMember(5)]
        public uint ErrorCode { get; set; }
        [ProtoMember(1)]
        public string Token { get; set; }
        [ProtoMember(2)]
        public string GateAddress { get; set; }
        [ProtoMember(3)]
        public uint GatePort { get; set; }
        [ProtoMember(4)]
        public long AccountId { get; set; }
    }
    [Serializable]
    [ProtoContract]
    public partial class G2C_LoginMessage : AMessage, IMessage
    {
        public static G2C_LoginMessage Create(bool autoReturn = true)
        {
            var g2C_LoginMessage = MessageObjectPool<G2C_LoginMessage>.Rent();
            g2C_LoginMessage.AutoReturn = autoReturn;
            
            if (!autoReturn)
            {
                g2C_LoginMessage.SetIsPool(false);
            }
            
            return g2C_LoginMessage;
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
            Msg = default;
            GateAddress = default;
            GatePort = default;
            MessageObjectPool<G2C_LoginMessage>.Return(this);
        }
        public uint OpCode() { return OuterOpcode.G2C_LoginMessage; } 
        [ProtoMember(1)]
        public string Msg { get; set; }
        [ProtoMember(2)]
        public string GateAddress { get; set; }
        [ProtoMember(3)]
        public uint GatePort { get; set; }
    }
}