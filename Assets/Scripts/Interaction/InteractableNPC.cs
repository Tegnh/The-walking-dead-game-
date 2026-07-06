using System.Collections.Generic;
using UnityEngine;
using Narrative.Core;
using Narrative.Dialogue;

namespace Narrative.Interaction
{
    /// <summary>
    /// شخصية قابلة للتفاعل: "تحدث" و"انظر".
    /// المثال الحي على التحام ميكانيكيات 3D بالذاكرة السردية:
    /// عقدة الحوار التي يبدأ بها الكلام تتغير حسب قرارات اللاعب السابقة.
    /// </summary>
    public class InteractableNPC : MonoBehaviour, IInteractable
    {
        [SerializeField] private string npcName = "Clementine";

        [Header("الحوار")]
        [SerializeField] private DialogueNode dialogueEntryNode;      // الافتراضي
        [SerializeField] private DialogueNode angryEntryNode;         // إن اكتشفت كذبتك
        [SerializeField] private string angryIfFlagTrue = FlagKeys.LiedToClem;

        [Header("انظر")]
        [TextArea(1, 3)]
        [SerializeField] private string lookAtDescription = "تبدو متعبة، لكنها متماسكة.";

        [SerializeField] private Renderer highlightRenderer; // للتوهج عند الاستهداف

        public string DisplayName => npcName;

        public List<InteractionAction> GetActions()
        {
            return new List<InteractionAction>
            {
                new InteractionAction("تحدث", StartConversation),
                new InteractionAction("انظر", () => Debug.Log($"[{npcName}] {lookAtDescription}"))
                // بدّل Debug.Log بحدث UI يعرض النص في شريط أسفل الشاشة
            };
        }

        private void StartConversation()
        {
            // اختيار عقدة الدخول حسب الذاكرة السردية — الشخصية "تتذكر"
            var entry = (angryEntryNode != null &&
                         StoryState.Instance.GetBool(angryIfFlagTrue))
                        ? angryEntryNode
                        : dialogueEntryNode;

            DialogueManager.Instance.StartDialogue(entry);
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
