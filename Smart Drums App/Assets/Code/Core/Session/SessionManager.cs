using UnityEngine;

public class SessionManager
{
    public static string AccessToken;
    public static string RefreshToken;

    public static bool IsLoggedIn => !string.IsNullOrEmpty(AccessToken);

    public static void SetSession(string access, string refresh)
    {
        AccessToken = access;
        RefreshToken = refresh;
    }

    public static void Clear()
    {
        AccessToken = null;
        RefreshToken = null;
    }
}
