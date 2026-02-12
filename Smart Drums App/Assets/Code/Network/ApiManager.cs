using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

public class ApiManager : MonoBehaviour
{
    public static ApiManager Instance { get; private set; }

    private bool _isRefreshing;
    private Queue<Action> _retryQueue = new();
    
    public static event Action OnForcedLogout;

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    #region PUBLIC METHODS

    public void SendRequest<TResponse>(string url, string method, object body, Action<TResponse> onSuccess,
        Action<string> onError)
    {
        Debug.Log("Request URL: " + url);
        Debug.Log("Request Body: " + JsonUtility.ToJson(body));
        StartCoroutine(SendRoutine(url, method, body, onSuccess, onError));
    }

    #endregion
    
    #region CORE

    private IEnumerator SendRoutine<TResponse>(string url, string method, object body, Action<TResponse> onSuccess,
        Action<string> onError)
    {
        
        using UnityWebRequest request = BuildRequest(url, method, body);

        yield return request.SendWebRequest();
        
        if (request.responseCode == 401)
        {
            yield return Handle401(() =>
            {
                SendRequest(url, method, body, onSuccess, onError);
            });
        }

        if (request.responseCode >= 400)
        {
            string errorBody = request.downloadHandler.text;
            
            Debug.Log("Http Error: " + request.responseCode);
            Debug.Log("Response: " + errorBody);
            
            ApiErrorResponse errorResponse = JsonUtility.FromJson<ApiErrorResponse>(errorBody);

            if (errorResponse != null && !string.IsNullOrEmpty(errorResponse.error))
            {
                onError?.Invoke(errorResponse.error);
            }
            else
            {
                onError?.Invoke("Unexpected server error");
            }
            
            yield break;
        }

        if (request.result != UnityWebRequest.Result.Success)
        {
            onError?.Invoke(request.error);
            yield break;
        }
        
        TResponse response = JsonUtility.FromJson<TResponse>(request.downloadHandler.text);
        onSuccess?.Invoke(response);
    }

    private UnityWebRequest BuildRequest(string url, string method, object body)
    {
        UnityWebRequest request = new UnityWebRequest(url, method);

        if (body != null)
        {
            string json = JsonUtility.ToJson(body);
            
            request.uploadHandler = new UploadHandlerRaw(System.Text.Encoding.UTF8.GetBytes(json));
            
            request.SetRequestHeader("Content-Type", "application/json");
        }
        
        request.downloadHandler = new DownloadHandlerBuffer();

        if (SessionManager.IsLoggedIn)
        {
            request.SetRequestHeader("Authorization", "Bearer " + SessionManager.AccessToken);
        }
        
        return request;
    }
    
    #endregion
    
    #region REFRESH LOGIC

    private IEnumerator Handle401(Action retryAction)
    {
        _retryQueue.Enqueue(retryAction);
        
        if (_isRefreshing)
            yield break;
        
        _isRefreshing = true;

        yield return RefreshTokenRoutine();
        
        _isRefreshing = false;

        while (_retryQueue.Count > 0)
        {
            var action = _retryQueue.Dequeue();
            action.Invoke();
        }
    }

    private IEnumerator RefreshTokenRoutine()
    {
        if (string.IsNullOrEmpty(SessionManager.RefreshToken))
        {
            ForceLogout();
            yield break;
        }
        
        RefreshRequest refreshRequest = new RefreshRequest()
        {
            email = SessionManager.RefreshToken, 
            token = SessionManager.AccessToken
        };

        UnityWebRequest request = new UnityWebRequest(ApiEndpoints.Refresh, "POST");
        
        string json = JsonUtility.ToJson(refreshRequest);
        
        request.uploadHandler = new UploadHandlerRaw(System.Text.Encoding.UTF8.GetBytes(json));
        
        request.downloadHandler = new DownloadHandlerBuffer();
        request.SetRequestHeader("Content-Type", "application/json");
        
        yield return request.SendWebRequest();

        if (request.result != UnityWebRequest.Result.Success)
        {
            ForceLogout();
            yield break;
        }
        
        RefreshResponse response = JsonUtility.FromJson<RefreshResponse>(request.downloadHandler.text);
        
        SessionManager.SetSession(response.idToken, SessionManager.AccessToken);
    }

    private void ForceLogout()
    {
        SessionManager.Clear();
        Debug.Log("Session expired. Logging out.");
        
        OnForcedLogout?.Invoke();
    }
    
    #endregion
}