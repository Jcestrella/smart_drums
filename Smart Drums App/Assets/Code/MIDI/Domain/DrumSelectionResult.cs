using System.Collections.Generic;

public class DrumSelectionResult
{
    public bool RequiresUserSelection { get; }
    public DrumKitDefinition AutoSelectedKit { get; }
    public IReadOnlyList<DrumKitDefinition> CandidateKits { get; }

    private DrumSelectionResult(bool requiresUserSelection, DrumKitDefinition autoSelectedKit,
        IReadOnlyList<DrumKitDefinition> candidateKits)
    {
        RequiresUserSelection = requiresUserSelection;
        AutoSelectedKit = autoSelectedKit;
        CandidateKits = candidateKits;
    }

    public static DrumSelectionResult Auto(DrumKitDefinition drum)
    {
        return new DrumSelectionResult(false, drum, null);
    }

    public static DrumSelectionResult RequireSelection(IReadOnlyList<DrumKitDefinition> candidates)
    {
        return new DrumSelectionResult(true, null, candidates);
    }
}
