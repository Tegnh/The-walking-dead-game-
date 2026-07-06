using UnityEngine;

namespace Narrative.Dialogue
{
    /// <summary>
    /// العقدة الحوارية — وحدة البناء الأساسية في الرسم البياني الحواري.
    /// ScriptableObject: تُنشأ كأصل (Asset) من قائمة Create وتُربط بغيرها
    /// سحباً وإفلاتاً في الـ Inspector، فتنمو الشجرة بلا سطر كود واحد.
    ///
    /// العقدة تحتوي (كما في المواصفات):
    ///   1. النص + المتحدث
    ///   2. قائمة الخيارات (كل خيار يشير للعقدة التالية)
    ///   3. الآثار: المتغيرات التي ستُحدَّث في StoryState (مثل: "كليمنتاين تذكرت ذلك")
    /// إضافة إلى: مؤقّت الاختيار (بصمة Telltale) وشروط دخول اختيارية.
    /// </summary>
    [CreateAssetMenu(fileName = "Node_", menuName = "Narrative/Dialogue Node")]
    public class DialogueNode : ScriptableObject
    {
        [Header("المحتوى")]
        public string speakerName;              // e.g. "Clementine"

        [TextArea(2, 5)]
        public string text;                     // الجملة المنطوقة/المعروضة

        public AudioClip voiceLine;             // التمثيل الصوتي (اختياري)

        [Header("الخيارات — فارغة = عقدة سردية تمر تلقائياً إلى defaultNext")]
        public DialogueChoice[] choices;

        // عقدة سردية بلا خيارات (شخصية تتكلم فقط): الانتقال التلقائي إلى هنا.
        public DialogueNode defaultNext;

        [Header("آثار مجرد الوصول لهذه العقدة (قبل عرض الخيارات)")]
        // مثال: العلم "ep2.met_stranger" يصبح true لمجرد أن الحوار وصل هنا
        public StoryEffect[] onEnterEffects;

        [Header("الاختيار الموقوت (Timed Choice) — بصمة Telltale")]
        public bool isTimed;
        public float timeLimitSeconds = 8f;
        // عند انتهاء الوقت دون اختيار: يُنفَّذ خيار "الصمت" —
        // في Telltale الصمتُ قرارٌ أيضاً وله آثاره الخاصة.
        public DialogueChoice silenceChoice;

        /// <summary>الخيارات المرئية فعلاً بعد ترشيحها ضد StoryState.</summary>
        public System.Collections.Generic.List<DialogueChoice> GetVisibleChoices()
        {
            var visible = new System.Collections.Generic.List<DialogueChoice>();
            if (choices == null) return visible;
            foreach (var c in choices)
                if (c.IsVisible()) visible.Add(c);
            return visible;
        }
    }
}
