using Fantasy;
using Fantasy.Async;

namespace System;

public static class AuthenticationHelper
{
    public static async FTask<(uint errorCode, long accountId, string token)> Login(Scene scene, string username, string password)
        => await scene.GetComponent<AuthenticationComponent>().Login(username, password);

    public static async FTask<uint> Register(Scene scene, string username, string password, string source)
        => await scene.GetComponent<AuthenticationComponent>().Register(username, password, source);

    public static async FTask<List<Character>> GetCharacters(Scene scene, long accountId)
        => await scene.GetComponent<AuthenticationComponent>().GetCharacters(accountId);

    public static async FTask<(uint errorCode, Character? character)> CreateCharacter(
        Scene scene, long accountId, string name, byte classType, byte gender)
        => await scene.GetComponent<AuthenticationComponent>().CreateCharacter(accountId, name, classType, gender);

    public static async FTask<uint> DeleteCharacter(Scene scene, long accountId, long characterId)
        => await scene.GetComponent<AuthenticationComponent>().DeleteCharacter(accountId, characterId);

    public static async FTask<Character?> GetCharacter(Scene scene, long accountId, long characterId)
        => await scene.GetComponent<AuthenticationComponent>().GetCharacter(accountId, characterId);
}
