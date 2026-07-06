using System;
using System.Collections.Generic;
using UnityEngine;

namespace Narrative.Dialogue
{
    /// <summary>
    /// مشغّل الحوار (Runtime): يمشي على الرسم البياني عقدةً عقدة.
    /// مسؤولياته: عرض العقدة، ترشيح الخيارات حسب الشروط، إدارة مؤقّت
    /// الاختيار، تطبيق الآثار على StoryState، وقفل حركة اللاعب.
    ///
    /// لا يعرف شيئاً عن الواجهة (UI): يبثّ أحداث C# فقط، وأي Canvas
    /// يشترك فيها ويعرضها كيف يشاء — فصل كامل بين المنطق والعرض.
    /// </summary>
    public class DialogueManager : MonoBehaviour
    {
        public static DialogueManager Instance { get; private set; }

        // ---------- أحداث تشترك فيها طبقة الواجهة ----------
        public event Action<DialogueNode, List<DialogueChoice>> OnNodeEntered;
        public event Action<float, float> OnTimerTick;        // (remaining, total)
        public event Action<string> OnRememberToast;           // "كليمنتاين ستتذكر ذلك"
        public event Action OnDialogueEnded;

        public bool IsDialogueActive { get; private set; }

        private DialogueNode _currentNode;
        private List<DialogueChoice> _visibleChoices;
        private float _timeRemaining;
        private bool _timerRunning;

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
        }

        /// <summary>نقطة الدخول: تُستدعى من InteractableNPC أو Trigger أو Cutscene.</summary>
        public void StartDialogue(DialogueNode entryNode)
        {
            if (IsDialogueActive || entryNode == null) return;
            IsDialogueActive = true;
            SetPlayerMovementLocked(true);
            EnterNode(entryNode);
        }

        private void EnterNode(DialogueNode node)
        {
            if (node == null) { EndDialogue(); return; }

            _currentNode = node;

            // 1) آثار الوصول للعقدة تُطبَّق فوراً (قبل أي اختيار)
            StoryEffect.ApplyAll(node.onEnterEffects);

            // 2) ترشيح الخيارات ضد حالة القصة الحالية
            _visibleChoices = node.GetVisibleChoices();

            // 3) تشغيل المؤقّت إن كانت العقدة موقوتة
            _timerRunning = node.isTimed && _visibleChoices.Count > 0;
            _timeRemaining = node.timeLimitSeconds;

            // 4) إبلاغ الواجهة لتعرض النص والخيارات
            OnNodeEntered?.Invoke(node, _visibleChoices);

            if (node.voiceLine != null)
                AudioSource.PlayClipAtPoint(node.voiceLine, Camera.main.transform.position);
        }

        private void Update()
        {
            if (!_timerRunning) return;

            _timeRemaining -= Time.deltaTime;
            OnTimerTick?.Invoke(Mathf.Max(0f, _timeRemaining), _currentNode.timeLimitSeconds);

            // انتهى الوقت: "الصمت خيار أيضاً" وله آثاره الخاصة
            if (_timeRemaining <= 0f)
            {
                _timerRunning = false;
                var silence = _currentNode.silenceChoice;
                if (silence != null) SelectChoice(silence);
                else Advance(); // لا خيار صمت معرَّف: تجاوز العقدة
            }
        }

        /// <summary>تستدعيها الواجهة عند ضغط اللاعب زر خيار.</summary>
        public void SelectChoiceByIndex(int index)
        {
            if (!IsDialogueActive || index < 0 || index >= _visibleChoices.Count) return;
            SelectChoice(_visibleChoices[index]);
        }

        private void SelectChoice(DialogueChoice choice)
        {
            _timerRunning = false;

            // تطبيق آثار الخيار على الذاكرة السردية — هنا يُكتب القرار فعلياً
            StoryEffect.ApplyAll(choice.effects);

            if (choice.showRememberToast)
                OnRememberToast?.Invoke(choice.rememberToastText);

            EnterNode(choice.nextNode); // null = نهاية الحوار (يعالجها EnterNode)
        }

        /// <summary>لعقدة سردية بلا خيارات: تستدعيها الواجهة عند "متابعة" (نقرة/زر).</summary>
        public void Advance()
        {
            if (!IsDialogueActive) return;
            if (_visibleChoices.Count > 0) return; // العقدة تنتظر اختياراً، لا تَقدُّم تلقائي
            EnterNode(_currentNode.defaultNext);
        }

        private void EndDialogue()
        {
            IsDialogueActive = false;
            _currentNode = null;
            _timerRunning = false;
            SetPlayerMovementLocked(false);

            // القرارات المصيرية حُفظت في StoryState — أثبتها على القرص الآن
            Core.SaveSystem.AutoSave();

            OnDialogueEnded?.Invoke();
        }

        private static void SetPlayerMovementLocked(bool locked)
        {
            var player = FindObjectOfType<Player.ThirdPersonController>();
            if (player != null) player.MovementLocked = locked;
        }
    }
}
