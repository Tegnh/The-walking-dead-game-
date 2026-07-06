using System;
using Narrative.Core;

namespace Narrative.Dialogue
{
    /// <summary>
    /// وصف "أثر" واحد على حالة القصة — البيانات تصف *ماذا يتغير*،
    /// وDialogueManager هو من يطبّق الأثر فعلياً على StoryState.
    /// هذا الفصل (Data vs Execution) يجعل الحوار قابلاً للاختبار الآلي وإعادة التشغيل.
    /// </summary>
    [Serializable]
    public class StoryEffect
    {
        public enum EffectType
        {
            SetBoolTrue,   // e.g. "ep1.saved_friend_a" → true
            SetBoolFalse,
            SetInt,
            IncrementInt,  // e.g. "clem.trust" += amount (سالب للنقصان)
            SetString
        }

        public string key;
        public EffectType type = EffectType.SetBoolTrue;
        public int intAmount = 1;
        public string stringValue;

        public void Apply()
        {
            var state = StoryState.Instance;
            switch (type)
            {
                case EffectType.SetBoolTrue: state.SetBool(key, true); break;
                case EffectType.SetBoolFalse: state.SetBool(key, false); break;
                case EffectType.SetInt: state.SetInt(key, intAmount); break;
                case EffectType.IncrementInt: state.Increment(key, intAmount); break;
                case EffectType.SetString: state.SetString(key, stringValue); break;
            }
        }

        public static void ApplyAll(StoryEffect[] effects)
        {
            if (effects == null) return;
            foreach (var e in effects) e.Apply();
        }
    }
}
