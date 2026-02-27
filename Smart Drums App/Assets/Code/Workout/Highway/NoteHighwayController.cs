using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class NoteHighwayController : MonoBehaviour
{
    [SerializeField] private RectTransform highwayRoot;
    [SerializeField] private RectTransform hitLine;
    [SerializeField] private GameObject notePrefab;
    [SerializeField] private float scrollSpeed = 300f;
    [SerializeField] private float lookAheadTime = 2f;

    [Header("Timing")]
    [SerializeField] private float missWindow = 0.15f;
    [SerializeField] private float perfectWindow = 0.05f;
    [SerializeField] private float extendedHitWindow = 0.18f; // total allowed hit range

    [Header("Lanes")]
    [SerializeField] private RectTransform laneKick;
    [SerializeField] private RectTransform laneSnare;
    [SerializeField] private RectTransform laneHiHat;
    [SerializeField] private RectTransform laneTom1;
    [SerializeField] private RectTransform laneTom2;
    [SerializeField] private RectTransform laneTom3;
    [SerializeField] private RectTransform laneCrash;
    [SerializeField] private RectTransform laneRide;
    [SerializeField] private bool showLaneLabels = true;
    
    public Action<DrumPadType> OnNoteMissed;
    
    private SongTimer _songTimer;
    private List<WorkoutNote> _notes;
    private int _nextSpawnIndex = 0;
    
    private class ActiveNote
    {
        public WorkoutNote note;
        public RectTransform rect;
        public bool wasHit = false;
    }

    private readonly List<ActiveNote> _activeNotes = new();
    private Dictionary<DrumPadType, RectTransform> _laneMap;

    private void Awake()
    {
        _laneMap = new Dictionary<DrumPadType, RectTransform>
        {
            { DrumPadType.Kick, laneKick },
            { DrumPadType.Snare, laneSnare },
            { DrumPadType.HiHat, laneHiHat },
            { DrumPadType.Tom1, laneTom1 },
            { DrumPadType.Tom2, laneTom2 },
            { DrumPadType.Tom3, laneTom3 },
            { DrumPadType.Crash, laneCrash },
            { DrumPadType.Ride, laneRide }
        };

        if (showLaneLabels)
        {
            foreach (var pair in _laneMap)
            {
                AddLabelToLane(pair.Key, pair.Value);
            }
        }
    }

    public void Initialize(SongTimer songTimer, List<WorkoutNote> notes)
    {
        ClearAllNotes();

        _songTimer = songTimer;
        _notes = notes;
        _nextSpawnIndex = 0;
    }

    private void Update()
    {
        if (_songTimer == null || _notes == null) 
            return;
        
        double currentTime = _songTimer.SongTime;
        
        SpawnNotes(currentTime);
        MoveNotes(currentTime);
    }

    private void SpawnNotes(double currentTime)
    {
        while (_nextSpawnIndex < _notes.Count &&
               _notes[_nextSpawnIndex].time <= currentTime + lookAheadTime)
        {
            SpawnNote(_notes[_nextSpawnIndex]);
            _nextSpawnIndex++;
        }
    }

    private void SpawnNote(WorkoutNote note)
    {
        if (!_laneMap.TryGetValue(note.pad, out var lane) || lane == null)
            return;

        var go = Instantiate(notePrefab, lane);
        var rect = go.GetComponent<RectTransform>();

        var image = go.GetComponent<UnityEngine.UI.Image>();
        if (image != null)
        {
            image.color = note.pad switch
            {
                DrumPadType.Kick => Color.red,
                DrumPadType.Snare => Color.yellow,
                DrumPadType.HiHat => Color.cyan,
                DrumPadType.Tom1 => new Color(1f, 0.5f, 0f),
                DrumPadType.Tom2 => new Color(1f, 0.3f, 0f),
                DrumPadType.Tom3 => new Color(0.8f, 0.2f, 0f),
                DrumPadType.Crash => Color.green,
                DrumPadType.Ride => Color.magenta,
                _ => Color.white
            };
        }

        go.name = $"Note_{note.pad}_{note.time:F2}";

        rect.anchoredPosition = new Vector2(0, 0);

        _activeNotes.Add(new ActiveNote
        {
            note = note,
            rect = rect
        });
    }

    private void MoveNotes(double currentTime)
    {
        for (int i = _activeNotes.Count - 1; i >= 0; i--)
        {
            var active = _activeNotes[i];

            // Convert HitLine world position into the local space of the note's lane
            Vector3 worldHitPos = hitLine.position;
            float hitY = active.rect.parent.InverseTransformPoint(worldHitPos).y;

            float baseY = hitY + (float)((active.note.time - currentTime) * scrollSpeed);
            
            float y = baseY;

            active.rect.anchoredPosition = new Vector2(
                active.rect.anchoredPosition.x,
                y
            );
            
            // MISS
            if (!active.wasHit && currentTime > active.note.time + missWindow)
            {
                Debug.Log($"MISS → {active.note.pad}");
                Destroy(active.rect.gameObject);
                _activeNotes.RemoveAt(i);
                OnNoteMissed?.Invoke(active.note.pad);
                continue;
            }
        }
    }

    public HitResult TryHit(DrumPadType pad, double currentTime)
    {
        ActiveNote bestCandidate = null;
        double smallestAbsDelta = double.MaxValue;
        double signedDelta = 0;

        foreach (var active in _activeNotes)
        {
            if (active.wasHit)
                continue;

            if (active.note.pad != pad)
                continue;

            double delta = active.note.time - currentTime; // signed
            double absDelta = Mathf.Abs((float)delta);

            if (absDelta < smallestAbsDelta)
            {
                smallestAbsDelta = absDelta;
                signedDelta = delta;
                bestCandidate = active;
            }
        }

        if (bestCandidate == null)
            return HitResult.None;

        // OUTSIDE total allowed range
        if (smallestAbsDelta > extendedHitWindow)
            return HitResult.None;

        bestCandidate.wasHit = true;

        HitResult result;

        if (smallestAbsDelta <= perfectWindow)
        {
            result = HitResult.Perfect;
        }
        else if (signedDelta > 0)
        {
            result = HitResult.Early;
        }
        else
        {
            result = HitResult.Late;
        }

        Destroy(bestCandidate.rect.gameObject);
        _activeNotes.Remove(bestCandidate);

        return result;
    }

    public void ClearAllNotes()
    {
        for (int i = 0; i < _activeNotes.Count; i++)
        {
            if (_activeNotes[i].rect != null)
                Destroy(_activeNotes[i].rect.gameObject);
        }

        _activeNotes.Clear();
        _nextSpawnIndex = 0;
    }

    private void OnDisable()
    {
        ClearAllNotes();
    }

    private void AddLabelToLane(DrumPadType pad, RectTransform lane)
    {
        var go = new GameObject("LaneLabel", typeof(TextMeshProUGUI));
        go.transform.SetParent(lane, false);
        
        var text = go.GetComponent<TextMeshProUGUI>();
        text.text = pad.ToString().ToUpper();
        text.alignment = TextAlignmentOptions.Center;
        text.fontSize = 30;
        text.color = Color.white;

        var rect = text.rectTransform;
        rect.anchorMin = new Vector2(0, 0);
        rect.anchorMax = new Vector2(1, 0);
        rect.pivot = new Vector2(0.5f, 0);
        rect.sizeDelta = new Vector2(0, 40);
        rect.anchoredPosition = new Vector2(0, 5);
    }
}
