using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using Narrative.Dialogue;

namespace Narrative.Branching
{
    /// <summary>
    /// الترجمة البرمجية لنمط "التفرّع والالتئام" (Branch → Bottleneck):
    ///
    /// طبقة 1 — اختيار المشهد (التكتيك الغالي، نادر الاستخدام):
    ///   جدول قواعد يُفحص بالترتيب؛ أول قاعدة تتحقق شروطها ضد StoryState
    ///   تحدد المشهد المُحمَّل. القاعدة الأخيرة بلا شروط = المسار الافتراضي
    ///   (نقطة الالتئام التي يصلها الجميع).
    ///
    /// طبقة 2 — التلوين المحلي (التكتيك الرخيص، 90% من "الأثر"):
    ///   داخل المشهد الواحد، تفعيل/تعطيل GameObjects حسب الأعلام —
    ///   الناجي الحي أو صورته التذكارية، في نفس المشهد بالضبط.
    /// </summary>
    public class SceneBranchRouter : MonoBehaviour
    {
        [Serializable]
        public class BranchRule
        {
            public string description;          // للمصمم: "اللاعب أنقذ (أ)"
            public StoryCondition[] conditions; // فارغة = تتحقق دائماً (الافتراضي/Bottleneck)
            public string sceneName;            // المشهد المُحمَّل عند التحقق
        }

        [Serializable]
        public class ConditionalObject
        {
            public string description;          // "جثمان الصديق ب / نصبه التذكاري"
            public StoryCondition[] conditions;
            public GameObject[] enableIfMet;    // تُفعَّل عند تحقق الشروط
            public GameObject[] disableIfMet;   // تُعطَّل عند تحقق الشروط
        }

        [Header("طبقة 1: أي نسخة من المشهد التالي تُحمَّل؟ (يُفحص بالترتيب)")]
        [SerializeField] private BranchRule[] nextSceneRules;

        [Header("طبقة 2: تلوين المشهد الحالي حسب القرارات (تُطبَّق في Start)")]
        [SerializeField] private ConditionalObject[] localVariations;

        private void Start() => ApplyLocalVariations();

        /// <summary>
        /// تلوين المشهد الحالي: يمشي على القائمة ويفعّل/يعطّل حسب StoryState.
        /// تُستدعى تلقائياً في Start، وعلناً إن أردت إعادة التقييم بعد قرار داخل المشهد.
        /// </summary>
        public void ApplyLocalVariations()
        {
            foreach (var v in localVariations)
            {
                bool met = StoryCondition.EvaluateAll(v.conditions);
                foreach (var go in v.enableIfMet) if (go != null) go.SetActive(met);
                foreach (var go in v.disableIfMet) if (go != null) go.SetActive(!met);
            }
        }

        /// <summary>
        /// الانتقال للفصل التالي: أول قاعدة تصدُق تكسب.
        /// تُربط بزر "متابعة" أو تُستدعى من نهاية Cutscene/حوار.
        /// </summary>
        public void LoadNextScene()
        {
            foreach (var rule in nextSceneRules)
            {
                if (StoryCondition.EvaluateAll(rule.conditions))
                {
                    Debug.Log($"[Router] Branch matched: '{rule.description}' → {rule.sceneName}");
                    SceneManager.LoadScene(rule.sceneName);
                    return;
                }
            }
            Debug.LogError("[Router] No branch rule matched — أضف قاعدة أخيرة بلا شروط كمسار افتراضي.");
        }
    }
}
