using System;
using System.Collections.Generic;
using UnityEngine;

namespace Narrative.Core
{
    /// <summary>
    /// المصدر الوحيد للحقيقة (Single Source of Truth) لكل القرارات السردية.
    /// كل الأنظمة (حوار، مشاهد، شخصيات) تقرأ وتكتب من هنا فقط — لا نسخ محلية أبداً.
    ///
    /// Design notes:
    /// - String keys with namespacing convention: "ep1.saved_friend_a", "clem.trust".
    /// - Value types limited to bool/int/string on purpose; complex narrative state
    ///   (relationships, reputation) is composed from these primitives.
    /// - Missing keys return safe defaults (false/0/"") so shipping new decisions
    ///   in episode 3 never breaks episode 1 save files.
    /// </summary>
    public class StoryState : MonoBehaviour
    {
        public static StoryState Instance { get; private set; }

        // Fired for every change: (key, newValue). UI toasts, ambient characters,
        // music systems etc. subscribe here instead of polling every frame.
        public event Action<string, object> OnFlagChanged;

        private readonly Dictionary<string, bool> _bools = new();
        private readonly Dictionary<string, int> _ints = new();
        private readonly Dictionary<string, string> _strings = new();

        // Chronological decision log — powers the Telltale-style
        // "X% of players chose like you" end-of-episode stats screen.
        private readonly List<string> _decisionLog = new();

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            DontDestroyOnLoad(gameObject); // survives scene loads across the whole episode
        }

        // ---------- الكتابة (Setters) ----------

        /// <summary>إنشاء/تحديث قرار منطقي. مثال: SetBool("ep1.saved_friend_a", true)</summary>
        public void SetBool(string key, bool value)
        {
            _bools[key] = value;
            _decisionLog.Add($"{Time.time:F1}s  {key} = {value}");
            OnFlagChanged?.Invoke(key, value);
        }

        public void SetInt(string key, int value)
        {
            _ints[key] = value;
            OnFlagChanged?.Invoke(key, value);
        }

        public void SetString(string key, string value)
        {
            _strings[key] = value;
            OnFlagChanged?.Invoke(key, value);
        }

        /// <summary>زيادة/إنقاص عدّاد علاقة. مثال: Increment("clem.trust", +1)</summary>
        public void Increment(string key, int delta) => SetInt(key, GetInt(key) + delta);

        public void Toggle(string key) => SetBool(key, !GetBool(key));

        // ---------- القراءة (Getters) — قيم افتراضية آمنة دائماً ----------

        public bool GetBool(string key) => _bools.TryGetValue(key, out var v) && v;
        public int GetInt(string key) => _ints.TryGetValue(key, out var v) ? v : 0;
        public string GetString(string key) => _strings.TryGetValue(key, out var v) ? v : "";
        public bool HasFlag(string key) =>
            _bools.ContainsKey(key) || _ints.ContainsKey(key) || _strings.ContainsKey(key);

        public IReadOnlyList<string> DecisionLog => _decisionLog;

        // ---------- التسلسل (Serialization) — يستهلكه SaveSystem ----------

        [Serializable]
        public class Snapshot
        {
            public int version = 1; // bump when a patch changes the meaning of a flag
            public List<string> boolKeys = new();   public List<bool> boolValues = new();
            public List<string> intKeys = new();    public List<int> intValues = new();
            public List<string> stringKeys = new(); public List<string> stringValues = new();
            public List<string> decisionLog = new();
        }

        public Snapshot CaptureSnapshot()
        {
            var s = new Snapshot();
            foreach (var kv in _bools) { s.boolKeys.Add(kv.Key); s.boolValues.Add(kv.Value); }
            foreach (var kv in _ints) { s.intKeys.Add(kv.Key); s.intValues.Add(kv.Value); }
            foreach (var kv in _strings) { s.stringKeys.Add(kv.Key); s.stringValues.Add(kv.Value); }
            s.decisionLog.AddRange(_decisionLog);
            return s;
        }

        public void RestoreSnapshot(Snapshot s)
        {
            _bools.Clear(); _ints.Clear(); _strings.Clear(); _decisionLog.Clear();
            for (int i = 0; i < s.boolKeys.Count; i++) _bools[s.boolKeys[i]] = s.boolValues[i];
            for (int i = 0; i < s.intKeys.Count; i++) _ints[s.intKeys[i]] = s.intValues[i];
            for (int i = 0; i < s.stringKeys.Count; i++) _strings[s.stringKeys[i]] = s.stringValues[i];
            _decisionLog.AddRange(s.decisionLog);
        }
    }

    /// <summary>
    /// المفاتيح المصيرية كثوابت — تعوّض غياب فحص الأنواع وقت الترجمة للمفاتيح المهمة.
    /// المفاتيح الصغيرة العابرة يمكن كتابتها نصاً مباشرة في الـ Inspector.
    /// </summary>
    public static class FlagKeys
    {
        public const string SavedFriendA = "ep1.saved_friend_a";
        public const string LiedToClem = "ep1.lied_to_clem";
        public const string ClemTrust = "clem.trust";
    }
}
