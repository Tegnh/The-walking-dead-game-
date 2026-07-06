using UnityEngine;
using Narrative.Core;

namespace Narrative.Examples
{
    /// <summary>
    /// مثال متكامل يجمع الحلقة كاملة: قرار → علم → حفظ → فحص في مشهد لاحق.
    /// يعمل بدون أي Assets — شغّله في مشهد فارغ فيه StoryState فقط
    /// واقرأ الـ Console. (في اللعبة الفعلية القرار يأتي من DialogueChoice
    /// أو QTE، والفحص يقوم به SceneBranchRouter — هذا عرض مباشر للفكرة.)
    /// </summary>
    public class Example_Ep1_Barn : MonoBehaviour
    {
        [Header("محاكاة: اضغط 1 أو 2 لاتخاذ القرار، ثم L لتحميل 'المشهد التالي'")]
        [SerializeField] private GameObject friendAliveVersion;   // الصديق حي حول النار
        [SerializeField] private GameObject memorialVersion;      // نصب تذكاري مكانه

        private void Update()
        {
            // ---------- (1) إنشاء متغير جديد عند اتخاذ قرار ----------
            if (Input.GetKeyDown(KeyCode.Alpha1))
            {
                // اللاعب أنقذ الصديق (أ) — القرار يُكتب في الذاكرة السردية فوراً
                StoryState.Instance.SetBool(FlagKeys.SavedFriendA, true);
                StoryState.Instance.Increment(FlagKeys.ClemTrust, +1);
                SaveSystem.AutoSave(); // ويُثبَّت على القرص — كليمنتاين ستتذكر ذلك

                Debug.Log("قرار: أنقذت الصديق (أ). العلم كُتب والحفظ تم.");
            }

            if (Input.GetKeyDown(KeyCode.Alpha2))
            {
                StoryState.Instance.SetBool(FlagKeys.SavedFriendA, false);
                StoryState.Instance.Increment(FlagKeys.ClemTrust, -1);
                SaveSystem.AutoSave();

                Debug.Log("قرار: تركت الصديق (أ) لمصيره.");
            }

            // ---------- (2) فحص المتغير في مشهد لاحق لتحديد السيناريو ----------
            if (Input.GetKeyDown(KeyCode.L))
            {
                SaveSystem.Load(0); // كما لو أن اللاعب عاد بعد أيام وفتح اللعبة

                bool savedA = StoryState.Instance.GetBool(FlagKeys.SavedFriendA);

                // التكتيك الرخيص: نفس المشهد، محتوى مختلف (Local Variation)
                if (friendAliveVersion != null) friendAliveVersion.SetActive(savedA);
                if (memorialVersion != null) memorialVersion.SetActive(!savedA);

                // التكتيك الغالي: سيناريو/مشهد مختلف كلياً (نادر الاستخدام)
                string scenario = savedA
                    ? "Ep2_Camp_FriendAlive"   // الصديق يقاتل بجانبك في الهجوم
                    : "Ep2_Camp_Grieving";     // أخته تلومك، والمجموعة منقسمة

                Debug.Log($"فحص العلم: saved_friend_a = {savedA} → تحميل السيناريو: {scenario}");
                Debug.Log($"ثقة كليمنتاين الحالية: {StoryState.Instance.GetInt(FlagKeys.ClemTrust)}");
                // SceneManager.LoadScene(scenario); ← في اللعبة الفعلية عبر SceneBranchRouter
            }
        }
    }
}
