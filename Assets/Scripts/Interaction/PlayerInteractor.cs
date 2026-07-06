using System;
using System.Collections.Generic;
using UnityEngine;

namespace Narrative.Interaction
{
    /// <summary>
    /// "عين" اللاعب: كيف يعرف المحرك أنك تنظر إلى باب أو شخصية؟
    ///
    /// SphereCast من الكاميرا (شعاع سميك نصف قطره ~0.4م) على طبقة فيزيائية
    /// مخصصة Interactable — يغفر أخطاء التصويب الصغيرة (مناسب لمنظور ثالث)
    /// ولا يفحص إلا الأشياء المهمة. مع فلتر مسافة من اللاعب نفسه كي لا
    /// تتفاعل مع باب بعيد لمجرد أن الكاميرا تراه.
    ///
    /// يبثّ OnTargetChanged للواجهة (لإظهار "E - تحدث") ويعرض قائمة
    /// الأفعال بأرقام 1..3 عند الضغط — بلا أي معرفة بأنواع الأشياء.
    /// </summary>
    public class PlayerInteractor : MonoBehaviour
    {
        [Header("الكشف")]
        [SerializeField] private LayerMask interactableLayer; // اضبطها على طبقة "Interactable"
        [SerializeField] private float castRadius = 0.4f;     // سماكة الشعاع = تسامح التصويب
        [SerializeField] private float castDistance = 6f;     // مدى النظر من الكاميرا
        [SerializeField] private float maxReachFromPlayer = 2.5f; // ذراع اللاعب — لا تفاعل عن بُعد

        [Header("الإدخال")]
        [SerializeField] private KeyCode interactKey = KeyCode.E;

        /// <summary>(الهدف الجديد أو null) — تشترك فيه الواجهة لإظهار/إخفاء الـ Prompt.</summary>
        public event Action<IInteractable> OnTargetChanged;

        /// <summary>قائمة الأفعال المعروضة حالياً — تعرضها الواجهة كأزرار مرقّمة.</summary>
        public event Action<List<InteractionAction>> OnActionsShown;
        public event Action OnActionsHidden;

        public IInteractable CurrentTarget { get; private set; }

        private Camera _camera;
        private List<InteractionAction> _shownActions;

        private void Awake() => _camera = Camera.main;

        private void Update()
        {
            // أثناء الحوار: لا كشف ولا تفاعل
            if (Dialogue.DialogueManager.Instance != null &&
                Dialogue.DialogueManager.Instance.IsDialogueActive)
            {
                SetTarget(null);
                HideActions();
                return;
            }

            DetectTarget();
            HandleInput();
        }

        private void DetectTarget()
        {
            IInteractable found = null;

            Ray ray = new Ray(_camera.transform.position, _camera.transform.forward);
            if (Physics.SphereCast(ray, castRadius, out RaycastHit hit, castDistance,
                                   interactableLayer, QueryTriggerInteraction.Collide))
            {
                // شرطان معاً: الكاميرا تراه + اللاعب قريب منه فعلاً
                bool withinReach =
                    Vector3.Distance(transform.position, hit.point) <= maxReachFromPlayer;

                if (withinReach)
                    found = hit.collider.GetComponentInParent<IInteractable>();
            }

            SetTarget(found);
        }

        private void SetTarget(IInteractable newTarget)
        {
            if (newTarget == CurrentTarget) return;

            CurrentTarget?.OnFocusLost();
            CurrentTarget = newTarget;
            CurrentTarget?.OnFocusGained();

            HideActions(); // الهدف تغيّر: قائمة الأفعال القديمة لم تعد صالحة
            OnTargetChanged?.Invoke(CurrentTarget);
        }

        private void HandleInput()
        {
            // الضغطة الأولى: اعرض أفعال الهدف (تحدث / انظر / خذ)
            if (Input.GetKeyDown(interactKey) && CurrentTarget != null && _shownActions == null)
            {
                _shownActions = CurrentTarget.GetActions(); // قد تختلف حسب StoryState!
                if (_shownActions.Count == 1)
                {
                    // فعل وحيد؟ نفّذه مباشرة بلا قائمة (أقل احتكاكاً)
                    var only = _shownActions[0];
                    HideActions();
                    only.Execute?.Invoke();
                }
                else
                {
                    OnActionsShown?.Invoke(_shownActions);
                }
                return;
            }

            // اختيار فعل من القائمة بالأرقام 1..N
            if (_shownActions != null)
            {
                for (int i = 0; i < _shownActions.Count && i < 9; i++)
                {
                    if (Input.GetKeyDown(KeyCode.Alpha1 + i))
                    {
                        var action = _shownActions[i];
                        HideActions();
                        action.Execute?.Invoke();
                        return;
                    }
                }
                if (Input.GetKeyDown(KeyCode.Escape)) HideActions();
            }
        }

        private void HideActions()
        {
            if (_shownActions == null) return;
            _shownActions = null;
            OnActionsHidden?.Invoke();
        }

        private void OnDrawGizmosSelected()
        {
            if (_camera == null) return;
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(
                _camera.transform.position + _camera.transform.forward * castDistance, castRadius);
        }
    }
}
