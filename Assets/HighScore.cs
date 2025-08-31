using System.Collections.Generic;
using UnityEngine;

public static class HighScore
{
    const int CAP = 5;
    static List<int> _scores;
    static bool _loaded;

    public static event System.Action OnChanged;

    public static int Capacity => CAP;
    public static IReadOnlyList<int> Scores { get { EnsureLoaded(); return _scores; } }
    public static int BestScore => _scores != null && _scores.Count > 0 ? _scores[0] : 0;

    public static void Submit(int value)
    {
        EnsureLoaded();
        _scores.Add(value);
        _scores.Sort((a, b) => b.CompareTo(a));
        if (_scores.Count > CAP) _scores.RemoveRange(CAP, _scores.Count - CAP);
        Save();
        OnChanged?.Invoke();
    }

    static void EnsureLoaded()
    {
        if (_loaded) return;
        _scores = new List<int>(CAP);
        for (int i = 0; i < CAP; i++)
            _scores.Add(PlayerPrefs.GetInt($"HS_{i}", 0));
        _loaded = true;
    }

    static void Save()
    {
        for (int i = 0; i < _scores.Count; i++)
            PlayerPrefs.SetInt($"HS_{i}", _scores[i]);
        PlayerPrefs.Save();
    }
}
