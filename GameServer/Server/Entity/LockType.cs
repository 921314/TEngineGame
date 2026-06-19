namespace Fantasy;

public enum LockType
{
    None = 0,

    /// <summary>
    /// 鉴权注册锁
    /// </summary>
    Authentication_RegisterLock = 1,

    /// <summary>
    /// 鉴权登录锁
    /// </summary>
    Authentication_LoginLock = 2,

    Character_CreateLock = 3,
    Character_DeleteLock = 4,
    Gate_EnterLock = 5,
    Map_ObjectLock = 6,
    Gate_SocialLock = 7,
}