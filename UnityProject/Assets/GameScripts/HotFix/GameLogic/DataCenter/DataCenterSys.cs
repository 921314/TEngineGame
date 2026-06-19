using System.Collections.Generic;
using Fantasy;
using Fantasy.Async;
using TEngine;
using Log = TEngine.Log;

namespace GameLogic
{
    /// <summary>
    /// 数据中心模块
    /// </summary>
    public partial class DataCenterSys : Singleton<DataCenterSys>, IUpdate
    {
        private readonly List<IDataCenterModule> m_dataCenterModuleList = new List<IDataCenterModule>();

        protected override void OnInit()
        {
            RegCmdHandle();
            InitModule();
            InitOtherModule();
        }

        private void RegCmdHandle()
        {

        }

        #region 网络操作

        /// <summary>
        /// 注册新账号。
        /// </summary>
        /// <param name="address">服务器地址</param>
        /// <param name="port">服务器端口</param>
        /// <param name="userName">用户名</param>
        /// <param name="password">密码</param>
        public async FTask Register(string address, int port, string userName, string password)
        {
            Log.Info($"[LoginUI] 注册账号: {userName}");
            await GameClient.Instance.ConnectAsync(address, port);
            GameClient.Instance.Status = GameClientStatus.StatusRegister;
            using var request = C2A_RegisterRequest.Create();
            request.UserName = userName;
            request.Password = password;
            var response = (A2C_RegisterResponse)await GameClient.Instance.Call(request);
            if (response.ErrorCode != 0)
            {
                Log.Warning($"Error: {response.ErrorCode}");
                return;
            }
            Log.Info("Registered Successfully");
        }

        /// <summary>
        /// 登录账号并连接到 Gate 服务器。
        /// </summary>
        /// <param name="address">认证服务器地址</param>
        /// <param name="port">认证服务器端口</param>
        /// <param name="userName">用户名</param>
        /// <param name="password">密码</param>
        public async FTask Login(string address, int port, string userName, string password)
        {
            Log.Info($"[LoginUI] 登录账号: {userName}");
            await GameClient.Instance.ConnectAsync(address, port);
            GameClient.Instance.Status = GameClientStatus.StatusLogin;
            using var request = C2A_LoginRequest.Create();
            request.UserName = userName;
            request.Password = password;
            request.LoginType = 1;
            var response = (A2C_LoginResponse)await GameClient.Instance.Call(request);

            if (response.ErrorCode != 0)
            {
                Log.Warning($"Error: {response.ErrorCode}");
                return;
            }

            GameSessionData.Token = response.Token;
            GameSessionData.AccountId = response.AccountId;
            if (!string.IsNullOrEmpty(response.GateAddress))
            {
                GameSessionData.GateAddress = response.GateAddress;
            }

            if (response.GatePort > 0)
            {
                GameSessionData.GatePort = (int)response.GatePort;
            }

            GameClient.Instance.Status = GameClientStatus.StatusAuth;
            GameClient.Instance.StartHeartbeat();
            Log.Info("Login Successfully");
            GameEvent.Get<ILoginUI>().OnLoginSuccess();
            await CharacterNetMgr.Instance.RequestCharacterList();
            GameModule.UI.ShowUIAsync<SelectCharacterUI>();
        }

        #endregion

        #region Module相关

        private void InitOtherModule()
        {
        }

        partial void InitModule();

        #endregion

        /// <summary>
        /// 每帧更新所有已注册的模块。
        /// </summary>
        public void OnUpdate()
        {
            foreach (var module in m_dataCenterModuleList)
            {
                module.OnUpdate();
            }
        }

        /// <summary>
        /// 清除客户端数据，关闭所有窗口并通知所有模块角色登出。
        /// </summary>
        public void ClearClientData()
        {
            GameSessionData.Clear();
            UIModule.Instance.CloseAll();
            for (int i = 0; i < m_dataCenterModuleList.Count; i++)
            {
                m_dataCenterModuleList[i].OnRoleLogout();
            }
        }
    }
}