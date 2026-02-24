using UnityEngine;

public class AppBootstrapper : MonoBehaviour
{
    public static AppBootstrapper Instance { get; private set; }
    public DrumConnectionOrchestrator Orchestrator { get; private set; }
    
    [Header("Global Prefabs")]
    [SerializeField] private MidiDeviceManager midiDeviceManagerPrefab;
    [SerializeField] private DrumMappingController drumMappingControllerPrefab;
    [SerializeField] private ApiManager apiManagerPrefab;
    [SerializeField] private DrumModuleRegistry drumModuleRegistry;
    [SerializeField] private DrumKitRegistry drumKitRegistry;
    
    private DrumConnectionOrchestrator _orchestrator;
    private IDrumSelectionPersistence _persistence;
    private IDrumSelectionService _selectionService;
    private IModuleResolver _moduleResolver;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        
        DontDestroyOnLoad(gameObject);

        EnsureSingleton(midiDeviceManagerPrefab);
        EnsureSingleton(drumMappingControllerPrefab);
        EnsureSingleton(apiManagerPrefab);
        
        var midiManager = MidiDeviceManager.Instance;

        if (midiManager == null)
        {
            Debug.LogError("MidiDeviceManager not found");
            return;
        }
        
        // Services
        _moduleResolver = new ModuleResolver(drumModuleRegistry);
        _persistence = new DrumSelectionPersistenceService();
        _selectionService = new DrumSelectionService(drumKitRegistry, _persistence);
        
        // Orchestrator
        Orchestrator = new DrumConnectionOrchestrator(midiManager, _moduleResolver, _selectionService);
        Debug.Log("ORCHESTRATOR CREATED");
    }

    void EnsureSingleton<T>(T prefab) where T : MonoBehaviour
    {
        if (FindFirstObjectByType<T>() != null)
            return;

        Instantiate(prefab);
    }
}
