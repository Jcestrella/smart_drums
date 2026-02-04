using System;
using System.Collections.Generic;
using UnityEngine;

public static class DrumMappingRepository
{
    private static readonly Dictionary<int, DrumPadType> NoteToPad = new();
    
    public static bool IsNoteAlreadyMapped(int note)
    {
        return NoteToPad.ContainsKey(note);
    }
    
    public static void Load()
    {
        NoteToPad.Clear();

        foreach (DrumPadType pad in Enum.GetValues(typeof(DrumPadType)))
        {
            string key = GetKey(pad);
            if (PlayerPrefs.HasKey(key))
            {
                int note = PlayerPrefs.GetInt(key);
                NoteToPad[note] = pad;
            }
        }
    }
    
    public static void Save(DrumPadType pad, int note)
    {
        Remove(pad);

        PlayerPrefs.SetInt(GetKey(pad), note);
        PlayerPrefs.Save();

        NoteToPad[note] = pad;
    }

    public static bool TryGetPadByNote(int note, out DrumPadType pad)
    {
        foreach (DrumPadType p in System.Enum.GetValues(typeof(DrumPadType)))
        {
            string key = GetKey(p);

            if (PlayerPrefs.HasKey(key) && PlayerPrefs.GetInt(key) == note)
            {
                pad = p;
                return true;
            }
        }

        pad = default;
        return false;
    }
    
    public static bool TryGetNoteByPad(DrumPadType pad, out int note)
    {
        string key = GetKey(pad);
        if (PlayerPrefs.HasKey(key))
        {
            note = PlayerPrefs.GetInt(key);
            return true;
        }

        note = -1;
        return false;
    }

    public static void ClearAll()
    {
        foreach (DrumPadType pad in Enum.GetValues(typeof(DrumPadType)))
        {
            PlayerPrefs.DeleteKey(GetKey(pad));
        }

        NoteToPad.Clear();
        PlayerPrefs.Save();
    }
    
    public static void Remove(DrumPadType pad)
    {
        if (TryGetNoteByPad(pad, out var note))
        {
            NoteToPad.Remove(note);
        }

        PlayerPrefs.DeleteKey(GetKey(pad));
    }

    private static string GetKey(DrumPadType pad)
        => $"PAD_MAP_{pad}";
}