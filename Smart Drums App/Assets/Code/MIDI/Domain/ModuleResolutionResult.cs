public class ModuleResolutionResult
{
    public bool IsRecognized { get; }
    public DrumModuleType ModuleType { get; }

    public ModuleResolutionResult(bool isRecognized, DrumModuleType moduleType)
    {
        IsRecognized = isRecognized;
        ModuleType = moduleType;
    }
}
