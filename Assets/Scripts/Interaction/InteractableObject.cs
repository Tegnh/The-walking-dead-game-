using System.Collections.Generic;
using UnityEngine;
using Narrative.Core;

namespace Narrative.Interaction
{
    /// <summary>
    /// غرض قابل للتفاعل (باب، درج، مسدس على طاولة): انظر / خذ / افتح.
    /// الأفعال تُبنى ديناميكياً: "خذ" تختفي بعد الأخذ، و"افتح" قد تتطلب علماً
    /// في StoryState (مفتاح وجدته في مشهد سابق) — التفاعل ابن الذاكرة السردية.
    /// </summary>
    public class InteractableObject : MonoBehaviour, IInteractable
    {
        [SerializeField] private string objectName = "باب الحظيرة";

        [Header("انظر")]
        [TextArea(1, 3)]
        [SerializeField] private string lookAtDescription = "الخشب متآكل، والقفل صدئ.";

        [Header("خذ (اختياري)")]
        [SerializeField] private bool canBeTaken;
        [SerializeField] private string takenFlagKey = "ep1.took_item_x"; // يُكتب عند الأخذ

        [Header("افتح (اختياري)")]
        [SerializeField] private bool canBeOpened;
        [SerializeField] private string requiredFlagToOpen = ""; // فارغ = لا شرط
        [SerializeField] private string lockedMessage = "مقفول. لا بد أن المفتاح في مكان ما.";
        [SerializeField] private Animator doorAnimator;           // Trigger باسم "Open"

        [SerializeField] private Renderer highlightRenderer;

        public string DisplayName => objectName;

        public List<InteractionAction> GetActions()
        {
            var actions = new List<InteractionAction>
            {
                new InteractionAction("انظر",
                    () => Debug.Log($"[{objectName}] {lookAtDescription}"))
            };

            // "خذ" متاحة فقط إن لم يؤخذ الغرض من قبل — الحالة من StoryState لا من متغير محلي،
            // كي يبقى الغرض مأخوذاً حتى بعد الحفظ/التحميل وإعادة تحميل المشهد
            if (canBeTaken && !StoryState.Instance.GetBool(takenFlagKey))
                actions.Add(new InteractionAction("خذ", Take));

            if (canBeOpened)
                actions.Add(new InteractionAction("افتح", Open));

            return actions;
        }

        private void Take()
        {
            StoryState.Instance.SetBool(takenFlagKey, true);
            gameObject.SetActive(false); // اختفى من العالم (أو انقله لنظام Inventory لاحقاً)
        }

        private void Open()
        {
            bool unlocked = string.IsNullOrEmpty(requiredFlagToOpen)
                            || StoryState.Instance.GetBool(requiredFlagToOpen);

            if (!unlocked)
            {
                Debug.Log($"[{objectName}] {lockedMessage}");
                return;
            }

            if (doorAnimator != null) doorAnimator.SetTrigger("Open");
            Debug.Log($"[{objectName}] فُتح.");
        }

        public void OnFocusGained()
        {
            if (highlightRenderer != null)
                highlightRenderer.material.EnableKeyword("_EMISSION");
        }

        public void OnFocusLost()
        {
            if (highlightRenderer != null)
                highlightRenderer.material.DisableKeyword("_EMISSION");
        }
    }
}
