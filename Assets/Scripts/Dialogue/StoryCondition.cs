using System;
using Narrative.Core;

namespace Narrative.Dialogue
{
    /// <summary>
    /// شرط واحد يُفحص ضد StoryState — يُستخدم لإظهار/إخفاء خيار حواري
    /// أو لاختيار فرع مشهد (SceneBranchRouter).
    /// مثال: "أظهر خيار (واجهه بالكذبة) فقط إذا ep1.lied_to_clem == true".
    /// </summary>
    [Serializable]
    public class StoryCondition
    {
        public enum Comparison
        {
            IsTrue,          // GetBool(key) == true
            IsFalse,         // GetBool(key) == false
            IntEquals,       // GetInt(key) == intValue
            IntGreaterOrEqual, // GetInt(key) >= intValue  (مثلاً: الثقة كافية؟)
            IntLess,         // GetInt(key) <  intValue
            StringEquals     // GetString(key) == stringValue
        }

        public string key;              // e.g. "ep1.saved_friend_a"
        public Comparison comparison = Comparison.IsTrue;
        public int intValue;
        public string stringValue;

        public bool Evaluate()
        {
            var state = StoryState.Instance;
            return comparison switch
            {
                Comparison.IsTrue => state.GetBool(key),
                Comparison.IsFalse => !state.GetBool(key),
                Comparison.IntEquals => state.GetInt(key) == intValue,
                Comparison.IntGreaterOrEqual => state.GetInt(key) >= intValue,
                Comparison.IntLess => state.GetInt(key) < intValue,
                Comparison.StringEquals => state.GetString(key) == stringValue,
                _ => true
            };
        }

        /// <summary>كل الشروط يجب أن تتحقق (AND). قائمة فارغة = متحقق دائماً.</summary>
        public static bool EvaluateAll(StoryCondition[] conditions)
        {
            if (conditions == null) return true;
            foreach (var c in conditions)
                if (!c.Evaluate()) return false;
            return true;
        }
    }
}
