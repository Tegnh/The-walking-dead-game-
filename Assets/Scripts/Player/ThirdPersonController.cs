using UnityEngine;

namespace Narrative.Player
{
    /// <summary>
    /// تحكم منظور ثالث مضبوط لإيقاع "الاستكشاف البطيء" (Telltale-style):
    /// سرعات منخفضة، دوران ناعم نحو اتجاه الحركة، حركة نسبية للكاميرا.
    ///
    /// CharacterController (وليس Rigidbody) عمداً: لا نحتاج فيزياء حقيقية،
    /// نحتاج حركة متوقعة 100% تخدم المشاهد المصممة يدوياً.
    ///
    /// Setup: Capsule + CharacterController + هذا المكوّن،
    /// وكاميرا Cinemachine FreeLook تتبع اللاعب (لا كود كاميرا هنا).
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    public class ThirdPersonController : MonoBehaviour
    {
        [Header("سرعات الاستكشاف البطيء")]
        [SerializeField] private float walkSpeed = 2.0f;   // متر/ثانية — إيقاع متوتر هادئ
        [SerializeField] private float jogSpeed = 3.5f;    // "ركض" خفيف بـ Shift — لا سباقات هنا
        [SerializeField] private float rotationSmoothTime = 0.15f; // التفاتة سينمائية لا انقلاب
        [SerializeField] private float speedChangeRate = 8f;       // تسارع/تباطؤ ناعم

        [Header("الجاذبية")]
        [SerializeField] private float gravity = -15f;

        /// <summary>
        /// يقفله DialogueManager أثناء الحوار وTimeline أثناء الـ Cutscenes.
        /// خاصية واحدة بدل تعطيل المكوّن — الجاذبية تبقى تعمل والحالة لا تُفقد.
        /// </summary>
        public bool MovementLocked { get; set; }

        private CharacterController _controller;
        private Transform _cameraTransform;
        private float _currentSpeed;
        private float _rotationVelocity;
        private float _verticalVelocity;

        private void Awake()
        {
            _controller = GetComponent<CharacterController>();
            _cameraTransform = Camera.main.transform;
        }

        private void Update()
        {
            ApplyGravity();

            Vector2 input = MovementLocked
                ? Vector2.zero
                : new Vector2(Input.GetAxis("Horizontal"), Input.GetAxis("Vertical"));

            bool jogging = Input.GetKey(KeyCode.LeftShift);
            float targetSpeed = input == Vector2.zero ? 0f : (jogging ? jogSpeed : walkSpeed);

            // تنعيم السرعة — بدايات وتوقفات غير مفاجئة
            _currentSpeed = Mathf.Lerp(_currentSpeed, targetSpeed, speedChangeRate * Time.deltaTime);

            Vector3 motion = Vector3.up * (_verticalVelocity * Time.deltaTime);

            if (input.sqrMagnitude > 0.01f)
            {
                // حركة نسبية للكاميرا: "أمام" = اتجاه نظر الكاميرا مُسقطاً على الأرض
                float targetAngle = Mathf.Atan2(input.x, input.y) * Mathf.Rad2Deg
                                    + _cameraTransform.eulerAngles.y;

                // دوران ناعم نحو اتجاه الحركة (الشخصية "تلتفت")
                float smoothAngle = Mathf.SmoothDampAngle(
                    transform.eulerAngles.y, targetAngle,
                    ref _rotationVelocity, rotationSmoothTime);
                transform.rotation = Quaternion.Euler(0f, smoothAngle, 0f);

                Vector3 moveDir = Quaternion.Euler(0f, targetAngle, 0f) * Vector3.forward;
                motion += moveDir.normalized * (_currentSpeed * Time.deltaTime);
            }

            _controller.Move(motion);

            // هنا تُغذّى قيم الـ Animator لاحقاً:
            // animator.SetFloat("Speed", _currentSpeed);
        }

        private void ApplyGravity()
        {
            if (_controller.isGrounded && _verticalVelocity < 0f)
                _verticalVelocity = -2f; // لصق خفيف بالأرض
            else
                _verticalVelocity += gravity * Time.deltaTime;
        }
    }
}
