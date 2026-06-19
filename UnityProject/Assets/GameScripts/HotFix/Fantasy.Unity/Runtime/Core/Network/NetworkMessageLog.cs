using System;
using Fantasy.Network.Interface;
using Fantasy.PacketParser.Interface;

namespace Fantasy.Network
{
    /// <summary>
    /// 网络框架层协议收发日志（Session 统一入口）。
    /// 通过 <see cref="ProgramDefine.EnableNetworkMessageLog"/> 或 <see cref="Enabled"/> 开关控制。
    /// </summary>
    public static class NetworkMessageLog
    {
        /// <summary>
        /// 是否启用网络协议收发日志。
        /// </summary>
        public static bool Enabled
        {
            get => ProgramDefine.EnableNetworkMessageLog;
            set => ProgramDefine.EnableNetworkMessageLog = value;
        }

        public static void LogSend(IMessage message, Type messageType, uint rpcId, long address)
        {
            if (!Enabled)
            {
                return;
            }

            var typeName = messageType?.Name ?? message?.GetType().Name ?? "Unknown";
            var opCode = message != null ? message.OpCode() : 0u;
            Log.Info($"[Fantasy Net Send] OpCode={opCode} Type={typeName} RpcId={rpcId} Address={address}");
        }

        public static void LogSend(Type messageType, uint rpcId, long address)
        {
            if (!Enabled)
            {
                return;
            }

            var typeName = messageType?.Name ?? "MemoryStream";
            Log.Info($"[Fantasy Net Send] Type={typeName} RpcId={rpcId} Address={address}");
        }

        public static void LogRecv(Session session, APackInfo packInfo)
        {
            if (!Enabled)
            {
                return;
            }

            var typeName = ResolveTypeName(session, packInfo.ProtocolCode);
            Log.Info($"[Fantasy Net Recv] OpCode={packInfo.ProtocolCode} Type={typeName} RpcId={packInfo.RpcId}");
        }

        private static string ResolveTypeName(Session session, uint opCode)
        {
            var dispatcher = session?.Scene?.MessageDispatcherComponent;
            if (dispatcher == null)
            {
                return "Unknown";
            }

            var type = dispatcher.GetOpCodeType(opCode);
            return type?.Name ?? "Unknown";
        }
    }
}
