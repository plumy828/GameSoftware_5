using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class RhythmNoteData
{
    [Min(0f)] public float beat;
    [Range(0, 1)] public int lane;
}

[CreateAssetMenu(
    fileName = "NewRhythmChart",
    menuName = "ScriptableObjects/RhythmChart"
)]
public class RhythmChart : ScriptableObject
{
    [Header("곡 정보")]
    [Min(1f)] public float bpm = 120f;
    public float songOffset = 0f;

    [Header("채보")]
    public List<RhythmNoteData> notes =
        new List<RhythmNoteData>();

    public double GetNoteTime(RhythmNoteData note)
    {
        return songOffset + note.beat * 60.0 / bpm;
    }
}