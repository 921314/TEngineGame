using Fantasy;
using Fantasy.Async;
using Fantasy.Network;
using Fantasy.Network.Interface;

namespace System;

public sealed class C2A_LoginRequestHandler : MessageRPC<C2A_LoginRequest, A2C_LoginResponse>
{
    protected override async FTask Run(Session session, C2A_LoginRequest request, A2C_LoginResponse response, Action reply)
    {
        var scene = session.Scene;
        var result = await AuthenticationHelper.Login(scene, request.UserName, request.Password);
        response.ErrorCode = result.errorCode;
        if (response.ErrorCode != 0)
        {
            return;
        }

        response.Token = result.token;
        response.AccountId = result.accountId;
        response.GateAddress = "127.0.0.1";
        response.GatePort = 20051;

        var authSession = session.AddComponent<AuthenticationSessionComponent>();
        authSession.AccountId = result.accountId;
        authSession.UserName = request.UserName;

        session.Send(new G2C_LoginMessage
        {
            Msg = "登录成功",
            GateAddress = response.GateAddress,
            GatePort = response.GatePort,
        });
        await FTask.CompletedTask;
    }
}
