public static class DrumNoteResolver
{
    public static bool TryResolve(int note, out DrumPadType pad)
    {
        // User override (manual mapping)
        return DrumMappingRepository.TryGetPadByNote(note, out pad) ||
               // Default mapping
               DefaultDrumMapping.TryGetPad(note, out pad);
    }
}
