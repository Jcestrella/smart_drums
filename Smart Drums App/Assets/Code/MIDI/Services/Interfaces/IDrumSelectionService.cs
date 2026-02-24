public interface IDrumSelectionService
{
    DrumSelectionResult ResolveSelection(ModuleResolutionResult moduleResult, string deviceName);
    void PersistSelection(
        ModuleResolutionResult moduleResult,
        string deviceName,
        DrumKitDefinition selectedKit
    );
}