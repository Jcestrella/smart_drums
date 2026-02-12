using UnityEngine;

public static class ApiEndpoints
{
    public const string BaseUrl = "https://gateway-svc-test.roland.com/api";

    public static string Login => $"{BaseUrl}/sso/token";
    public static string Refresh => $"{BaseUrl}/sso/refresh";
    public static string Register => $"{BaseUrl}/auth/register";
}
