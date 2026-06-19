using Fantasy;
using Fantasy.Async;
using Fantasy.Network;
using Fantasy.Network.Interface;

namespace System;

public sealed class C2A_CharacterListRequestHandler : MessageRPC<C2A_CharacterListRequest, A2C_CharacterListResponse>
{
    protected override async FTask Run(Session session, C2A_CharacterListRequest request, A2C_CharacterListResponse response, Action reply)
    {
        var authSession = session.GetComponent<AuthenticationSessionComponent>();
        if (authSession == null)
        {
            response.ErrorCode = 1003;
            return;
        }

        var characters = await AuthenticationHelper.GetCharacters(session.Scene, authSession.AccountId);
        foreach (var character in characters)
        {
            response.Characters.Add(new CharacterInfoData
            {
                CharacterId = character.Id,
                Name = character.Name,
                CharClass = character.Class,
                Gender = character.Gender,
                Level = character.Level,
                MapId = (uint)character.MapId,
            });
        }

        await FTask.CompletedTask;
    }
}

public sealed class C2A_CreateCharacterRequestHandler : MessageRPC<C2A_CreateCharacterRequest, A2C_CreateCharacterResponse>
{
    protected override async FTask Run(Session session, C2A_CreateCharacterRequest request, A2C_CreateCharacterResponse response, Action reply)
    {
        var authSession = session.GetComponent<AuthenticationSessionComponent>();
        if (authSession == null)
        {
            response.ErrorCode = 1003;
            return;
        }

        var result = await AuthenticationHelper.CreateCharacter(
            session.Scene, authSession.AccountId, request.Name, (byte)request.CharClass, (byte)request.Gender);
        response.ErrorCode = result.errorCode;
        if (result.character == null)
        {
            return;
        }

        response.Character = new CharacterInfoData
        {
            CharacterId = result.character.Id,
            Name = result.character.Name,
            CharClass = result.character.Class,
            Gender = result.character.Gender,
            Level = result.character.Level,
            MapId = (uint)result.character.MapId,
        };
        await FTask.CompletedTask;
    }
}

public sealed class C2A_DeleteCharacterRequestHandler : MessageRPC<C2A_DeleteCharacterRequest, A2C_DeleteCharacterResponse>
{
    protected override async FTask Run(Session session, C2A_DeleteCharacterRequest request, A2C_DeleteCharacterResponse response, Action reply)
    {
        var authSession = session.GetComponent<AuthenticationSessionComponent>();
        if (authSession == null)
        {
            response.ErrorCode = 1003;
            return;
        }

        response.ErrorCode = await AuthenticationHelper.DeleteCharacter(
            session.Scene, authSession.AccountId, request.CharacterId);
        await FTask.CompletedTask;
    }
}
