using System;

namespace Narrative.Dialogue
{
    /// <summary>
    /// خيار واحد يظهر للاعب داخل عقدة حوارية.
    /// الخيار هو "الحافة" (Edge) في الرسم البياني الحواري: يحمل نصه،
    /// شروط ظهوره، آثاره على حالة القصة، والعقدة التي يقود إليها.
    /// </summary>
    [Serializable]
    public class DialogueChoice
    {
        [UnityEngine.TextArea(1, 3)]
        public string text;                     // ما يُعرض على زر الخيار

        public DialogueNode nextNode;           // العقدة التالية (null = نهاية الحوار)

        // شروط الظهور: الخيار يُرشَّح (يُخفى) إن لم تتحقق كلها.
        // مثال: خيار "أعرف أنك كذبت" يظهر فقط إذا ep1.lied_to_clem == true
        public StoryCondition[] visibilityConditions;

        // آثار اختيار هذا الخيار تحديداً (تُطبَّق قبل الانتقال للعقدة التالية).
        // مثال: SetBoolTrue("ep1.saved_friend_a") + IncrementInt("clem.trust", +1)
        public StoryEffect[] effects;

        // إظهار إشعار "فلان سيتذكر ذلك" عند اختيار هذا الخيار —
        // أرخص وأقوى أداة لصناعة "وهم الاختيار" (انظر Docs/05).
        public bool showRememberToast;
        public string rememberToastText = "... سيتذكر ذلك";

        public bool IsVisible() => StoryCondition.EvaluateAll(visibilityConditions);
    }
}
