using UnityEngine;

public class AppBootstrapper : MonoBehaviour
{
    [Header("Global Prefabs")]
    [SerializeField] private MidiDeviceManager midiDeviceManagerPrefab;
    [SerializeField] private DrumMappingController drumMappingControllerPrefab;
    [SerializeField] private ApiManager apiManagerPrefab;

    void Awake()
    {
        DontDestroyOnLoad(gameObject);

        EnsureSingleton(midiDeviceManagerPrefab);
        EnsureSingleton(drumMappingControllerPrefab);
        EnsureSingleton(apiManagerPrefab);
    }

    void EnsureSingleton<T>(T prefab) where T : MonoBehaviour
    {
        if (FindFirstObjectByType<T>() != null)
            return;

        Instantiate(prefab);
    }
}
