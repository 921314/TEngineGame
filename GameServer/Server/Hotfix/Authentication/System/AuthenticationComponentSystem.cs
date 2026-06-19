using Fantasy;
using Fantasy.Async;
using Fantasy.Entitas;
using Fantasy.Helper;
using Fantasy.Platform.Net;

namespace System;

internal static class AuthenticationComponentSystem
{
    internal static async FTask<(uint errorCode, long accountId, string token)> Login(
        this AuthenticationComponent self, string userName, string password)
    {
        if (string.IsNullOrEmpty(userName) || string.IsNullOrEmpty(password))
        {
            return (1001, 0, string.Empty);
        }

        var scene = self.Scene;
        var worldDatabase = scene.World.Database;
        var userNameHashCode = userName.GetHashCode();

        using (await scene.CoroutineLockComponent.Wait((int)LockType.Authentication_LoginLock, userNameHashCode))
        {
            var account = await worldDatabase.First<Account>(d => d.Username == userName);
            if (account == null)
            {
                return (1004, 0, string.Empty);
            }

            var passwordOk = !string.IsNullOrEmpty(account.PasswordHash)
                ? TokenHelper.VerifyPassword(password, account.PasswordHash)
                : account.Password == password;

            if (!passwordOk)
            {
                return (1004, 0, string.Empty);
            }

            if (string.IsNullOrEmpty(account.PasswordHash))
            {
                account.PasswordHash = TokenHelper.HashPassword(password);
                account.Password = string.Empty;
            }

            account.LoginTime = TimeHelper.Now;
            await worldDatabase.Save(account);
            account.Deserialize(scene);

            var token = TokenHelper.CreateToken(account.Id, account.Username);
            return (0, account.Id, token);
        }
    }

    internal static async FTask<uint> Register(this AuthenticationComponent self, string userName, string password,
        string source)
    {
        if (string.IsNullOrEmpty(userName) || string.IsNullOrEmpty(password))
        {
            return 1001;
        }

        var userNameHashCode = userName.GetHashCode();
        var scene = self.Scene;

        using (await scene.CoroutineLockComponent.Wait((int)LockType.Authentication_RegisterLock, userNameHashCode))
        {
            if (self.CacheAccountList.TryGetValue(userName, out _))
            {
                return 1002;
            }

            var worldDatabase = scene.World.Database;
            if (await worldDatabase.Exist<Account>(d => d.Username == userName))
            {
                return 1002;
            }

            var account = Entity.Create<Account>(scene, true, true);
            account.Username = userName;
            account.PasswordHash = TokenHelper.HashPassword(password);
            account.Password = string.Empty;
            account.CreateTime = TimeHelper.Now;

            await worldDatabase.Save(account);
            self.CacheAccountList.TryAdd(userName, account);
            Log.Info($"[Register] source: [{source}] 用户名: [{userName}] 账户ID: [{account.Id}]");
            return 0;
        }
    }

    internal static async FTask<List<Character>> GetCharacters(this AuthenticationComponent self, long accountId)
    {
        var scene = self.Scene;
        var list = await scene.World.Database.Query<Character>(d => d.AccountId == accountId && !d.Deleted);
        return list;
    }

    internal static async FTask<(uint errorCode, Character? character)> CreateCharacter(
        this AuthenticationComponent self, long accountId, string name, byte classType, byte gender)
    {
        if (string.IsNullOrWhiteSpace(name) || name.Length < 2 || name.Length > 12)
        {
            return (2001, null);
        }

        var scene = self.Scene;
        using (await scene.CoroutineLockComponent.Wait((int)LockType.Character_CreateLock, name.GetHashCode()))
        {
            if (await scene.World.Database.Exist<Character>(d => d.Name == name && !d.Deleted))
            {
                return (2002, null);
            }

            var characters = await self.GetCharacters(accountId);
            if (characters.Count >= 4)
            {
                return (2003, null);
            }

            var map = GameConfigData.Maps[1];
            var character = Entity.Create<Character>(scene, true, true);
            character.AccountId = accountId;
            character.Name = name;
            character.Class = classType;
            character.Gender = gender;
            character.MapId = map.Id;
            character.PosX = map.SafeZoneX;
            character.PosY = map.SafeZoneY;
            character.Hp = character.MaxHp = GetBaseHp(classType);
            character.Mp = character.MaxMp = GetBaseMp(classType);
            character.CreateTime = TimeHelper.Now;
            await scene.World.Database.Save(character);
            return (0, character);
        }
    }

    internal static async FTask<uint> DeleteCharacter(this AuthenticationComponent self, long accountId, long characterId)
    {
        var scene = self.Scene;
        using (await scene.CoroutineLockComponent.Wait((int)LockType.Character_DeleteLock, (int)characterId))
        {
            var character = await scene.World.Database.First<Character>(d => d.Id == characterId && d.AccountId == accountId);
            if (character == null || character.Deleted)
            {
                return 2004;
            }

            character.Deleted = true;
            await scene.World.Database.Save(character);
            return 0;
        }
    }

    internal static async FTask<Character?> GetCharacter(this AuthenticationComponent self, long accountId, long characterId)
    {
        return await self.Scene.World.Database.First<Character>(d =>
            d.Id == characterId && d.AccountId == accountId && !d.Deleted);
    }

    private static int GetBaseHp(byte classType) => classType switch
    {
        1 => 80,
        2 => 90,
        _ => 100,
    };

    private static int GetBaseMp(byte classType) => classType switch
    {
        1 => 100,
        2 => 70,
        _ => 50,
    };
}
